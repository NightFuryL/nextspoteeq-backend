using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace NextSpoteeq.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddUserVolume : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "volume",
                table: "users",
                type: "integer",
                nullable: false,
                defaultValue: 75);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "volume",
                table: "users");
        }
    }
}
