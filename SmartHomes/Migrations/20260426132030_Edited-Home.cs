using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartHomes.Migrations
{
    /// <inheritdoc />
    public partial class EditedHome : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {

            migrationBuilder.DropColumn(
                name: "IsRejected",
                table: "Homes");

            migrationBuilder.DropColumn(
                name: "IsVerified",
                table: "Homes");

            migrationBuilder.AddColumn<int>(
                name: "Status",
                table: "Homes",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "Homes");

            migrationBuilder.AddColumn<bool>(
                name: "IsRejected",
                table: "Homes",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "IsVerified",
                table: "Homes",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "AdminLog",
                columns: table => new
                {
                    AdminId = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.ForeignKey(
                        name: "FK_AdminLog_AspNetUsers_AdminId",
                        column: x => x.AdminId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });
        }
    }
}
