using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class AdminSeedDataAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.InsertData(
                table: "Admins",
                columns: new[] { "Id", "PasswordHash", "Username" },
                values: new object[] { 1, "admin123", "admin" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Admins",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.InsertData(
                table: "Listings",
                columns: new[] { "Id", "AreaSqM", "Bathrooms", "Bedrooms", "BuildingAge", "Category", "Currency", "Description", "FloorNumber", "HeatingType", "ImageUrls", "IsFeatured", "IsFurnished", "ListingDate", "Location", "Price", "Title", "Type" },
                values: new object[,]
                {
                    { 1, 350.0, 3, 4, 5, "House", "TL", "A stunning 4-bedroom villa located on the coast with panoramic views.", 1, "Klima", "[\"/ilan-resimleri/ilan1.jpg\",\"/ilan-resimleri/ilan2.jpg\"]", true, true, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bodrum, Turkey", 12500000m, "Modern Villa with Sea View", "Satılık" },
                    { 2, 120.0, 2, 2, 2, "Apartment", "TL", "High-end apartment walking distance to all amenities.", 15, "Merkezi", "[\"https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?q=80\\u0026w=2670\\u0026auto=format\\u0026fit=crop\",\"https://images.unsplash.com/photo-1502672260266-1c1ef2d93688?q=80\\u0026w=2680\\u0026auto=format\\u0026fit=crop\"]", true, true, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Istanbul, Turkey", 35000m, "Luxury Apartment in City Center", "Kiralık" },
                    { 3, 150.0, 1, 3, 10, "House", "TL", "Perfect getaway home surrounded by nature.", 1, "Şömine", "[\"https://images.unsplash.com/photo-1542718610-a1d656d1884c?q=80\\u0026w=2670\\u0026auto=format\\u0026fit=crop\",\"https://images.unsplash.com/photo-1587595431973-160d0d94add1?q=80\\u0026w=2676\\u0026auto=format\\u0026fit=crop\"]", false, true, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Bolu, Turkey", 4500000m, "Cozy Cottage near Forest", "Satılık" },
                    { 4, 1000.0, 0, 0, 0, "Land", "TL", "Great investment opportunity for developers.", 0, "Yok", "[\"https://images.unsplash.com/photo-1500382017468-9049fed747ef?q=80\\u0026w=2832\\u0026auto=format\\u0026fit=crop\",\"https://images.unsplash.com/photo-1449844908441-8829872d2607?q=80\\u0026w=2670\\u0026auto=format\\u0026fit=crop\"]", false, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Antalya, Turkey", 8000000m, "Commercial Land Plot", "Satılık" },
                    { 5, 200.0, 2, 3, 1, "Apartment", "TL", "Luxurious penthouse with city skyline views.", 20, "Yerden Isıtma", "[\"https://images.unsplash.com/photo-1522708323590-d24dbb6b0267?q=80\\u0026w=2670\\u0026auto=format\\u0026fit=crop\"]", true, false, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Izmir, Turkey", 15000000m, "Modern Penthouse", "Satılık" },
                    { 6, 450.0, 4, 5, 0, "Villa", "TL", "Exclusive villa right on the beach.", 1, "VRF", "[\"https://images.unsplash.com/photo-1542718610-a1d656d1884c?q=80\\u0026w=2670\\u0026auto=format\\u0026fit=crop\"]", true, true, new DateTime(2026, 1, 26, 16, 14, 50, 618, DateTimeKind.Local).AddTicks(4480), "Cesme, Turkey", 25000000m, "Seaside Villa", "Satılık" }
                });
        }
    }
}
