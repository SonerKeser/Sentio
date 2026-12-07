using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Sentio.Sunucu.Veri.Gocler
{
    /// <inheritdoc />
    public partial class DenemeHesaplari : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "Deneme",
                table: "Ogretmenler",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Deneme",
                table: "Ogretmenler");
        }
    }
}
