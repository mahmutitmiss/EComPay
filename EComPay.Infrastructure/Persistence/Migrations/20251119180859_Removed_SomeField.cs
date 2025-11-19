using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EComPay.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Removed_SomeField : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TransactionId",
                table: "Orders");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TransactionId",
                table: "Orders",
                type: "TEXT",
                nullable: true);
        }
    }
}
