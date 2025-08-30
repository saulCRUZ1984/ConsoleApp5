using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ConsoleApp5.Migrations
{
    /// <inheritdoc />
    public partial class _11 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PROFESOR",
                table: "Curso",
                newName: "Profesor");

            migrationBuilder.RenameColumn(
                name: "DESCRIPCION",
                table: "Curso",
                newName: "Descripcion");

            migrationBuilder.RenameColumn(
                name: "COSTO",
                table: "Curso",
                newName: "Costo");

            migrationBuilder.RenameColumn(
                name: "ACTIVO",
                table: "Curso",
                newName: "Activo");

            migrationBuilder.RenameColumn(
                name: "ID",
                table: "Curso",
                newName: "Id");

            migrationBuilder.RenameColumn(
                name: "NOMBRE_CURSO",
                table: "Curso",
                newName: "NombreCurso");

            migrationBuilder.RenameColumn(
                name: "FECHA_INICIO",
                table: "Curso",
                newName: "FechaInicio");

            migrationBuilder.RenameColumn(
                name: "DURACION_HORAS",
                table: "Curso",
                newName: "DuracionHoras");

            migrationBuilder.AlterColumn<string>(
                name: "Profesor",
                table: "Curso",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AlterColumn<string>(
                name: "Descripcion",
                table: "Curso",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(300)",
                oldMaxLength: 300);

            migrationBuilder.AlterColumn<double>(
                name: "Costo",
                table: "Curso",
                type: "float",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)");

            migrationBuilder.AlterColumn<string>(
                name: "NombreCurso",
                table: "Curso",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Profesor",
                table: "Curso",
                newName: "PROFESOR");

            migrationBuilder.RenameColumn(
                name: "Descripcion",
                table: "Curso",
                newName: "DESCRIPCION");

            migrationBuilder.RenameColumn(
                name: "Costo",
                table: "Curso",
                newName: "COSTO");

            migrationBuilder.RenameColumn(
                name: "Activo",
                table: "Curso",
                newName: "ACTIVO");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "Curso",
                newName: "ID");

            migrationBuilder.RenameColumn(
                name: "NombreCurso",
                table: "Curso",
                newName: "NOMBRE_CURSO");

            migrationBuilder.RenameColumn(
                name: "FechaInicio",
                table: "Curso",
                newName: "FECHA_INICIO");

            migrationBuilder.RenameColumn(
                name: "DuracionHoras",
                table: "Curso",
                newName: "DURACION_HORAS");

            migrationBuilder.AlterColumn<string>(
                name: "PROFESOR",
                table: "Curso",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "DESCRIPCION",
                table: "Curso",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<decimal>(
                name: "COSTO",
                table: "Curso",
                type: "decimal(10,2)",
                nullable: false,
                oldClrType: typeof(double),
                oldType: "float");

            migrationBuilder.AlterColumn<string>(
                name: "NOMBRE_CURSO",
                table: "Curso",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }
    }
}
