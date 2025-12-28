using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Batap.Migrations
{
    /// <inheritdoc />
    public partial class AddPaymentInfoToUserAndTransaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Bank",
                table: "Transactions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ConfirmedAt",
                table: "Transactions",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ConfirmedBy",
                table: "Transactions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReferenceCode",
                table: "Transactions",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentAccountName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentAccountNumber",
                table: "AspNetUsers",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7146));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7171));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7175));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7177));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7180));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7185));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7187));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7190));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7193));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7198));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7200));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7203));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7206));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7209));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7213));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7215));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7218));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7222));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7225));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7227));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7230));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 22,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7233));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 23,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7279));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 24,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7287));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 25,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7289));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 26,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7292));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 27,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7295));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 28,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7298));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 29,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7300));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 30,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7303));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 31,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7306));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 32,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7308));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 33,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7311));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 34,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7315));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 35,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7319));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 36,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7326));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 37,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 19, 6, 20, 14, DateTimeKind.Utc).AddTicks(7328));

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_ReferenceCode",
                table: "Transactions",
                column: "ReferenceCode",
                unique: true,
                filter: "[ReferenceCode] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_PaymentAccountNumber",
                table: "AspNetUsers",
                column: "PaymentAccountNumber",
                unique: true,
                filter: "[PaymentAccountNumber] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Transactions_ReferenceCode",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_AspNetUsers_PaymentAccountNumber",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "Bank",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "ConfirmedAt",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "ConfirmedBy",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "ReferenceCode",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "PaymentAccountName",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "PaymentAccountNumber",
                table: "AspNetUsers");

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5709));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5721));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5723));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5725));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5727));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5729));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 7,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5731));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 8,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5733));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 9,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5734));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 10,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5740));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 11,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5741));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 12,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5743));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 13,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5744));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 14,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5746));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 15,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5748));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 16,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5750));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 17,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5752));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 18,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5754));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 19,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5756));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 20,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5757));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 21,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5759));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 22,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5760));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 23,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5764));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 24,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5765));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 25,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5766));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 26,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5768));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 27,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5769));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 28,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5771));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 29,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5772));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 30,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5774));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 31,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5775));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 32,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5777));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 33,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5778));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 34,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5798));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 35,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5800));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 36,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5801));

            migrationBuilder.UpdateData(
                table: "Services",
                keyColumn: "Id",
                keyValue: 37,
                column: "CreatedAt",
                value: new DateTime(2025, 12, 27, 16, 52, 17, 194, DateTimeKind.Utc).AddTicks(5803));
        }
    }
}
