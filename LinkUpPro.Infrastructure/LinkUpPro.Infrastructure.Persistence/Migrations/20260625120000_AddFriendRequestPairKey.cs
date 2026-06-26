using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LinkUpPro.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddFriendRequestPairKey : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_FriendRequests_SenderId_ReceiverId",
                table: "FriendRequests");

            migrationBuilder.AddColumn<string>(
                name: "PairKey",
                table: "FriendRequests",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql("""
                UPDATE [FriendRequests]
                SET [PairKey] = CASE
                    WHEN [SenderId] <= [ReceiverId] THEN [SenderId] + '|' + [ReceiverId]
                    ELSE [ReceiverId] + '|' + [SenderId]
                END
                """);

            migrationBuilder.CreateIndex(
                name: "IX_FriendRequests_PairKey",
                table: "FriendRequests",
                column: "PairKey",
                unique: true,
                filter: "[Status] = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_FriendRequests_PairKey",
                table: "FriendRequests");

            migrationBuilder.DropColumn(
                name: "PairKey",
                table: "FriendRequests");

            migrationBuilder.CreateIndex(
                name: "IX_FriendRequests_SenderId_ReceiverId",
                table: "FriendRequests",
                columns: new[] { "SenderId", "ReceiverId" },
                unique: true,
                filter: "[Status] = 1");
        }
    }
}
