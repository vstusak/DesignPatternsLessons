using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProductFuriousStore.Logic.Migrations
{
    /// <inheritdoc />
    public partial class changeCategoryToInt : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CategoryCode",
                table: "Products",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql("UPDATE Products SET CategoryCode = CASE Category WHEN 'Category1' THEN 1 WHEN 'Category2' THEN 2 ELSE 0 END");

            migrationBuilder.DropColumn(
                name: "Category",
                table: "Products");

      

            //migrationBuilder.RenameColumn(
            //    name: "CategoryCode",
            //    table: "Products",
            //    newName: "Category");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "Products",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql("UPDATE Products SET Category = CASE CategoryCode WHEN 1 THEN 'Category1' WHEN 2 THEN 'Category2' ELSE 'Unknown' END");

            migrationBuilder.DropColumn(
                name: "CategoryCode",
                table: "Products");

        }
    }
}
