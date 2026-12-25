using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Carola.DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddCouponRedemption : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AppliedCouponId",
                table: "Reservations",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DiscountAmount",
                table: "Reservations",
                type: "decimal(12,2)",
                precision: 12,
                scale: 2,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reservations_AppliedCouponId",
                table: "Reservations",
                column: "AppliedCouponId",
                unique: true,
                filter: "[AppliedCouponId] IS NOT NULL AND [Status] IN (1, 2, 5)");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Reservations_CouponDiscount",
                table: "Reservations",
                sql: "([AppliedCouponId] IS NULL AND [DiscountAmount] IS NULL) OR ([AppliedCouponId] IS NOT NULL AND [DiscountAmount] IS NOT NULL AND [DiscountAmount] > 0 AND [TotalPrice] >= 0)");

            migrationBuilder.AddForeignKey(
                name: "FK_Reservations_Coupons_AppliedCouponId",
                table: "Reservations",
                column: "AppliedCouponId",
                principalTable: "Coupons",
                principalColumn: "CouponId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Reservations_Coupons_AppliedCouponId",
                table: "Reservations");

            migrationBuilder.DropIndex(
                name: "IX_Reservations_AppliedCouponId",
                table: "Reservations");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Reservations_CouponDiscount",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "AppliedCouponId",
                table: "Reservations");

            migrationBuilder.DropColumn(
                name: "DiscountAmount",
                table: "Reservations");
        }
    }
}
