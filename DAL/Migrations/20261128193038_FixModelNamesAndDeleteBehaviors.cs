using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DAL.Migrations
{
    /// <inheritdoc />
    public partial class FixModelNamesAndDeleteBehaviors : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Businesss_Categories_CategoryId",
                table: "Businesss");

            migrationBuilder.DropForeignKey(
                name: "FK_Businesss_Users_UserId",
                table: "Businesss");

            migrationBuilder.DropForeignKey(
                name: "FK_Recommendations_Businesss_BusinessId",
                table: "Recommendations");

            migrationBuilder.DropForeignKey(
                name: "FK_RecommendationsImage_Recommendations_RecommendationId",
                table: "RecommendationsImage");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RecommendationsImage",
                table: "RecommendationsImage");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Businesss",
                table: "Businesss");

            migrationBuilder.RenameTable(
                name: "RecommendationsImage",
                newName: "RecommendationsImages");

            migrationBuilder.RenameTable(
                name: "Businesss",
                newName: "Businesses");

            migrationBuilder.RenameIndex(
                name: "IX_RecommendationsImage_RecommendationId",
                table: "RecommendationsImages",
                newName: "IX_RecommendationsImages_RecommendationId");

            migrationBuilder.RenameColumn(
                name: "Dascription",
                table: "Businesses",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "BusisnessName",
                table: "Businesses",
                newName: "BusinessName");

            migrationBuilder.RenameIndex(
                name: "IX_Businesss_UserId",
                table: "Businesses",
                newName: "IX_Businesses_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Businesss_CategoryId",
                table: "Businesses",
                newName: "IX_Businesses_CategoryId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RecommendationsImages",
                table: "RecommendationsImages",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Businesses",
                table: "Businesses",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Businesses_Categories_CategoryId",
                table: "Businesses",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Businesses_Users_UserId",
                table: "Businesses",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Recommendations_Businesses_BusinessId",
                table: "Recommendations",
                column: "BusinessId",
                principalTable: "Businesses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RecommendationsImages_Recommendations_RecommendationId",
                table: "RecommendationsImages",
                column: "RecommendationId",
                principalTable: "Recommendations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Businesses_Categories_CategoryId",
                table: "Businesses");

            migrationBuilder.DropForeignKey(
                name: "FK_Businesses_Users_UserId",
                table: "Businesses");

            migrationBuilder.DropForeignKey(
                name: "FK_Recommendations_Businesses_BusinessId",
                table: "Recommendations");

            migrationBuilder.DropForeignKey(
                name: "FK_RecommendationsImages_Recommendations_RecommendationId",
                table: "RecommendationsImages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_RecommendationsImages",
                table: "RecommendationsImages");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Businesses",
                table: "Businesses");

            migrationBuilder.RenameTable(
                name: "RecommendationsImages",
                newName: "RecommendationsImage");

            migrationBuilder.RenameTable(
                name: "Businesses",
                newName: "Businesss");

            migrationBuilder.RenameIndex(
                name: "IX_RecommendationsImages_RecommendationId",
                table: "RecommendationsImage",
                newName: "IX_RecommendationsImage_RecommendationId");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Businesss",
                newName: "Dascription");

            migrationBuilder.RenameColumn(
                name: "BusinessName",
                table: "Businesss",
                newName: "BusisnessName");

            migrationBuilder.RenameIndex(
                name: "IX_Businesses_UserId",
                table: "Businesss",
                newName: "IX_Businesss_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Businesses_CategoryId",
                table: "Businesss",
                newName: "IX_Businesss_CategoryId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_RecommendationsImage",
                table: "RecommendationsImage",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Businesss",
                table: "Businesss",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Businesss_Categories_CategoryId",
                table: "Businesss",
                column: "CategoryId",
                principalTable: "Categories",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Businesss_Users_UserId",
                table: "Businesss",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Recommendations_Businesss_BusinessId",
                table: "Recommendations",
                column: "BusinessId",
                principalTable: "Businesss",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_RecommendationsImage_Recommendations_RecommendationId",
                table: "RecommendationsImage",
                column: "RecommendationId",
                principalTable: "Recommendations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
