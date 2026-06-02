using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinalCalisma.Migrations
{
    /// <inheritdoc />
    public partial class dzls : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Users_",
                newName: "Username");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Username",
                table: "Users_",
                newName: "Name");
        }
    }
}
