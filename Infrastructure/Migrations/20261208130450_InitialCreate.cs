using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Parts",
                columns: table => new
                {
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Parts", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "Vehicles",
                columns: table => new
                {
                    LicensePlate = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Make = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Model = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ManufactureYear = table.Column<int>(type: "int", nullable: false),
                    Mileage = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vehicles", x => x.LicensePlate);
                });

            migrationBuilder.InsertData(
                table: "Parts",
                columns: new[] { "Code", "Name", "Price" },
                values: new object[,]
                {
                    { "BAT-60AH", "Battery 60Ah", 95.00m },
                    { "BLT-TIM", "Timing belt kit", 160.00m },
                    { "BRK-DSC-F", "Front brake disc", 62.00m },
                    { "BRK-PAD-F", "Front brake pads", 45.00m },
                    { "BRK-PAD-R", "Rear brake pads", 38.00m },
                    { "FLT-AIR", "Air filter", 14.00m },
                    { "FLT-CAB", "Cabin filter", 11.50m },
                    { "FLT-FUEL", "Fuel filter", 18.00m },
                    { "FLT-OIL", "Oil filter", 9.90m },
                    { "OIL-5W30", "Engine oil 5W-30 (1L)", 12.50m },
                    { "SPK-PLG", "Spark plug", 8.50m },
                    { "WPR-BLD", "Wiper blade", 15.00m }
                });

            migrationBuilder.InsertData(
                table: "Vehicles",
                columns: new[] { "LicensePlate", "Make", "ManufactureYear", "Mileage", "Model" },
                values: new object[,]
                {
                    { "BG123AB", "Volkswagen", 2018, 125000, "Golf" },
                    { "BG789EF", "Skoda", 2016, 210000, "Octavia" },
                    { "KG321GH", "Renault", 2021, 41000, "Clio" },
                    { "NS456CD", "Toyota", 2020, 68000, "Corolla" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Parts");

            migrationBuilder.DropTable(
                name: "Vehicles");
        }
    }
}
