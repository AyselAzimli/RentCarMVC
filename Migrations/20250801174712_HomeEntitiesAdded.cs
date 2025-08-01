using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RentCar.Migrations
{
    /// <inheritdoc />
    public partial class HomeEntitiesAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SliderContents");

            migrationBuilder.CreateTable(
                name: "CustomerReviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerReviewStatement = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CustomerReviewContent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CustomerReviewUserName = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerReviews", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "NewsAndPromos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NewsDate = table.Column<int>(type: "int", nullable: false),
                    NewsAndPromoTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NewsAndPromoContent = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NewsAndPromos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "OurFeatures",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OurFeatureTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OurFeatureContent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OurFeatureSubTitle = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OurFeatures", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "WhatWeOffers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    WhatWeOfferTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WhatWeOfferContent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CompletedOrders = table.Column<int>(type: "int", nullable: false),
                    HappyCustomers = table.Column<int>(type: "int", nullable: false),
                    VehiclesFleet = table.Column<int>(type: "int", nullable: false),
                    YearsExperience = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WhatWeOffers", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CustomerReviews");

            migrationBuilder.DropTable(
                name: "NewsAndPromos");

            migrationBuilder.DropTable(
                name: "OurFeatures");

            migrationBuilder.DropTable(
                name: "WhatWeOffers");

            migrationBuilder.CreateTable(
                name: "SliderContents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CompletedOrders = table.Column<int>(type: "int", nullable: false),
                    CustomerReview1 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CustomerReview2 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CustomerReview3 = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EnjoyBestTravelExperience = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FirstClassServices = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HappyCustomers = table.Column<int>(type: "int", nullable: false),
                    HolidayTipsForBackpacker = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NewsAndPromo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PickUpDropOff = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Quality = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RoadAssistance = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TheFutureOfCarRent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    VehiclesFleet = table.Column<int>(type: "int", nullable: false),
                    WhatWeOffer = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WhatWeOfferContent = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    YearsExperience = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SliderContents", x => x.Id);
                });
        }
    }
}
