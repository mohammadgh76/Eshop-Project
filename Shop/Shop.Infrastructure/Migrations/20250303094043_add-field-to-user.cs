using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Shop.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class addfieldtouser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Permission",
                schema: "Role",
                table: "Permission",
                newName: "PermissionRole");

            migrationBuilder.AddColumn<bool>(
                name: "IsActive",
                schema: "User",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsActive",
                schema: "User",
                table: "Users");

            migrationBuilder.RenameColumn(
                name: "PermissionRole",
                schema: "Role",
                table: "Permission",
                newName: "Permission");
        }
    }
}
