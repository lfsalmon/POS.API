using Microsoft.EntityFrameworkCore;
using POS.Data.Context;
using POS.Domain.DTOs.CashClosure;
using POS.Domain.Models;
using POS.Domain.Models.enums;
using POS.Domain.Results;
using POS.Repositories.Interfaces;
using POS.Services.Interfaces;
using System.Data;

namespace POS.Services.Implementations;

public class CashClosureService : ICashClosureService
{
    private readonly ICashClosureRepository _repository;
    private readonly POSContext _db;

    public CashClosureService(ICashClosureRepository repository, POSContext db)
    {
        _repository = repository;
        _db = db;
    }

    public async Task<OperationResult<CashClosureDashboardDto>> GetDashboardAsync(Guid userId)
    {
        try
        {
            var user = await _db.Users.FindAsync(userId);
            if (user is null)
                return OperationResult<CashClosureDashboardDto>.Failure("Usuario no encontrado.");

            var lastClosure = await _repository.GetLastClosureAsync();
            var since = lastClosure?.CreatedDate ?? DateTime.MinValue;
            var period = await _repository.GetSalesSinceAsync(since);

            var cashTotal = period.PaymentMethodBreakdown
                .Where(pm => string.Equals(pm.PaymentMethod, "Cash", StringComparison.OrdinalIgnoreCase))
                .Sum(pm => pm.TotalAmount);

            var paymentMethods = period.PaymentMethodBreakdown
                .Select(pm => new PaymentMethodSummaryDto
                {
                    PaymentMethod = pm.PaymentMethod,
                    TotalAmount = pm.TotalAmount,
                    Count = pm.Count,
                    Percentage = period.ClosedAmount > 0
                        ? Math.Round(pm.TotalAmount / period.ClosedAmount * 100, 2)
                        : 0
                })
                .ToList();

            var dashboard = new CashClosureDashboardDto
            {
                UserName = user.Username,
                UserFullName = $"{user.FirstName} {user.LastName}".Trim(),
                LastClosureDate = lastClosure?.CreatedDate,
                TimeSinceLastClosure = lastClosure is not null
                    ? FormatTimeSince(lastClosure.CreatedDate)
                    : null,
                SalesCount = period.ClosedCount,
                TotalAmount = period.ClosedAmount,
                PendingSalesCount = period.PendingCount,
                PendingTotalAmount = period.PendingAmount,
                TotalExpected = cashTotal,
                PaymentMethods = paymentMethods
            };

            return OperationResult<CashClosureDashboardDto>.Success(dashboard);
        }
        catch (Exception ex)
        {
            return OperationResult<CashClosureDashboardDto>.Failure(ex.Message);
        }
    }

    public async Task<OperationResult<CashClosureDto>> CreateClosureAsync(CreateCashClosureDto dto, Guid userId)
    {
        try
        {
            var user = await _db.Users.FindAsync(userId);
            if (user is null)
                return OperationResult<CashClosureDto>.Failure("Usuario no encontrado.");

            var deliveryTable = await _db.Tables
                .FirstOrDefaultAsync(t => t.TableType == TableType.Delivery);
            if (deliveryTable is not null)
            {
                var deliveryComanda = await _db.Sales
                    .FirstOrDefaultAsync(s => s.TableId == deliveryTable.Id && s.Status == SaleStatus.PENDING);
                if (deliveryComanda is not null)
                {
                    deliveryComanda.Status = SaleStatus.PAID;
                    deliveryComanda.UpdatedDate = DateTime.UtcNow;
                    deliveryTable.TableStatus = TableStatus.Available;
                }
            }

            await using var transaction = await _db.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

            var lastClosure = await _repository.GetLastClosureAsync();
            var since = lastClosure?.CreatedDate ?? DateTime.MinValue;
            var period = await _repository.GetSalesSinceAsync(since);

            var cashTotal = period.PaymentMethodBreakdown
                .Where(pm => string.Equals(pm.PaymentMethod, "Cash", StringComparison.OrdinalIgnoreCase))
                .Sum(pm => pm.TotalAmount);

            var paymentSummaries = period.PaymentMethodBreakdown
                .Select(pm => new CashClosurePaymentSummary
                {
                    Id = Guid.NewGuid(),
                    PaymentMethod = pm.PaymentMethod,
                    TransactionCount = pm.Count,
                    TotalAmount = pm.TotalAmount
                })
                .ToList();

            if (period.PendingCount > 0)
            {
                paymentSummaries.Add(new CashClosurePaymentSummary
                {
                    Id = Guid.NewGuid(),
                    PaymentMethod = "Pendiente",
                    TransactionCount = period.PendingCount,
                    TotalAmount = period.PendingAmount
                });
            }

            var closure = new CashClosure
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                CreatedDate = DateTime.UtcNow,
                TotalSales = period.ClosedCount,
                TotalAmount = period.ClosedAmount,
                TotalExpected = cashTotal,
                CashCounted = dto.CashCounted,
                Difference = dto.CashCounted - cashTotal,
                Observations = dto.Observations,
                PaymentSummaries = paymentSummaries
            };

            var saved = await _repository.AddAsync(closure);
            await transaction.CommitAsync();
            var result = await _repository.GetByIdAsync(saved.Id);

            return OperationResult<CashClosureDto>.Success(result!);
        }
        catch (Exception ex)
        {
            return OperationResult<CashClosureDto>.Failure(ex.Message);
        }
    }

    public async Task<OperationResult<PagedResult<CashClosureDto>>> GetPagedAsync(PaginationParams pagination)
    {
        try
        {
            var result = await _repository.GetPagedAsync(pagination);
            return OperationResult<PagedResult<CashClosureDto>>.Success(result);
        }
        catch (Exception ex)
        {
            return OperationResult<PagedResult<CashClosureDto>>.Failure(ex.Message);
        }
    }

    public async Task<OperationResult<CashClosureDto>> GetByIdAsync(Guid id)
    {
        try
        {
            var result = await _repository.GetByIdAsync(id);
            if (result is null)
                return OperationResult<CashClosureDto>.Failure("Corte de caja no encontrado.");
            return OperationResult<CashClosureDto>.Success(result);
        }
        catch (Exception ex)
        {
            return OperationResult<CashClosureDto>.Failure(ex.Message);
        }
    }

    private static string FormatTimeSince(DateTime date)
    {
        var span = DateTime.UtcNow - date;

        if (span.TotalHours < 1)
            return $"{(int)span.TotalMinutes} minutos";
        if (span.TotalDays < 1)
            return $"{(int)span.TotalHours} horas {(int)span.Minutes} minutos";
        if (span.TotalDays < 30)
            return $"{(int)span.TotalDays} días {(int)span.Hours} horas";
        if (span.TotalDays < 365)
            return $"{(int)(span.TotalDays / 30)} meses";

        return $"{(int)(span.TotalDays / 365)} años";
    }
}
