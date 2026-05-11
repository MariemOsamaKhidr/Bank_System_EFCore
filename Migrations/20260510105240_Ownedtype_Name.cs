using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bank_System.Migrations
{
    /// <inheritdoc />
    public partial class Ownedtype_Name : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FullName",
                table: "managers",
                newName: "Name_LastName");

            migrationBuilder.RenameColumn(
                name: "FullName",
                table: "customers",
                newName: "Name_LastName");

            migrationBuilder.AddColumn<string>(
                name: "Name_FirstName",
                table: "managers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Name_FirstName",
                table: "customers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Name_FirstName",
                table: "managers");

            migrationBuilder.DropColumn(
                name: "Name_FirstName",
                table: "customers");

            migrationBuilder.RenameColumn(
                name: "Name_LastName",
                table: "managers",
                newName: "FullName");

            migrationBuilder.RenameColumn(
                name: "Name_LastName",
                table: "customers",
                newName: "FullName");
        }
    }
}
