using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BobaShop.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ManagerTablesOrderCancellationAndOtp : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Legacy rows have no completion timestamp. Preserve any recorded payment time.
            migrationBuilder.Sql("""
                UPDATE "Orders" SET "PaymentStatus" = 'Paid', "PaidAt" = COALESCE("PaidAt", "CreatedAt")
                WHERE "Status" = 'Completed' AND "PaymentMethod" = 'Cash' AND "PaymentStatus" <> 'Paid'
                """);

            migrationBuilder.AddColumn<int>(
                name: "FailedAttempts",
                table: "PasswordResetTokens",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "CancelReason",
                table: "Orders",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Area",
                table: "DiningTables",
                type: "text",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "IsReserved",
                table: "DiningTables",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Note",
                table: "DiningTables",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FailedAttempts",
                table: "PasswordResetTokens");

            migrationBuilder.DropColumn(
                name: "CancelReason",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "Area",
                table: "DiningTables");

            migrationBuilder.DropColumn(
                name: "IsReserved",
                table: "DiningTables");

            migrationBuilder.DropColumn(
                name: "Note",
                table: "DiningTables");
        }
    }
}
