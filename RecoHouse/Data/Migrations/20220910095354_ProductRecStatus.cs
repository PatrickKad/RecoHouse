using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RecoHouse.Data.Migrations
{
    public partial class ProductRecStatus : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "RecStatus",
                table: "ProductSales",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RecStatus",
                table: "ProductSales");
        }
    }
}
