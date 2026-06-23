using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace POS.Data.Context.Migraciones
{
    /// <inheritdoc />
    public partial class MakeSaleFolioSequential : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Folio",
                table: "Sales");

            migrationBuilder.AddColumn<int>(
                name: "Folio",
                table: "Sales",
                type: "int",
                nullable: false)
                .Annotation("SqlServer:Identity", "1, 1");

            migrationBuilder.CreateIndex(
                name: "IX_Sales_Folio",
                table: "Sales",
                column: "Folio",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Sales_Folio",
                table: "Sales");

            migrationBuilder.DropColumn(
                name: "Folio",
                table: "Sales");

            migrationBuilder.AddColumn<string>(
                name: "Folio",
                table: "Sales",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
