using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StefansDrumCorner.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddCategoryHeroImage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "HeroImageId",
                table: "ContentCategories",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ContentCategories_HeroImageId",
                table: "ContentCategories",
                column: "HeroImageId");

            migrationBuilder.AddForeignKey(
                name: "FK_ContentCategories_MediaAssets_HeroImageId",
                table: "ContentCategories",
                column: "HeroImageId",
                principalTable: "MediaAssets",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContentCategories_MediaAssets_HeroImageId",
                table: "ContentCategories");

            migrationBuilder.DropIndex(
                name: "IX_ContentCategories_HeroImageId",
                table: "ContentCategories");

            migrationBuilder.DropColumn(
                name: "HeroImageId",
                table: "ContentCategories");
        }
    }
}
