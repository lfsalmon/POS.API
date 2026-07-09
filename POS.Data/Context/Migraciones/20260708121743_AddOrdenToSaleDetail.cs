using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace POS.Data.Context.Migraciones
{
    /// <inheritdoc />
    public partial class AddOrdenToSaleDetail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Orden",
                table: "SaleDetails",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.InsertData(
                table: "Tables",
                columns: new[] { "Id", "Name", "Code", "X", "Y", "TableType", "TableStatus", "CreatedDate" },
                values: new object[] { "DDDDDDDD-DDDD-DDDD-DDDD-DDDDDDDDDDDD", "Delivery", "DEL", 0m, 0m, 3, 0, DateTime.UtcNow });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Tables",
                keyColumn: "Id",
                keyValue: "DDDDDDDD-DDDD-DDDD-DDDD-DDDDDDDDDDDD");

            migrationBuilder.DropColumn(
                name: "Orden",
                table: "SaleDetails");
        }
    }
}
