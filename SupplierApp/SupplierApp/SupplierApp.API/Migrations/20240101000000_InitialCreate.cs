using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SupplierApp.API.Migrations;

/// <inheritdoc />
public partial class InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Suppliers",
            columns: table => new
            {
                Id          = table.Column<int>(nullable: false).Annotation("SqlServer:Identity", "1, 1"),
                Code        = table.Column<string>(maxLength: 10,  nullable: false),
                Name        = table.Column<string>(maxLength: 200, nullable: false),
                TelephoneNo = table.Column<string>(maxLength: 20,  nullable: false),
                CreatedAt   = table.Column<DateTime>(nullable: false),
                UpdatedAt   = table.Column<DateTime>(nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Suppliers", x => x.Id);
            });

        migrationBuilder.CreateIndex(name: "IX_Suppliers_Code", table: "Suppliers", column: "Code", unique: true);
        migrationBuilder.CreateIndex(name: "IX_Suppliers_Name", table: "Suppliers", column: "Name");

        // ── Seed data ────────────────────────────────────────────────────────
        migrationBuilder.InsertData(
            table: "Suppliers",
            columns: new[] { "Id","Code","Name","TelephoneNo","CreatedAt" },
            values: new object[,]
            {
                { 1,  "234",  "Eskom Holdings Limited",                                       "0860037566", DateTime.UtcNow },
                { 2,  "939",  "Focus Rooms (Pty) Ltd",                                        "0820776910", DateTime.UtcNow },
                { 3,  "34",   "GSM Electro",                                                  "0128110069", DateTime.UtcNow },
                { 4,  "1264", "Jody and Herman Investments CC",                               "0118864227", DateTime.UtcNow },
                { 5,  "5667", "Johan Le Roux Ingenieurswerke",                                "0233423390", DateTime.UtcNow },
                { 6,  "667",  "L. J. Ross t/a Petite Cafe'",                                 "0117868101", DateTime.UtcNow },
                { 7,  "45",   "L.A Auto Center CC t/a LA Body Works",                        "0219488412", DateTime.UtcNow },
                { 8,  "1351", "LG Tow-In CC",                                                 "0828044026", DateTime.UtcNow },
                { 9,  "1352", "LM Greyling t/a The Electric Advertiser",                     "0119545972", DateTime.UtcNow },
                { 10, "1437", "M.H Cloete Enterprises (Pty) Ltd t/a Rola Motors",            "0218418300", DateTime.UtcNow },
                { 11, "67",   "M.M Hydraulics CC",                                           "0114256578", DateTime.UtcNow },
                { 12, "1980", "Phulo Human Capital (Pty) Ltd",                                "0114755934", DateTime.UtcNow },
                { 13, "345",  "Picaro 115 CC t/a H2O CT Services",                           "0216745710", DateTime.UtcNow },
                { 14, "2279", "Safetygrip CC",                                                "0117086660", DateTime.UtcNow },
                { 15, "876",  "Safic (Pty) Ltd",                                              "0114064000", DateTime.UtcNow },
                { 16, "2549", "The Financial Planning Institute Of Southern Africa",          "0861000374", DateTime.UtcNow },
                { 17, "935",  "The Fitment Zone CC",                                          "0118234181", DateTime.UtcNow },
                { 18, "2693", "Turnweld Engineering CC",                                      "0115468790", DateTime.UtcNow },
                { 19, "6",    "Tutuka Motor Holdings Pty Ltd t/a Tutuka Motor Lab",           "0117044324", DateTime.UtcNow },
                { 20, "134",  "WP Exhaust Brake & Clutch t/a In Focus Fleet Services",       "0219055028", DateTime.UtcNow },
                { 21, "3277", "WP Sekuriteit",                                                "0233421732", DateTime.UtcNow },
                { 22, "53",   "Brietta Trading (Pty) Ltd",                                    "0115526000", DateTime.UtcNow },
                { 23, "392",  "C.N. Braam t/a CNB Electrical Services",                      "0832835399", DateTime.UtcNow },
                { 24, "625",  "Creative Crew (Pty) Ltd",                                      "0120040218", DateTime.UtcNow }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Suppliers");
    }
}
