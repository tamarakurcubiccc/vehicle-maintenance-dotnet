using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMorePartsForExperiment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Parts",
                columns: new[] { "Code", "Name", "Price" },
                values: new object[,]
                {
                    { "ARM-CTL", "Control arm", 55.00m },
                    { "BLB-H7", "Headlight bulb H7", 6.50m },
                    { "BLT-AUX", "Auxiliary belt", 24.00m },
                    { "BRG-WHL", "Wheel bearing", 42.00m },
                    { "BRK-FLD", "Brake fluid DOT4 (1L)", 9.00m },
                    { "CLT-FLD", "Coolant (1L)", 7.50m },
                    { "SHK-FRT", "Front shock absorber", 70.00m },
                    { "SNS-O2", "Oxygen sensor", 65.00m },
                    { "THR-STAT", "Thermostat", 28.00m },
                    { "WTR-PMP", "Water pump", 85.00m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Code",
                keyValue: "ARM-CTL");

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Code",
                keyValue: "BLB-H7");

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Code",
                keyValue: "BLT-AUX");

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Code",
                keyValue: "BRG-WHL");

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Code",
                keyValue: "BRK-FLD");

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Code",
                keyValue: "CLT-FLD");

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Code",
                keyValue: "SHK-FRT");

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Code",
                keyValue: "SNS-O2");

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Code",
                keyValue: "THR-STAT");

            migrationBuilder.DeleteData(
                table: "Parts",
                keyColumn: "Code",
                keyValue: "WTR-PMP");
        }
    }
}
