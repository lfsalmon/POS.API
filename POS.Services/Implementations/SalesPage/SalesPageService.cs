using Microsoft.EntityFrameworkCore;
using POS.Data.Context;
using POS.Domain.DTOs;
using POS.Domain.DTOs.SalesPage;
using POS.Domain.Models;
using POS.Domain.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POS.Repositories.Interfaces.SalesPage;

public class SalesPageService : ISalesPageService
{
    protected readonly ISalesPageRepository Repository;

    public SalesPageService(ISalesPageRepository repository)
    {
        Repository = repository;
    }

    public async Task<OperationResult<List<CategoryProductDto>>> GetCategoryProductsAsync()
    {
        try
        {
            var allcategories = await Repository.GetCategoryProductsAsync();
            var maping = allcategories.Select(c => new CategoryProductDto
            {
                Name = c.Name,
                Description = c.Description,
                Products = c.Products.Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    Price = p.Price,
                    ImageUrl = p.ImageUrl
                }).ToList()
            }).ToList();

            return OperationResult<List<CategoryProductDto>>.Success(maping);
        }
        catch (Exception ex)
        {
            return OperationResult<List<CategoryProductDto>>.Failure(ex.Message);
        }

    }


}
