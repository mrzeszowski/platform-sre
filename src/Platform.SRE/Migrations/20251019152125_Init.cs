using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Platform.SRE.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "sre");

            migrationBuilder.CreateTable(
                name: "ErrorBudgetWindow",
                schema: "sre",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ServiceId = table.Column<Guid>(type: "uuid", nullable: false),
                    SloTarget = table.Column<double>(type: "double precision", nullable: false),
                    Budget = table.Column<TimeSpan>(type: "interval", nullable: false),
                    StartUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    EndUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Consumed = table.Column<TimeSpan>(type: "interval", nullable: false),
                    BurnRate = table.Column<double>(type: "double precision", nullable: false),
                    State = table.Column<int>(type: "integer", nullable: false),
                    Version = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ErrorBudgetWindow", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ErrorBudgetWindow",
                schema: "sre");
        }
    }
}
