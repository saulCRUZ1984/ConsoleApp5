using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConsoleApp5.Migrations
{
    /// <inheritdoc />
    public partial class _13 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Biblioteca",
                table: "Biblioteca");

            migrationBuilder.RenameTable(
                name: "Biblioteca",
                newName: "Curso13");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Curso13",
                table: "Curso13",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Curso13",
                table: "Curso13");

            migrationBuilder.RenameTable(
                name: "Curso13",
                newName: "Biblioteca");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Biblioteca",
                table: "Biblioteca",
                column: "Id");
        }
    }
}
