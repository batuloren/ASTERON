using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Asteron.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "List",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    boardId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ArchivedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ArchivedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsArchived = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_List", x => x.Id);
                    table.ForeignKey(
                        name: "FK_List_User_ArchivedBy",
                        column: x => x.ArchivedBy,
                        principalTable: "User",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_List_User_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "User",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_List_User_DeletedBy",
                        column: x => x.DeletedBy,
                        principalTable: "User",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Workspaces",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ArchivedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Workspaces", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Workspaces_User_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "User",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TaskCard",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    listId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Priority = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DueDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Position = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DoneAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ArchivedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ArchivedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsArchived = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskCard", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaskCard_List_listId",
                        column: x => x.listId,
                        principalTable: "List",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TaskCard_User_ArchivedBy",
                        column: x => x.ArchivedBy,
                        principalTable: "User",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TaskCard_User_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "User",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TaskCard_User_DeletedBy",
                        column: x => x.DeletedBy,
                        principalTable: "User",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Board",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    workspaceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    Position = table.Column<int>(type: "int", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ArchivedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsArchived = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Board", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Board_User_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "User",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Board_Workspaces_workspaceId",
                        column: x => x.workspaceId,
                        principalTable: "Workspaces",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "WorkspaceMember",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    userId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    workspaceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkspaceMember", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkspaceMember_User_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "User",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_WorkspaceMember_User_userId",
                        column: x => x.userId,
                        principalTable: "User",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_WorkspaceMember_Workspaces_workspaceId",
                        column: x => x.workspaceId,
                        principalTable: "Workspaces",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "WorkspaceTag",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false),
                    workspaceId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkspaceTag", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkspaceTag_User_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "User",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_WorkspaceTag_Workspaces_workspaceId",
                        column: x => x.workspaceId,
                        principalTable: "Workspaces",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TaskCardAttachment",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    taskCardId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FullPath = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskCardAttachment", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaskCardAttachment_TaskCard_taskCardId",
                        column: x => x.taskCardId,
                        principalTable: "TaskCard",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TaskCardMember",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    userId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    taskCardId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskCardMember", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaskCardMember_TaskCard_taskCardId",
                        column: x => x.taskCardId,
                        principalTable: "TaskCard",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TaskCardMember_User_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "User",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TaskCardMember_User_userId",
                        column: x => x.userId,
                        principalTable: "User",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TaskCardTag",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    taskCardId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaskCardTag", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TaskCardTag_TaskCard_taskCardId",
                        column: x => x.taskCardId,
                        principalTable: "TaskCard",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_TaskCardTag_User_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "User",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "BoardMember",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    userId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    boardId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BoardMember", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BoardMember_Board_boardId",
                        column: x => x.boardId,
                        principalTable: "Board",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BoardMember_User_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "User",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BoardMember_User_userId",
                        column: x => x.userId,
                        principalTable: "User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "BoardTag",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: false),
                    boardId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedBy = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BoardTag", x => x.Id);
                    table.ForeignKey(
                        name: "FK_BoardTag_Board_boardId",
                        column: x => x.boardId,
                        principalTable: "Board",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_BoardTag_User_CreatedBy",
                        column: x => x.CreatedBy,
                        principalTable: "User",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Board_CreatedBy",
                table: "Board",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Board_workspaceId",
                table: "Board",
                column: "workspaceId");

            migrationBuilder.CreateIndex(
                name: "IX_BoardMember_boardId",
                table: "BoardMember",
                column: "boardId");

            migrationBuilder.CreateIndex(
                name: "IX_BoardMember_CreatedBy",
                table: "BoardMember",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_BoardMember_userId",
                table: "BoardMember",
                column: "userId");

            migrationBuilder.CreateIndex(
                name: "IX_BoardTag_boardId",
                table: "BoardTag",
                column: "boardId");

            migrationBuilder.CreateIndex(
                name: "IX_BoardTag_CreatedBy",
                table: "BoardTag",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_List_ArchivedBy",
                table: "List",
                column: "ArchivedBy");

            migrationBuilder.CreateIndex(
                name: "IX_List_CreatedBy",
                table: "List",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_List_DeletedBy",
                table: "List",
                column: "DeletedBy");

            migrationBuilder.CreateIndex(
                name: "IX_TaskCard_ArchivedBy",
                table: "TaskCard",
                column: "ArchivedBy");

            migrationBuilder.CreateIndex(
                name: "IX_TaskCard_CreatedBy",
                table: "TaskCard",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_TaskCard_DeletedBy",
                table: "TaskCard",
                column: "DeletedBy");

            migrationBuilder.CreateIndex(
                name: "IX_TaskCard_listId",
                table: "TaskCard",
                column: "listId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskCardAttachment_taskCardId",
                table: "TaskCardAttachment",
                column: "taskCardId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskCardMember_CreatedBy",
                table: "TaskCardMember",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_TaskCardMember_taskCardId",
                table: "TaskCardMember",
                column: "taskCardId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskCardMember_userId",
                table: "TaskCardMember",
                column: "userId");

            migrationBuilder.CreateIndex(
                name: "IX_TaskCardTag_CreatedBy",
                table: "TaskCardTag",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_TaskCardTag_taskCardId",
                table: "TaskCardTag",
                column: "taskCardId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkspaceMember_CreatedBy",
                table: "WorkspaceMember",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_WorkspaceMember_userId",
                table: "WorkspaceMember",
                column: "userId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkspaceMember_workspaceId",
                table: "WorkspaceMember",
                column: "workspaceId");

            migrationBuilder.CreateIndex(
                name: "IX_Workspaces_CreatedBy",
                table: "Workspaces",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_WorkspaceTag_CreatedBy",
                table: "WorkspaceTag",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_WorkspaceTag_workspaceId",
                table: "WorkspaceTag",
                column: "workspaceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BoardMember");

            migrationBuilder.DropTable(
                name: "BoardTag");

            migrationBuilder.DropTable(
                name: "TaskCardAttachment");

            migrationBuilder.DropTable(
                name: "TaskCardMember");

            migrationBuilder.DropTable(
                name: "TaskCardTag");

            migrationBuilder.DropTable(
                name: "WorkspaceMember");

            migrationBuilder.DropTable(
                name: "WorkspaceTag");

            migrationBuilder.DropTable(
                name: "Board");

            migrationBuilder.DropTable(
                name: "TaskCard");

            migrationBuilder.DropTable(
                name: "Workspaces");

            migrationBuilder.DropTable(
                name: "List");

            migrationBuilder.DropTable(
                name: "User");
        }
    }
}
