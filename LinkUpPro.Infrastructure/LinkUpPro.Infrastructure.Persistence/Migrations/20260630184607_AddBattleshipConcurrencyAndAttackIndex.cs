using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LinkUpPro.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddBattleshipConcurrencyAndAttackIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Attacks_GameId_Row_Column",
                table: "Attacks");

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                table: "Games",
                type: "rowversion",
                rowVersion: true,
                nullable: false,
                defaultValue: new byte[0]);

            migrationBuilder.CreateIndex(
                name: "IX_Attacks_GameId_AttackerId_Row_Column",
                table: "Attacks",
                columns: new[] { "GameId", "AttackerId", "Row", "Column" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Attacks_GameId_AttackerId_Row_Column",
                table: "Attacks");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                table: "Games");

            migrationBuilder.CreateIndex(
                name: "IX_Attacks_GameId_Row_Column",
                table: "Attacks",
                columns: new[] { "GameId", "Row", "Column" },
                unique: true);
        }
    }
}
