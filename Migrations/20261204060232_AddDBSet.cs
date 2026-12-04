using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PALearn.Migrations;

/// <inheritdoc />
public partial class _20261204060232_AddDBSet : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Conversation_AspNetUsers_StudentId",
            table: "Conversation");

        migrationBuilder.DropForeignKey(
            name: "FK_Conversation_AspNetUsers_TutorId",
            table: "Conversation");

        migrationBuilder.DropForeignKey(
            name: "FK_Conversation_TutoringTransactions_TransactionId",
            table: "Conversation");

        migrationBuilder.DropForeignKey(
            name: "FK_Message_AspNetUsers_SenderId",
            table: "Message");

        migrationBuilder.DropForeignKey(
            name: "FK_Message_Conversation_ConversationId",
            table: "Message");

        migrationBuilder.DropForeignKey(
            name: "FK_SupportTicket_AspNetUsers_CustomerId",
            table: "SupportTicket");

        migrationBuilder.DropForeignKey(
            name: "FK_SupportTicket_AspNetUsers_ReportedUserId",
            table: "SupportTicket");

        migrationBuilder.DropForeignKey(
            name: "FK_SupportTicket_TutoringTransactions_TransactionId",
            table: "SupportTicket");

        migrationBuilder.DropForeignKey(
            name: "FK_TicketAttachment_SupportTicket_TicketId",
            table: "TicketAttachment");

        migrationBuilder.DropForeignKey(
            name: "FK_VerificationRequest_AspNetUsers_ApplicantId",
            table: "VerificationRequest");

        migrationBuilder.DropForeignKey(
            name: "FK_VerificationRequest_AspNetUsers_ReviewedById",
            table: "VerificationRequest");

        migrationBuilder.DropPrimaryKey(
            name: "PK_VerificationRequest",
            table: "VerificationRequest");

        migrationBuilder.DropPrimaryKey(
            name: "PK_TicketAttachment",
            table: "TicketAttachment");

        migrationBuilder.DropPrimaryKey(
            name: "PK_SupportTicket",
            table: "SupportTicket");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Message",
            table: "Message");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Conversation",
            table: "Conversation");

        migrationBuilder.RenameTable(
            name: "VerificationRequest",
            newName: "VerificationRequests");

        migrationBuilder.RenameTable(
            name: "TicketAttachment",
            newName: "TicketAttachments");

        migrationBuilder.RenameTable(
            name: "SupportTicket",
            newName: "SupportTickets");

        migrationBuilder.RenameTable(
            name: "Message",
            newName: "Messages");

        migrationBuilder.RenameTable(
            name: "Conversation",
            newName: "Conversations");

        migrationBuilder.RenameIndex(
            name: "IX_VerificationRequest_ReviewedById",
            table: "VerificationRequests",
            newName: "IX_VerificationRequests_ReviewedById");

        migrationBuilder.RenameIndex(
            name: "IX_VerificationRequest_ApplicantId",
            table: "VerificationRequests",
            newName: "IX_VerificationRequests_ApplicantId");

        migrationBuilder.RenameIndex(
            name: "IX_TicketAttachment_TicketId",
            table: "TicketAttachments",
            newName: "IX_TicketAttachments_TicketId");

        migrationBuilder.RenameIndex(
            name: "IX_SupportTicket_TransactionId",
            table: "SupportTickets",
            newName: "IX_SupportTickets_TransactionId");

        migrationBuilder.RenameIndex(
            name: "IX_SupportTicket_ReportedUserId",
            table: "SupportTickets",
            newName: "IX_SupportTickets_ReportedUserId");

        migrationBuilder.RenameIndex(
            name: "IX_SupportTicket_CustomerId",
            table: "SupportTickets",
            newName: "IX_SupportTickets_CustomerId");

        migrationBuilder.RenameIndex(
            name: "IX_Message_SenderId",
            table: "Messages",
            newName: "IX_Messages_SenderId");

        migrationBuilder.RenameIndex(
            name: "IX_Message_ConversationId_SentAt",
            table: "Messages",
            newName: "IX_Messages_ConversationId_SentAt");

        migrationBuilder.RenameIndex(
            name: "IX_Conversation_TutorId",
            table: "Conversations",
            newName: "IX_Conversations_TutorId");

        migrationBuilder.RenameIndex(
            name: "IX_Conversation_TransactionId",
            table: "Conversations",
            newName: "IX_Conversations_TransactionId");

        migrationBuilder.RenameIndex(
            name: "IX_Conversation_StudentId",
            table: "Conversations",
            newName: "IX_Conversations_StudentId");

        migrationBuilder.RenameIndex(
            name: "IX_Conversation_ExpiresAt",
            table: "Conversations",
            newName: "IX_Conversations_ExpiresAt");

        migrationBuilder.AddPrimaryKey(
            name: "PK_VerificationRequests",
            table: "VerificationRequests",
            column: "Id");

        migrationBuilder.AddPrimaryKey(
            name: "PK_TicketAttachments",
            table: "TicketAttachments",
            column: "Id");

        migrationBuilder.AddPrimaryKey(
            name: "PK_SupportTickets",
            table: "SupportTickets",
            column: "Id");

        migrationBuilder.AddPrimaryKey(
            name: "PK_Messages",
            table: "Messages",
            column: "Id");

        migrationBuilder.AddPrimaryKey(
            name: "PK_Conversations",
            table: "Conversations",
            column: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Conversations_AspNetUsers_StudentId",
            table: "Conversations",
            column: "StudentId",
            principalTable: "AspNetUsers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Conversations_AspNetUsers_TutorId",
            table: "Conversations",
            column: "TutorId",
            principalTable: "AspNetUsers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Conversations_TutoringTransactions_TransactionId",
            table: "Conversations",
            column: "TransactionId",
            principalTable: "TutoringTransactions",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Messages_AspNetUsers_SenderId",
            table: "Messages",
            column: "SenderId",
            principalTable: "AspNetUsers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Messages_Conversations_ConversationId",
            table: "Messages",
            column: "ConversationId",
            principalTable: "Conversations",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_SupportTickets_AspNetUsers_CustomerId",
            table: "SupportTickets",
            column: "CustomerId",
            principalTable: "AspNetUsers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_SupportTickets_AspNetUsers_ReportedUserId",
            table: "SupportTickets",
            column: "ReportedUserId",
            principalTable: "AspNetUsers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_SupportTickets_TutoringTransactions_TransactionId",
            table: "SupportTickets",
            column: "TransactionId",
            principalTable: "TutoringTransactions",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_TicketAttachments_SupportTickets_TicketId",
            table: "TicketAttachments",
            column: "TicketId",
            principalTable: "SupportTickets",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_VerificationRequests_AspNetUsers_ApplicantId",
            table: "VerificationRequests",
            column: "ApplicantId",
            principalTable: "AspNetUsers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_VerificationRequests_AspNetUsers_ReviewedById",
            table: "VerificationRequests",
            column: "ReviewedById",
            principalTable: "AspNetUsers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Conversations_AspNetUsers_StudentId",
            table: "Conversations");

        migrationBuilder.DropForeignKey(
            name: "FK_Conversations_AspNetUsers_TutorId",
            table: "Conversations");

        migrationBuilder.DropForeignKey(
            name: "FK_Conversations_TutoringTransactions_TransactionId",
            table: "Conversations");

        migrationBuilder.DropForeignKey(
            name: "FK_Messages_AspNetUsers_SenderId",
            table: "Messages");

        migrationBuilder.DropForeignKey(
            name: "FK_Messages_Conversations_ConversationId",
            table: "Messages");

        migrationBuilder.DropForeignKey(
            name: "FK_SupportTickets_AspNetUsers_CustomerId",
            table: "SupportTickets");

        migrationBuilder.DropForeignKey(
            name: "FK_SupportTickets_AspNetUsers_ReportedUserId",
            table: "SupportTickets");

        migrationBuilder.DropForeignKey(
            name: "FK_SupportTickets_TutoringTransactions_TransactionId",
            table: "SupportTickets");

        migrationBuilder.DropForeignKey(
            name: "FK_TicketAttachments_SupportTickets_TicketId",
            table: "TicketAttachments");

        migrationBuilder.DropForeignKey(
            name: "FK_VerificationRequests_AspNetUsers_ApplicantId",
            table: "VerificationRequests");

        migrationBuilder.DropForeignKey(
            name: "FK_VerificationRequests_AspNetUsers_ReviewedById",
            table: "VerificationRequests");

        migrationBuilder.DropPrimaryKey(
            name: "PK_VerificationRequests",
            table: "VerificationRequests");

        migrationBuilder.DropPrimaryKey(
            name: "PK_TicketAttachments",
            table: "TicketAttachments");

        migrationBuilder.DropPrimaryKey(
            name: "PK_SupportTickets",
            table: "SupportTickets");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Messages",
            table: "Messages");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Conversations",
            table: "Conversations");

        migrationBuilder.RenameTable(
            name: "VerificationRequests",
            newName: "VerificationRequest");

        migrationBuilder.RenameTable(
            name: "TicketAttachments",
            newName: "TicketAttachment");

        migrationBuilder.RenameTable(
            name: "SupportTickets",
            newName: "SupportTicket");

        migrationBuilder.RenameTable(
            name: "Messages",
            newName: "Message");

        migrationBuilder.RenameTable(
            name: "Conversations",
            newName: "Conversation");

        migrationBuilder.RenameIndex(
            name: "IX_VerificationRequests_ReviewedById",
            table: "VerificationRequest",
            newName: "IX_VerificationRequest_ReviewedById");

        migrationBuilder.RenameIndex(
            name: "IX_VerificationRequests_ApplicantId",
            table: "VerificationRequest",
            newName: "IX_VerificationRequest_ApplicantId");

        migrationBuilder.RenameIndex(
            name: "IX_TicketAttachments_TicketId",
            table: "TicketAttachment",
            newName: "IX_TicketAttachment_TicketId");

        migrationBuilder.RenameIndex(
            name: "IX_SupportTickets_TransactionId",
            table: "SupportTicket",
            newName: "IX_SupportTicket_TransactionId");

        migrationBuilder.RenameIndex(
            name: "IX_SupportTickets_ReportedUserId",
            table: "SupportTicket",
            newName: "IX_SupportTicket_ReportedUserId");

        migrationBuilder.RenameIndex(
            name: "IX_SupportTickets_CustomerId",
            table: "SupportTicket",
            newName: "IX_SupportTicket_CustomerId");

        migrationBuilder.RenameIndex(
            name: "IX_Messages_SenderId",
            table: "Message",
            newName: "IX_Message_SenderId");

        migrationBuilder.RenameIndex(
            name: "IX_Messages_ConversationId_SentAt",
            table: "Message",
            newName: "IX_Message_ConversationId_SentAt");

        migrationBuilder.RenameIndex(
            name: "IX_Conversations_TutorId",
            table: "Conversation",
            newName: "IX_Conversation_TutorId");

        migrationBuilder.RenameIndex(
            name: "IX_Conversations_TransactionId",
            table: "Conversation",
            newName: "IX_Conversation_TransactionId");

        migrationBuilder.RenameIndex(
            name: "IX_Conversations_StudentId",
            table: "Conversation",
            newName: "IX_Conversation_StudentId");

        migrationBuilder.RenameIndex(
            name: "IX_Conversations_ExpiresAt",
            table: "Conversation",
            newName: "IX_Conversation_ExpiresAt");

        migrationBuilder.AddPrimaryKey(
            name: "PK_VerificationRequest",
            table: "VerificationRequest",
            column: "Id");

        migrationBuilder.AddPrimaryKey(
            name: "PK_TicketAttachment",
            table: "TicketAttachment",
            column: "Id");

        migrationBuilder.AddPrimaryKey(
            name: "PK_SupportTicket",
            table: "SupportTicket",
            column: "Id");

        migrationBuilder.AddPrimaryKey(
            name: "PK_Message",
            table: "Message",
            column: "Id");

        migrationBuilder.AddPrimaryKey(
            name: "PK_Conversation",
            table: "Conversation",
            column: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Conversation_AspNetUsers_StudentId",
            table: "Conversation",
            column: "StudentId",
            principalTable: "AspNetUsers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Conversation_AspNetUsers_TutorId",
            table: "Conversation",
            column: "TutorId",
            principalTable: "AspNetUsers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Conversation_TutoringTransactions_TransactionId",
            table: "Conversation",
            column: "TransactionId",
            principalTable: "TutoringTransactions",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Message_AspNetUsers_SenderId",
            table: "Message",
            column: "SenderId",
            principalTable: "AspNetUsers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_Message_Conversation_ConversationId",
            table: "Message",
            column: "ConversationId",
            principalTable: "Conversation",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_SupportTicket_AspNetUsers_CustomerId",
            table: "SupportTicket",
            column: "CustomerId",
            principalTable: "AspNetUsers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_SupportTicket_AspNetUsers_ReportedUserId",
            table: "SupportTicket",
            column: "ReportedUserId",
            principalTable: "AspNetUsers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_SupportTicket_TutoringTransactions_TransactionId",
            table: "SupportTicket",
            column: "TransactionId",
            principalTable: "TutoringTransactions",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_TicketAttachment_SupportTicket_TicketId",
            table: "TicketAttachment",
            column: "TicketId",
            principalTable: "SupportTicket",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);

        migrationBuilder.AddForeignKey(
            name: "FK_VerificationRequest_AspNetUsers_ApplicantId",
            table: "VerificationRequest",
            column: "ApplicantId",
            principalTable: "AspNetUsers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_VerificationRequest_AspNetUsers_ReviewedById",
            table: "VerificationRequest",
            column: "ReviewedById",
            principalTable: "AspNetUsers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Restrict);
    }
}
