using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RoboStock.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Components_Reports_ReportId",
                table: "Components");

            migrationBuilder.DropForeignKey(
                name: "FK_PaternosterCabinets_Reports_ReportId",
                table: "PaternosterCabinets");

            migrationBuilder.DropIndex(
                name: "IX_Boxes_PaternosterId",
                table: "Boxes");

            migrationBuilder.AlterColumn<int>(
                name: "ReportId",
                table: "PaternosterCabinets",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "Type",
                table: "Orders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                table: "Components",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30)
                .Annotation("Relational:ColumnOrder", 1);

            migrationBuilder.AlterColumn<int>(
                name: "ReportId",
                table: "Components",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Category",
                table: "Components",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30)
                .Annotation("Relational:ColumnOrder", 0);

            migrationBuilder.AlterColumn<int>(
                name: "ReportId",
                table: "Boxes",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "Position",
                table: "Boxes",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30);

            migrationBuilder.UpdateData(
                table: "Boxes",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Position", "ReportId" },
                values: new object[] { 1, null });

            migrationBuilder.UpdateData(
                table: "Components",
                keyColumn: "Id",
                keyValue: 1,
                column: "ReportId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Orders",
                keyColumn: "Id",
                keyValue: 1,
                column: "Type",
                value: "Verzamelen");

            migrationBuilder.UpdateData(
                table: "PaternosterCabinets",
                keyColumn: "Id",
                keyValue: 1,
                column: "ReportId",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_Components_Category_Type",
                table: "Components",
                columns: new[] { "Category", "Type" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Boxes_PaternosterId_Position",
                table: "Boxes",
                columns: new[] { "PaternosterId", "Position" },
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Components_Reports_ReportId",
                table: "Components",
                column: "ReportId",
                principalTable: "Reports",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PaternosterCabinets_Reports_ReportId",
                table: "PaternosterCabinets",
                column: "ReportId",
                principalTable: "Reports",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Components_Reports_ReportId",
                table: "Components");

            migrationBuilder.DropForeignKey(
                name: "FK_PaternosterCabinets_Reports_ReportId",
                table: "PaternosterCabinets");

            migrationBuilder.DropIndex(
                name: "IX_Components_Category_Type",
                table: "Components");

            migrationBuilder.DropIndex(
                name: "IX_Boxes_PaternosterId_Position",
                table: "Boxes");

            migrationBuilder.DropColumn(
                name: "Type",
                table: "Orders");

            migrationBuilder.AlterColumn<int>(
                name: "ReportId",
                table: "PaternosterCabinets",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Type",
                table: "Components",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30)
                .OldAnnotation("Relational:ColumnOrder", 1);

            migrationBuilder.AlterColumn<int>(
                name: "ReportId",
                table: "Components",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Category",
                table: "Components",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(30)",
                oldMaxLength: 30)
                .OldAnnotation("Relational:ColumnOrder", 0);

            migrationBuilder.AlterColumn<int>(
                name: "ReportId",
                table: "Boxes",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Position",
                table: "Boxes",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.UpdateData(
                table: "Boxes",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Position", "ReportId" },
                values: new object[] { "1", 1 });

            migrationBuilder.UpdateData(
                table: "Components",
                keyColumn: "Id",
                keyValue: 1,
                column: "ReportId",
                value: 1);

            migrationBuilder.UpdateData(
                table: "PaternosterCabinets",
                keyColumn: "Id",
                keyValue: 1,
                column: "ReportId",
                value: 1);

            migrationBuilder.CreateIndex(
                name: "IX_Boxes_PaternosterId",
                table: "Boxes",
                column: "PaternosterId");

            migrationBuilder.AddForeignKey(
                name: "FK_Components_Reports_ReportId",
                table: "Components",
                column: "ReportId",
                principalTable: "Reports",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PaternosterCabinets_Reports_ReportId",
                table: "PaternosterCabinets",
                column: "ReportId",
                principalTable: "Reports",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
