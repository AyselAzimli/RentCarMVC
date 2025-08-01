using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RentCar.Migrations
{
    /// <inheritdoc />
    public partial class EntitiesAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SliderContents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstClassServices = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RoadAssistance = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Quality = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PickUpDropOff = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WhatWeOffer = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WhatWeOfferContent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CompletedOrders = table.Column<int>(type: "int", nullable: false),
                    HappyCustomers = table.Column<int>(type: "int", nullable: false),
                    VehiclesFleet = table.Column<int>(type: "int", nullable: false),
                    YearsExperience = table.Column<int>(type: "int", nullable: false),
                    NewsAndPromo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EnjoyBestTravelExperience = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TheFutureOfCarRent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HolidayTipsForBackpacker = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CustomerReview1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CustomerReview2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CustomerReview3 = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SliderContents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "sliderImages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ImageUrl = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_sliderImages", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SliderContents");

            migrationBuilder.DropTable(
                name: "sliderImages");
        }
    }
}
