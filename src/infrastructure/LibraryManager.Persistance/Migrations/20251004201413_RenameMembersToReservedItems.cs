using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LibraryManager.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class RenameMembersToReservedItems : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Members_Books_BookId",
                table: "Members");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Members",
                table: "Members");

            migrationBuilder.RenameTable(
                name: "Members",
                newName: "ReservedItems");

            migrationBuilder.RenameIndex(
                name: "IX_Members_BookId",
                table: "ReservedItems",
                newName: "IX_ReservedItems_BookId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ReservedItems",
                table: "ReservedItems",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ReservedItems_Books_BookId",
                table: "ReservedItems",
                column: "BookId",
                principalTable: "Books",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReservedItems_Books_BookId",
                table: "ReservedItems");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ReservedItems",
                table: "ReservedItems");

            migrationBuilder.RenameTable(
                name: "ReservedItems",
                newName: "Members");

            migrationBuilder.RenameIndex(
                name: "IX_ReservedItems_BookId",
                table: "Members",
                newName: "IX_Members_BookId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Members",
                table: "Members",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Members_Books_BookId",
                table: "Members",
                column: "BookId",
                principalTable: "Books",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
