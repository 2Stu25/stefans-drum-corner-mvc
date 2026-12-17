using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace StefansDrumCorner.Web.Migrations
{
    /// <inheritdoc />
    public partial class AddContentMediaGroups : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "GroupId",
                table: "ContentMedia",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "ContentMediaGroups",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContentItemId = table.Column<int>(type: "int", nullable: false),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DisplayOrder = table.Column<int>(type: "int", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedAtUtc = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContentMediaGroups", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ContentMediaGroups_ContentItems_ContentItemId",
                        column: x => x.ContentItemId,
                        principalTable: "ContentItems",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ContentMedia_GroupId",
                table: "ContentMedia",
                column: "GroupId");

            migrationBuilder.CreateIndex(
                name: "IX_ContentMediaGroups_ContentItemId",
                table: "ContentMediaGroups",
                column: "ContentItemId");

            migrationBuilder.AddForeignKey(
                name: "FK_ContentMedia_ContentMediaGroups_GroupId",
                table: "ContentMedia",
                column: "GroupId",
                principalTable: "ContentMediaGroups",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContentMedia_ContentMediaGroups_GroupId",
                table: "ContentMedia");

            migrationBuilder.DropTable(
                name: "ContentMediaGroups");

            migrationBuilder.DropIndex(
                name: "IX_ContentMedia_GroupId",
                table: "ContentMedia");

            migrationBuilder.DropColumn(
                name: "GroupId",
                table: "ContentMedia");
        }
    }
}
