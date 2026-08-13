using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MchTrack.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddDeliveryOutcome : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "DeliveryComplications",
                table: "Pregnancies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DeliveryMode",
                table: "Pregnancies",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PlaceOfDelivery",
                table: "Pregnancies",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DeliveryComplications",
                table: "Pregnancies");

            migrationBuilder.DropColumn(
                name: "DeliveryMode",
                table: "Pregnancies");

            migrationBuilder.DropColumn(
                name: "PlaceOfDelivery",
                table: "Pregnancies");
        }
    }
}
