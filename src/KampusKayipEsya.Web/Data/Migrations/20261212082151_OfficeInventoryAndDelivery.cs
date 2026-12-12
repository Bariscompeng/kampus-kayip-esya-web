using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KampusKayipEsya.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class OfficeInventoryAndDelivery : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "OfficeReceivedAt",
                table: "Items",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "DeliveredAt",
                table: "Claims",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeliveredById",
                table: "Claims",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeliveryNote",
                table: "Claims",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Items_IsAtOffice_Status",
                table: "Items",
                columns: new[] { "IsAtOffice", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Claims_DeliveredAt",
                table: "Claims",
                column: "DeliveredAt");

            migrationBuilder.CreateIndex(
                name: "IX_Claims_DeliveredById",
                table: "Claims",
                column: "DeliveredById");

            migrationBuilder.AddForeignKey(
                name: "FK_Claims_AspNetUsers_DeliveredById",
                table: "Claims",
                column: "DeliveredById",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Claims_AspNetUsers_DeliveredById",
                table: "Claims");

            migrationBuilder.DropIndex(
                name: "IX_Items_IsAtOffice_Status",
                table: "Items");

            migrationBuilder.DropIndex(
                name: "IX_Claims_DeliveredAt",
                table: "Claims");

            migrationBuilder.DropIndex(
                name: "IX_Claims_DeliveredById",
                table: "Claims");

            migrationBuilder.DropColumn(
                name: "OfficeReceivedAt",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "DeliveredAt",
                table: "Claims");

            migrationBuilder.DropColumn(
                name: "DeliveredById",
                table: "Claims");

            migrationBuilder.DropColumn(
                name: "DeliveryNote",
                table: "Claims");
        }
    }
}
