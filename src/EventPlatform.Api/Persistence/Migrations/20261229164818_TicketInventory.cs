using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EventPlatform.Api.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class TicketInventory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ticket_tiers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EventId = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Price = table.Column<decimal>(type: "numeric(12,2)", precision: 12, scale: 2, nullable: false),
                    Currency = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    InventoryType = table.Column<string>(type: "character varying(16)", maxLength: 16, nullable: false),
                    Capacity = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ticket_tiers", x => x.Id);
                    table.UniqueConstraint("AK_ticket_tiers_EventId_Id", x => new { x.EventId, x.Id });
                    table.CheckConstraint("ck_ticket_tiers_capacity", "\"Capacity\" > 0");
                    table.CheckConstraint("ck_ticket_tiers_price", "\"Price\" >= 0");
                    table.ForeignKey(
                        name: "FK_ticket_tiers_events_EventId",
                        column: x => x.EventId,
                        principalTable: "events",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "event_seats",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    EventId = table.Column<Guid>(type: "uuid", nullable: false),
                    TicketTierId = table.Column<Guid>(type: "uuid", nullable: false),
                    RowLabel = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false),
                    SeatNumber = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_event_seats", x => x.Id);
                    table.ForeignKey(
                        name: "FK_event_seats_ticket_tiers_EventId_TicketTierId",
                        columns: x => new { x.EventId, x.TicketTierId },
                        principalTable: "ticket_tiers",
                        principalColumns: new[] { "EventId", "Id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_event_seats_EventId_TicketTierId",
                table: "event_seats",
                columns: new[] { "EventId", "TicketTierId" });

            migrationBuilder.CreateIndex(
                name: "ux_event_seats_position",
                table: "event_seats",
                columns: new[] { "EventId", "RowLabel", "SeatNumber" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "event_seats");

            migrationBuilder.DropTable(
                name: "ticket_tiers");
        }
    }
}
