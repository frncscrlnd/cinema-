using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cinema.Migrations
{
    /// <inheritdoc />
    public partial class film1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Uuid",
                table: "Biglietti",
                type: "TEXT",
                nullable: false,
                defaultValue: "219284ba-d84f-4372-bc13-160d63c37646",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldDefaultValue: "2909c3ab-851f-4b50-ab67-77f8d17af720");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataOraAcquisto",
                table: "Biglietti",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(2025, 9, 17, 22, 11, 28, 939, DateTimeKind.Local).AddTicks(5834),
                oldClrType: typeof(DateTime),
                oldType: "TEXT",
                oldDefaultValue: new DateTime(2025, 9, 17, 10, 26, 5, 576, DateTimeKind.Local).AddTicks(1826));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Uuid",
                table: "Biglietti",
                type: "TEXT",
                nullable: false,
                defaultValue: "2909c3ab-851f-4b50-ab67-77f8d17af720",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldDefaultValue: "219284ba-d84f-4372-bc13-160d63c37646");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataOraAcquisto",
                table: "Biglietti",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(2025, 9, 17, 10, 26, 5, 576, DateTimeKind.Local).AddTicks(1826),
                oldClrType: typeof(DateTime),
                oldType: "TEXT",
                oldDefaultValue: new DateTime(2025, 9, 17, 22, 11, 28, 939, DateTimeKind.Local).AddTicks(5834));
        }
    }
}
