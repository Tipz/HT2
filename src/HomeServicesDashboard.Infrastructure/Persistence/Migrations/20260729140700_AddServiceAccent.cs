using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HomeServicesDashboard.Infrastructure.Persistence.Migrations;

/// <inheritdoc />
public partial class AddServiceAccent : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Accent",
            table: "HomeServices",
            type: "TEXT",
            maxLength: 16,
            nullable: false,
            defaultValue: "blue");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Accent",
            table: "HomeServices");
    }
}
