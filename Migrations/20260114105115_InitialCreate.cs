using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Turansche_Lorena_Lab4_1_.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_PredictionHistory",
                table: "PredictionHistory");

            migrationBuilder.RenameTable(
                name: "PredictionHistory",
                newName: "PredictionHistories");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PredictionHistories",
                table: "PredictionHistories",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_PredictionHistories",
                table: "PredictionHistories");

            migrationBuilder.RenameTable(
                name: "PredictionHistories",
                newName: "PredictionHistory");

            migrationBuilder.AddPrimaryKey(
                name: "PK_PredictionHistory",
                table: "PredictionHistory",
                column: "Id");
        }
    }
}
