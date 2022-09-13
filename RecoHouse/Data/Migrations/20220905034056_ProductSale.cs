using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecoHouse.Data.Migrations
{
    public partial class ProductSale : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Approved",
                table: "ProductSales",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Approved",
                table: "ProductSales");
        }
    }
}
