using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Tabeeb.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixOffer : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Offer_Doctor",
                table: "DoctorClinic");

            migrationBuilder.AddForeignKey(
                name: "FK_DoctorClinic_Offer",
                table: "DoctorClinic",
                column: "OfferId",
                principalTable: "Offers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DoctorClinic_Offer",
                table: "DoctorClinic");

            migrationBuilder.AddForeignKey(
                name: "FK_Offer_Doctor",
                table: "DoctorClinic",
                column: "OfferId",
                principalTable: "Offers",
                principalColumn: "Id");
        }
    }
}
