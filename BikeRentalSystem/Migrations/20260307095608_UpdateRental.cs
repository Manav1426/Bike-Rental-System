using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BikeRentalSystem.Migrations
{
    /// <inheritdoc />
    public partial class UpdateRental : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Rentals_BikeId",
                table: "Rentals",
                column: "BikeId");

            migrationBuilder.AddForeignKey(
                name: "FK_Rentals_Bikes_BikeId",
                table: "Rentals",
                column: "BikeId",
                principalTable: "Bikes",
                principalColumn: "BikeId",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Rentals_Bikes_BikeId",
                table: "Rentals");

            migrationBuilder.DropIndex(
                name: "IX_Rentals_BikeId",
                table: "Rentals");
        }
    }
}
