using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartHomes.Migrations
{
    /// <inheritdoc />
    public partial class Algo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AffordabilityScore",
                table: "Rentals",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AffordabilityScore",
                table: "Rentals");
        }
    }
}
