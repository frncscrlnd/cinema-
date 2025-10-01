using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cinema.Migrations
{
    /// <inheritdoc />
    public partial class posti : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Uuid",
                table: "Biglietti",
                type: "TEXT",
                nullable: false,
                defaultValue: "2909c3ab-851f-4b50-ab67-77f8d17af720",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldDefaultValue: "1f81bf29-2a69-4321-8202-ce2ea75d3410");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataOraAcquisto",
                table: "Biglietti",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(2025, 9, 17, 10, 26, 5, 576, DateTimeKind.Local).AddTicks(1826),
                oldClrType: typeof(DateTime),
                oldType: "TEXT",
                oldDefaultValue: new DateTime(2025, 9, 17, 10, 6, 20, 53, DateTimeKind.Local).AddTicks(913));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Uuid",
                table: "Biglietti",
                type: "TEXT",
                nullable: false,
                defaultValue: "1f81bf29-2a69-4321-8202-ce2ea75d3410",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldDefaultValue: "2909c3ab-851f-4b50-ab67-77f8d17af720");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataOraAcquisto",
                table: "Biglietti",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(2025, 9, 17, 10, 6, 20, 53, DateTimeKind.Local).AddTicks(913),
                oldClrType: typeof(DateTime),
                oldType: "TEXT",
                oldDefaultValue: new DateTime(2025, 9, 17, 10, 26, 5, 576, DateTimeKind.Local).AddTicks(1826));
        }
    }
}
