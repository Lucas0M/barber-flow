using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BarberFlow.Api.Migrations;

/// <inheritdoc />
public partial class _20261229173518_AddServiceCheckConstraints : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddCheckConstraint(
            name: "CK_Services_DurationInMinutes",
            table: "Services",
            sql: " \"DurationInMinutes\" > 0");

        migrationBuilder.AddCheckConstraint(
            name: "CK_Services_Price",
            table: "Services",
            sql: " \"Price\" > 0");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropCheckConstraint(
            name: "CK_Services_DurationInMinutes",
            table: "Services");

        migrationBuilder.DropCheckConstraint(
            name: "CK_Services_Price",
            table: "Services");
    }
}
