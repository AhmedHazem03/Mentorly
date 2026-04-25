using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace G_P2026.Infastructure.Migrations
{
    /// <inheritdoc />
    public partial class Fix_IdempotencyIndex_AddSenderId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Drop the old index that only covered (ConversationId, ClientMessageId).
            // This caused false duplicate-key conflicts when two different users
            // happened to use the same clientMessageId in the same conversation
            // (e.g. the Swagger default GUID 3fa85f64-...).
            migrationBuilder.DropIndex(
                name: "IX_Messages_ConversationId_ClientMessageId",
                table: "Messages");

            // Create a new index that includes SenderId, giving each user an
            // independent namespace of clientMessageIds per conversation.
            // The idempotency check in ChatService.SendMessageAsync already
            // filters by (ConversationId, SenderId, ClientMessageId) — now the
            // DB constraint matches that logic exactly.
            migrationBuilder.CreateIndex(
                name: "IX_Messages_ConversationId_SenderId_ClientMessageId",
                table: "Messages",
                columns: new[] { "ConversationId", "SenderId", "ClientMessageId" },
                unique: true,
                filter: "[ClientMessageId] IS NOT NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Messages_ConversationId_SenderId_ClientMessageId",
                table: "Messages");

            migrationBuilder.CreateIndex(
                name: "IX_Messages_ConversationId_ClientMessageId",
                table: "Messages",
                columns: new[] { "ConversationId", "ClientMessageId" },
                unique: true,
                filter: "[ClientMessageId] IS NOT NULL");
        }
    }
}
