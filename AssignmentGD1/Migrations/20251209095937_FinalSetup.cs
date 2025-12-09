using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AssignmentGD1.Migrations
{
    /// <inheritdoc />
    public partial class FinalSetup : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GameMode",
                columns: table => new
                {
                    GameModeID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModeName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GameMode", x => x.GameModeID);
                });

            migrationBuilder.CreateTable(
                name: "Item",
                columns: table => new
                {
                    ItemID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ItemName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Value = table.Column<int>(type: "int", nullable: false),
                    ItemType = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Item", x => x.ItemID);
                });

            migrationBuilder.CreateTable(
                name: "Vehicle",
                columns: table => new
                {
                    VehicleID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    VehicleName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SpeedBonus = table.Column<decimal>(type: "decimal(4,2)", nullable: false),
                    Value = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vehicle", x => x.VehicleID);
                });

            migrationBuilder.CreateTable(
                name: "Account",
                columns: table => new
                {
                    PlayerID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    EXP = table.Column<int>(type: "int", nullable: false),
                    RegistrationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CurrentModeID = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Account", x => x.PlayerID);
                    table.ForeignKey(
                        name: "FK_Account_GameMode_CurrentModeID",
                        column: x => x.CurrentModeID,
                        principalTable: "GameMode",
                        principalColumn: "GameModeID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TransactionHistory",
                columns: table => new
                {
                    TransactionID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PlayerID = table.Column<int>(type: "int", nullable: false),
                    PurchasedItemID = table.Column<int>(type: "int", nullable: true),
                    PurchasedVehicleID = table.Column<int>(type: "int", nullable: true),
                    PricePaid = table.Column<int>(type: "int", nullable: false),
                    TransactionDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransactionHistory", x => x.TransactionID);
                    table.ForeignKey(
                        name: "FK_TransactionHistory_Account_PlayerID",
                        column: x => x.PlayerID,
                        principalTable: "Account",
                        principalColumn: "PlayerID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TransactionHistory_Item_PurchasedItemID",
                        column: x => x.PurchasedItemID,
                        principalTable: "Item",
                        principalColumn: "ItemID");
                    table.ForeignKey(
                        name: "FK_TransactionHistory_Vehicle_PurchasedVehicleID",
                        column: x => x.PurchasedVehicleID,
                        principalTable: "Vehicle",
                        principalColumn: "VehicleID");
                });

            migrationBuilder.InsertData(
                table: "GameMode",
                columns: new[] { "GameModeID", "Description", "ModeName" },
                values: new object[,]
                {
                    { 1, "", "Survival" },
                    { 2, "", "Creative" },
                    { 3, "", "Adventure" }
                });

            migrationBuilder.InsertData(
                table: "Account",
                columns: new[] { "PlayerID", "CurrentModeID", "EXP", "Email", "PasswordHash", "RegistrationDate", "Username" },
                values: new object[] { 1, 1, 100, "test@mc.com", "hashed", new DateTime(2025, 12, 9, 0, 0, 0, 0, DateTimeKind.Local), "TestPlayer" });

            migrationBuilder.CreateIndex(
                name: "IX_Account_CurrentModeID",
                table: "Account",
                column: "CurrentModeID");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionHistory_PlayerID",
                table: "TransactionHistory",
                column: "PlayerID");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionHistory_PurchasedItemID",
                table: "TransactionHistory",
                column: "PurchasedItemID");

            migrationBuilder.CreateIndex(
                name: "IX_TransactionHistory_PurchasedVehicleID",
                table: "TransactionHistory",
                column: "PurchasedVehicleID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TransactionHistory");

            migrationBuilder.DropTable(
                name: "Account");

            migrationBuilder.DropTable(
                name: "Item");

            migrationBuilder.DropTable(
                name: "Vehicle");

            migrationBuilder.DropTable(
                name: "GameMode");
        }
    }
}
