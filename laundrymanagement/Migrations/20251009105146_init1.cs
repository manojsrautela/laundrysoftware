using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace laundrymanagement.Migrations
{
    /// <inheritdoc />
    public partial class init1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderItmes_Orders_OrderId",
                table: "OrderItmes");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderItmes_Services_ServiceId",
                table: "OrderItmes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrderItmes",
                table: "OrderItmes");

            migrationBuilder.RenameTable(
                name: "OrderItmes",
                newName: "OrderItems");

            migrationBuilder.RenameIndex(
                name: "IX_OrderItmes_ServiceId",
                table: "OrderItems",
                newName: "IX_OrderItems_ServiceId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderItmes_OrderId",
                table: "OrderItems",
                newName: "IX_OrderItems_OrderId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrderItems",
                table: "OrderItems",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_Orders_OrderId",
                table: "OrderItems",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItems_Services_ServiceId",
                table: "OrderItems",
                column: "ServiceId",
                principalTable: "Services",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrderItems_Orders_OrderId",
                table: "OrderItems");

            migrationBuilder.DropForeignKey(
                name: "FK_OrderItems_Services_ServiceId",
                table: "OrderItems");

            migrationBuilder.DropPrimaryKey(
                name: "PK_OrderItems",
                table: "OrderItems");

            migrationBuilder.RenameTable(
                name: "OrderItems",
                newName: "OrderItmes");

            migrationBuilder.RenameIndex(
                name: "IX_OrderItems_ServiceId",
                table: "OrderItmes",
                newName: "IX_OrderItmes_ServiceId");

            migrationBuilder.RenameIndex(
                name: "IX_OrderItems_OrderId",
                table: "OrderItmes",
                newName: "IX_OrderItmes_OrderId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_OrderItmes",
                table: "OrderItmes",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItmes_Orders_OrderId",
                table: "OrderItmes",
                column: "OrderId",
                principalTable: "Orders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_OrderItmes_Services_ServiceId",
                table: "OrderItmes",
                column: "ServiceId",
                principalTable: "Services",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
