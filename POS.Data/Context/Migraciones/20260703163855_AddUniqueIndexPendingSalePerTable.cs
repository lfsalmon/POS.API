using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace POS.Data.Context.Migraciones
{
    /// <inheritdoc />
    public partial class AddUniqueIndexPendingSalePerTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Sales_TableId",
                table: "Sales");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Sales",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Sales_TableId_Status",
                table: "Sales",
                columns: new[] { "TableId", "Status" },
                unique: true,
                filter: "[Status] = 'PENDING' AND [TableId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Sales_TableId_Status",
                table: "Sales");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Sales",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.CreateIndex(
                name: "IX_Sales_TableId",
                table: "Sales",
                column: "TableId");
        }
    }
}
