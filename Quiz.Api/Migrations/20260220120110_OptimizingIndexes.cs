using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Quiz.Api.Migrations
{
    /// <inheritdoc />
    public partial class OptimizingIndexes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Attempts_AnsweredAtUtc",
                table: "Attempts");

            migrationBuilder.DropIndex(
                name: "IX_Attempts_UserId",
                table: "Attempts");

            migrationBuilder.CreateIndex(
                name: "IX_Attempts_UserId_AnsweredAtUtc",
                table: "Attempts",
                columns: new[] { "UserId", "AnsweredAtUtc" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Attempts_UserId_AnsweredAtUtc",
                table: "Attempts");

            migrationBuilder.CreateIndex(
                name: "IX_Attempts_AnsweredAtUtc",
                table: "Attempts",
                column: "AnsweredAtUtc");

            migrationBuilder.CreateIndex(
                name: "IX_Attempts_UserId",
                table: "Attempts",
                column: "UserId");
        }
    }
}
