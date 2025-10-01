using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cinema.Migrations
{
    /// <inheritdoc />
    public partial class locandina : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Uuid",
                table: "Biglietti",
                type: "TEXT",
                nullable: false,
                defaultValue: "1f81bf29-2a69-4321-8202-ce2ea75d3410",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldDefaultValue: "02344cf6-888d-4f9d-bfee-7efba54d35fe");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataOraAcquisto",
                table: "Biglietti",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(2025, 9, 17, 10, 6, 20, 53, DateTimeKind.Local).AddTicks(913),
                oldClrType: typeof(DateTime),
                oldType: "TEXT",
                oldDefaultValue: new DateTime(2025, 9, 17, 9, 59, 27, 702, DateTimeKind.Local).AddTicks(1652));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Uuid",
                table: "Biglietti",
                type: "TEXT",
                nullable: false,
                defaultValue: "02344cf6-888d-4f9d-bfee-7efba54d35fe",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldDefaultValue: "1f81bf29-2a69-4321-8202-ce2ea75d3410");

            migrationBuilder.AlterColumn<DateTime>(
                name: "DataOraAcquisto",
                table: "Biglietti",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateTime(2025, 9, 17, 9, 59, 27, 702, DateTimeKind.Local).AddTicks(1652),
                oldClrType: typeof(DateTime),
                oldType: "TEXT",
                oldDefaultValue: new DateTime(2025, 9, 17, 10, 6, 20, 53, DateTimeKind.Local).AddTicks(913));
        }
    }
}
