using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Asteron.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class ConfigureCascadeDelete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Board_Workspaces_workspaceId",
                table: "Board");

            migrationBuilder.DropForeignKey(
                name: "FK_TaskCard_List_listId",
                table: "TaskCard");

            migrationBuilder.CreateIndex(
                name: "IX_List_boardId",
                table: "List",
                column: "boardId");

            migrationBuilder.AddForeignKey(
                name: "FK_Board_Workspaces_workspaceId",
                table: "Board",
                column: "workspaceId",
                principalTable: "Workspaces",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_List_Board_boardId",
                table: "List",
                column: "boardId",
                principalTable: "Board",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_TaskCard_List_listId",
                table: "TaskCard",
                column: "listId",
                principalTable: "List",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Board_Workspaces_workspaceId",
                table: "Board");

            migrationBuilder.DropForeignKey(
                name: "FK_List_Board_boardId",
                table: "List");

            migrationBuilder.DropForeignKey(
                name: "FK_TaskCard_List_listId",
                table: "TaskCard");

            migrationBuilder.DropIndex(
                name: "IX_List_boardId",
                table: "List");

            migrationBuilder.AddForeignKey(
                name: "FK_Board_Workspaces_workspaceId",
                table: "Board",
                column: "workspaceId",
                principalTable: "Workspaces",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_TaskCard_List_listId",
                table: "TaskCard",
                column: "listId",
                principalTable: "List",
                principalColumn: "Id");
        }
    }
}
