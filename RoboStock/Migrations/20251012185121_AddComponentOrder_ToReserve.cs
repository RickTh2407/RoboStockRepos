using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoboStock.Migrations
{
    /// <inheritdoc />
    public partial class AddComponentOrder_ToReserve : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "ToReserve",
                table: "ComponentOrder",
                type: "int",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "ComponentOrder",
                keyColumns: new[] { "ComponentId", "OrderId" },
                keyValues: new object[] { 1, 1 },
                column: "ToReserve",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ToReserve",
                table: "ComponentOrder");
        }
    }
}
