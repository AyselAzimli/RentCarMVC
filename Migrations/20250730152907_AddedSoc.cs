using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RentCar.Migrations
{
    /// <inheritdoc />
    public partial class AddedSoc : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Logo",
                table: "Logo");

            migrationBuilder.RenameTable(
                name: "Logo",
                newName: "Logos");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Logos",
                table: "Logos",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Logos",
                table: "Logos");

            migrationBuilder.RenameTable(
                name: "Logos",
                newName: "Logo");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Logo",
                table: "Logo",
                column: "Id");
        }
    }
}
