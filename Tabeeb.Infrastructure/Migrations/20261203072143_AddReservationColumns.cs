using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tabeeb.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddReservationColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FailureReason",
                table: "PaymentTransactions");

            migrationBuilder.DropColumn(
                name: "ProviderIntentionId",
                table: "PaymentTransactions");

            migrationBuilder.RenameColumn(
                name: "ProviderTransactionId",
                table: "PaymentTransactions",
                newName: "InvoiceStatus");

            migrationBuilder.RenameColumn(
                name: "ProviderOrderId",
                table: "PaymentTransactions",
                newName: "InvoiceId");

            migrationBuilder.AlterColumn<int>(
                name: "Provider",
                table: "PaymentTransactions",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "InvoiceStatus",
                table: "PaymentTransactions",
                newName: "ProviderTransactionId");

            migrationBuilder.RenameColumn(
                name: "InvoiceId",
                table: "PaymentTransactions",
                newName: "ProviderOrderId");

            migrationBuilder.AlterColumn<string>(
                name: "Provider",
                table: "PaymentTransactions",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "FailureReason",
                table: "PaymentTransactions",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ProviderIntentionId",
                table: "PaymentTransactions",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
