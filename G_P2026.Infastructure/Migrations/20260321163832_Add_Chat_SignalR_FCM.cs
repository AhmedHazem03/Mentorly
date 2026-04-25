using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace G_P2026.Infastructure.Migrations
{
    /// <inheritdoc />
    public partial class Add_Chat_SignalR_FCM : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ClientMessageId",
                table: "Messages",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "FcmDeviceToken",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Messages_ConversationId_ClientMessageId",
                table: "Messages",
                columns: new[] { "ConversationId", "ClientMessageId" },
                unique: true,
                filter: "[ClientMessageId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_ConversationId_SenderId_IsRead",
                table: "Messages",
                columns: new[] { "ConversationId", "SenderId", "IsRead" });

            migrationBuilder.CreateIndex(
                name: "UQ_Conversations_Student_Mentor",
                table: "Conversations",
                columns: new[] { "StudentId", "MentorId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Messages_ConversationId_ClientMessageId",
                table: "Messages");

            migrationBuilder.DropIndex(
                name: "IX_Messages_ConversationId_SenderId_IsRead",
                table: "Messages");

            migrationBuilder.DropIndex(
                name: "UQ_Conversations_Student_Mentor",
                table: "Conversations");

            migrationBuilder.DropColumn(
                name: "ClientMessageId",
                table: "Messages");

            migrationBuilder.DropColumn(
                name: "FcmDeviceToken",
                table: "AspNetUsers");
        }
    }
}
