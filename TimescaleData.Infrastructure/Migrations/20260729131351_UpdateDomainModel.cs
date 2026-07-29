using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TimescaleData.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateDomainModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Values_FileResultId_Date",
                table: "Values");

            migrationBuilder.CreateIndex(
                name: "IX_Values_FileResultId_Date",
                table: "Values",
                columns: new[] { "FileResultId", "Date" },
                descending: new[] { false, true });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Values_FileResultId_Date",
                table: "Values");

            migrationBuilder.CreateIndex(
                name: "IX_Values_FileResultId_Date",
                table: "Values",
                columns: new[] { "FileResultId", "Date" });
        }
    }
}
