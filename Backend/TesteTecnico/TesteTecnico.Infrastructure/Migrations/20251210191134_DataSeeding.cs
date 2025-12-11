using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TesteTecnico.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class DataSeeding : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Leads",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Status = table.Column<int>(type: "int", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Suburb = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Category = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ContactFullName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactPhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactEmail = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FinalPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Leads", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Leads",
                columns: new[] { "Id", "Category", "ContactEmail", "ContactFullName", "ContactPhoneNumber", "DateCreated", "Description", "FinalPrice", "Price", "Status", "Suburb" },
                values: new object[,]
                {
                    { 1L, "Painting", "michael.j@email.com", "Michael Johnson", "(212) 555-0101", new DateTime(2025, 12, 8, 7, 0, 0, 0, DateTimeKind.Local), "Need to paint apartment.", 0.00m, 2500.00m, 0, "Manhattan, NY" },
                    { 2L, "Plumbing", "jessica.davis@email.com", "Jessica Davis", "(323) 555-0102", new DateTime(2025, 12, 8, 7, 30, 0, 0, DateTimeKind.Local), "Urgent leak repair.", 0.00m, 750.00m, 0, "Hollywood, CA" },
                    { 3L, "Electrician", "robert.smith@email.com", "Robert Smith", "(305) 555-0103", new DateTime(2025, 12, 8, 8, 0, 0, 0, DateTimeKind.Local), "Installation of new light fixtures.", 0.00m, 1200.00m, 0, "Miami Beach, FL" },
                    { 4L, "Landscaping", "emily.wilson@email.com", "Emily Wilson", "(312) 555-0104", new DateTime(2025, 12, 8, 8, 15, 0, 0, DateTimeKind.Local), "Complete overhaul of a backyard garden.", 0.00m, 3500.00m, 0, "Chicago, IL" },
                    { 5L, "Carpentry", "david.chen@email.com", "David Chen", "(206) 555-0105", new DateTime(2025, 12, 8, 8, 30, 0, 0, DateTimeKind.Local), "Need custom-built bookshelves.", 0.00m, 1800.00m, 0, "Seattle, WA" },
                    { 6L, "HVAC", "sarah.miller@email.com", "Sarah Miller", "(512) 555-0106", new DateTime(2025, 12, 8, 8, 45, 0, 0, DateTimeKind.Local), "Maintenance check for a central AC unit.", 0.00m, 450.00m, 0, "Austin, TX" },
                    { 7L, "Roofing", "john.oconnell@email.com", "John O'Connell", "(617) 555-0107", new DateTime(2025, 12, 5, 9, 0, 0, 0, DateTimeKind.Local), "Minor shingle replacement.", 0.00m, 950.00m, 0, "Boston, MA" },
                    { 8L, "Cleaning", "linda.garcia@email.com", "Linda Garcia", "(720) 555-0108", new DateTime(2025, 12, 7, 10, 0, 0, 0, DateTimeKind.Local), "Deep clean for a house.", 0.00m, 300.00m, 0, "Denver, CO" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Leads");
        }
    }
}
