using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnlineShop.DataLayer.Migrations
{
    /// <inheritdoc />
    public partial class AddUpdateTRS : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Transactions_UserWallets_UserWalletId",
                table: "Transactions");

            migrationBuilder.DropIndex(
                name: "IX_Transactions_UserWalletId",
                table: "Transactions");

            migrationBuilder.DropColumn(
                name: "UserWalletId",
                table: "Transactions");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserWalletId",
                table: "Transactions",
                type: "nvarchar(450)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_UserWalletId",
                table: "Transactions",
                column: "UserWalletId");

            migrationBuilder.AddForeignKey(
                name: "FK_Transactions_UserWallets_UserWalletId",
                table: "Transactions",
                column: "UserWalletId",
                principalTable: "UserWallets",
                principalColumn: "Id");
        }
    }
}
