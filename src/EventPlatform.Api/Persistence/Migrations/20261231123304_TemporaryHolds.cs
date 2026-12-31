using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventPlatform.Api.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class TemporaryHolds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "reservation_holds",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    TicketTierId = table.Column<Guid>(type: "uuid", nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    ExpiresAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    Status = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reservation_holds", x => x.Id);
                    table.CheckConstraint("ck_reservation_holds_quantity", "\"Quantity\" > 0");
                    table.ForeignKey(
                        name: "FK_reservation_holds_ticket_tiers_TicketTierId",
                        column: x => x.TicketTierId,
                        principalTable: "ticket_tiers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "reservation_hold_seats",
                columns: table => new
                {
                    HoldId = table.Column<Guid>(type: "uuid", nullable: false),
                    SeatId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reservation_hold_seats", x => new { x.HoldId, x.SeatId });
                    table.ForeignKey(
                        name: "FK_reservation_hold_seats_event_seats_SeatId",
                        column: x => x.SeatId,
                        principalTable: "event_seats",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_reservation_hold_seats_reservation_holds_HoldId",
                        column: x => x.HoldId,
                        principalTable: "reservation_holds",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_reservation_hold_seats_SeatId",
                table: "reservation_hold_seats",
                column: "SeatId");

            migrationBuilder.CreateIndex(
                name: "IX_reservation_holds_Status_ExpiresAt",
                table: "reservation_holds",
                columns: new[] { "Status", "ExpiresAt" });

            migrationBuilder.CreateIndex(
                name: "IX_reservation_holds_TicketTierId_Status_ExpiresAt",
                table: "reservation_holds",
                columns: new[] { "TicketTierId", "Status", "ExpiresAt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "reservation_hold_seats");

            migrationBuilder.DropTable(
                name: "reservation_holds");
        }
    }
}
