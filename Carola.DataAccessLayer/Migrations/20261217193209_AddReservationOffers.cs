using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Carola.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddReservationOffers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "OfferCouponId",
                table: "Reservations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OfferEmailAttempts",
                table: "Reservations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "OfferEmailError",
                table: "Reservations",
                type: "nvarchar(250)",
                maxLength: 250,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "OfferEmailLastAttemptAt",
                table: "Reservations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "OfferEmailSentAt",
                table: "Reservations",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "OfferEmailStatus",
                table: "Reservations",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_OfferCouponId",
                table: "Reservations",
                column: "OfferCouponId",
                unique: true,
                filter: "[OfferCouponId] IS NOT NULL");

            migrationBuilder.AddForeignKey(
                name: "FK_Reservations_Coupons_OfferCouponId",
                table: "Reservations",
                column: "OfferCouponId",
                principalTable: "Coupons",
                principalColumn: "CouponId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reservations_Coupons_OfferCouponId",
                table: "Reservations");

            migrationBuilder.DropIndex(
                name: "IX_Reservations_OfferCouponId",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "OfferCouponId",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "OfferEmailAttempts",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "OfferEmailError",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "OfferEmailLastAttemptAt",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "OfferEmailSentAt",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "OfferEmailStatus",
                table: "Reservations");
        }
    }
}
