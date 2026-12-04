using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PALearn.Migrations;

/// <inheritdoc />
public partial class _20261204042425_InitialMigrate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "AspNetRoles",
            columns: table => new
            {
                Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Name = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetRoles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUsers",
            columns: table => new
            {
                Id = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Course = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                YearLevel = table.Column<byte>(type: "tinyint", nullable: true),
                Section = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                Gender = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                Gpa = table.Column<decimal>(type: "decimal(3,2)", precision: 3, scale: 2, nullable: true),
                Bio = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                IsVerified = table.Column<bool>(type: "bit", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                TermsAcceptedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                UserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedUserName = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                Email = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                NormalizedEmail = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: true),
                EmailConfirmed = table.Column<bool>(type: "bit", nullable: false),
                PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: true),
                SecurityStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ConcurrencyStamp = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                PhoneNumberConfirmed = table.Column<bool>(type: "bit", nullable: false),
                TwoFactorEnabled = table.Column<bool>(type: "bit", nullable: false),
                LockoutEnd = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: true),
                LockoutEnabled = table.Column<bool>(type: "bit", nullable: false),
                AccessFailedCount = table.Column<int>(type: "int", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUsers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "Subjects",
            columns: table => new
            {
                Id = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Category = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                IsActive = table.Column<bool>(type: "bit", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Subjects", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "AspNetRoleClaims",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "AspNetRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserClaims",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                ClaimType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ClaimValue = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                table.ForeignKey(
                    name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserLogins",
            columns: table => new
            {
                LoginProvider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                ProviderKey = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                ProviderDisplayName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                table.ForeignKey(
                    name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserRoles",
            columns: table => new
            {
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                RoleId = table.Column<string>(type: "nvarchar(450)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                table.ForeignKey(
                    name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                    column: x => x.RoleId,
                    principalTable: "AspNetRoles",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "AspNetUserTokens",
            columns: table => new
            {
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                LoginProvider = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                Name = table.Column<string>(type: "nvarchar(128)", maxLength: 128, nullable: false),
                Value = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                table.ForeignKey(
                    name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "TutoringRequests",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                AuthorId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                DurationValue = table.Column<int>(type: "int", nullable: false),
                DurationUnit = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Location = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Modality = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                Budget = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                StruggleLevel = table.Column<int>(type: "int", nullable: false),
                Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                IsArchived = table.Column<bool>(type: "bit", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TutoringRequests", x => x.Id);
                table.ForeignKey(
                    name: "FK_TutoringRequests_AspNetUsers_AuthorId",
                    column: x => x.AuthorId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "VerificationRequest",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ApplicantId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Type = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                FilePath = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: false),
                Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                RejectionReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                ReviewedById = table.Column<string>(type: "nvarchar(450)", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                ReviewedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_VerificationRequest", x => x.Id);
                table.ForeignKey(
                    name: "FK_VerificationRequest_AspNetUsers_ApplicantId",
                    column: x => x.ApplicantId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_VerificationRequest_AspNetUsers_ReviewedById",
                    column: x => x.ReviewedById,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "UserSubjects",
            columns: table => new
            {
                UserId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                SubjectId = table.Column<string>(type: "nvarchar(20)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserSubjects", x => new { x.UserId, x.SubjectId });
                table.ForeignKey(
                    name: "FK_UserSubjects_AspNetUsers_UserId",
                    column: x => x.UserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_UserSubjects_Subjects_SubjectId",
                    column: x => x.SubjectId,
                    principalTable: "Subjects",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "RequestSubjects",
            columns: table => new
            {
                RequestId = table.Column<long>(type: "bigint", nullable: false),
                SubjectId = table.Column<string>(type: "nvarchar(20)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RequestSubjects", x => new { x.RequestId, x.SubjectId });
                table.ForeignKey(
                    name: "FK_RequestSubjects_Subjects_SubjectId",
                    column: x => x.SubjectId,
                    principalTable: "Subjects",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_RequestSubjects_TutoringRequests_RequestId",
                    column: x => x.RequestId,
                    principalTable: "TutoringRequests",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "TutorApplications",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RequestId = table.Column<long>(type: "bigint", nullable: false),
                ApplicantId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Message = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TutorApplications", x => x.Id);
                table.ForeignKey(
                    name: "FK_TutorApplications_AspNetUsers_ApplicantId",
                    column: x => x.ApplicantId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_TutorApplications_TutoringRequests_RequestId",
                    column: x => x.RequestId,
                    principalTable: "TutoringRequests",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "TutoringTransactions",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                RequestId = table.Column<long>(type: "bigint", nullable: false),
                StudentId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                TutorId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Fee = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                DownPayment = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                TotalPaid = table.Column<decimal>(type: "decimal(8,2)", precision: 8, scale: 2, nullable: false),
                Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                AcceptedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                StartedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                EndedAt = table.Column<DateTime>(type: "datetime2", nullable: true),
                EndReason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                TutorRating = table.Column<byte>(type: "tinyint", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TutoringTransactions", x => x.Id);
                table.ForeignKey(
                    name: "FK_TutoringTransactions_AspNetUsers_StudentId",
                    column: x => x.StudentId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_TutoringTransactions_AspNetUsers_TutorId",
                    column: x => x.TutorId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_TutoringTransactions_TutoringRequests_RequestId",
                    column: x => x.RequestId,
                    principalTable: "TutoringRequests",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Conversation",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                StudentId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                TutorId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                TransactionId = table.Column<long>(type: "bigint", nullable: true),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                ExpiresAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                DeletedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Conversation", x => x.Id);
                table.ForeignKey(
                    name: "FK_Conversation_AspNetUsers_StudentId",
                    column: x => x.StudentId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Conversation_AspNetUsers_TutorId",
                    column: x => x.TutorId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Conversation_TutoringTransactions_TransactionId",
                    column: x => x.TransactionId,
                    principalTable: "TutoringTransactions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "SupportTicket",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                CustomerId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Title = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Description = table.Column<string>(type: "nvarchar(3000)", maxLength: 3000, nullable: false),
                TransactionId = table.Column<long>(type: "bigint", nullable: true),
                ReportedUserId = table.Column<string>(type: "nvarchar(450)", nullable: true),
                Status = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                ResolvedAt = table.Column<DateTime>(type: "datetime2", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_SupportTicket", x => x.Id);
                table.ForeignKey(
                    name: "FK_SupportTicket_AspNetUsers_CustomerId",
                    column: x => x.CustomerId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_SupportTicket_AspNetUsers_ReportedUserId",
                    column: x => x.ReportedUserId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_SupportTicket_TutoringTransactions_TransactionId",
                    column: x => x.TransactionId,
                    principalTable: "TutoringTransactions",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "Message",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                ConversationId = table.Column<long>(type: "bigint", nullable: false),
                SenderId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                Content = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false),
                SentAt = table.Column<DateTime>(type: "datetime2", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Message", x => x.Id);
                table.ForeignKey(
                    name: "FK_Message_AspNetUsers_SenderId",
                    column: x => x.SenderId,
                    principalTable: "AspNetUsers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_Message_Conversation_ConversationId",
                    column: x => x.ConversationId,
                    principalTable: "Conversation",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateTable(
            name: "TicketAttachment",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                TicketId = table.Column<long>(type: "bigint", nullable: false),
                FilePath = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TicketAttachment", x => x.Id);
                table.ForeignKey(
                    name: "FK_TicketAttachment_SupportTicket_TicketId",
                    column: x => x.TicketId,
                    principalTable: "SupportTicket",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_AspNetRoleClaims_RoleId",
            table: "AspNetRoleClaims",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "RoleNameIndex",
            table: "AspNetRoles",
            column: "NormalizedName",
            unique: true,
            filter: "[NormalizedName] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserClaims_UserId",
            table: "AspNetUserClaims",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserLogins_UserId",
            table: "AspNetUserLogins",
            column: "UserId");

        migrationBuilder.CreateIndex(
            name: "IX_AspNetUserRoles_RoleId",
            table: "AspNetUserRoles",
            column: "RoleId");

        migrationBuilder.CreateIndex(
            name: "EmailIndex",
            table: "AspNetUsers",
            column: "NormalizedEmail");

        migrationBuilder.CreateIndex(
            name: "UserNameIndex",
            table: "AspNetUsers",
            column: "NormalizedUserName",
            unique: true,
            filter: "[NormalizedUserName] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Conversation_ExpiresAt",
            table: "Conversation",
            column: "ExpiresAt");

        migrationBuilder.CreateIndex(
            name: "IX_Conversation_StudentId",
            table: "Conversation",
            column: "StudentId");

        migrationBuilder.CreateIndex(
            name: "IX_Conversation_TransactionId",
            table: "Conversation",
            column: "TransactionId",
            unique: true,
            filter: "[TransactionId] IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_Conversation_TutorId",
            table: "Conversation",
            column: "TutorId");

        migrationBuilder.CreateIndex(
            name: "IX_Message_ConversationId_SentAt",
            table: "Message",
            columns: new[] { "ConversationId", "SentAt" });

        migrationBuilder.CreateIndex(
            name: "IX_Message_SenderId",
            table: "Message",
            column: "SenderId");

        migrationBuilder.CreateIndex(
            name: "IX_RequestSubjects_SubjectId",
            table: "RequestSubjects",
            column: "SubjectId");

        migrationBuilder.CreateIndex(
            name: "IX_SupportTicket_CustomerId",
            table: "SupportTicket",
            column: "CustomerId");

        migrationBuilder.CreateIndex(
            name: "IX_SupportTicket_ReportedUserId",
            table: "SupportTicket",
            column: "ReportedUserId");

        migrationBuilder.CreateIndex(
            name: "IX_SupportTicket_TransactionId",
            table: "SupportTicket",
            column: "TransactionId");

        migrationBuilder.CreateIndex(
            name: "IX_TicketAttachment_TicketId",
            table: "TicketAttachment",
            column: "TicketId");

        migrationBuilder.CreateIndex(
            name: "IX_TutorApplications_ApplicantId",
            table: "TutorApplications",
            column: "ApplicantId");

        migrationBuilder.CreateIndex(
            name: "IX_TutorApplications_RequestId_ApplicantId",
            table: "TutorApplications",
            columns: new[] { "RequestId", "ApplicantId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_TutoringRequests_AuthorId",
            table: "TutoringRequests",
            column: "AuthorId");

        migrationBuilder.CreateIndex(
            name: "IX_TutoringTransactions_RequestId",
            table: "TutoringTransactions",
            column: "RequestId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_TutoringTransactions_StudentId",
            table: "TutoringTransactions",
            column: "StudentId");

        migrationBuilder.CreateIndex(
            name: "IX_TutoringTransactions_TutorId",
            table: "TutoringTransactions",
            column: "TutorId");

        migrationBuilder.CreateIndex(
            name: "IX_UserSubjects_SubjectId",
            table: "UserSubjects",
            column: "SubjectId");

        migrationBuilder.CreateIndex(
            name: "IX_VerificationRequest_ApplicantId",
            table: "VerificationRequest",
            column: "ApplicantId");

        migrationBuilder.CreateIndex(
            name: "IX_VerificationRequest_ReviewedById",
            table: "VerificationRequest",
            column: "ReviewedById");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "AspNetRoleClaims");

        migrationBuilder.DropTable(
            name: "AspNetUserClaims");

        migrationBuilder.DropTable(
            name: "AspNetUserLogins");

        migrationBuilder.DropTable(
            name: "AspNetUserRoles");

        migrationBuilder.DropTable(
            name: "AspNetUserTokens");

        migrationBuilder.DropTable(
            name: "Message");

        migrationBuilder.DropTable(
            name: "RequestSubjects");

        migrationBuilder.DropTable(
            name: "TicketAttachment");

        migrationBuilder.DropTable(
            name: "TutorApplications");

        migrationBuilder.DropTable(
            name: "UserSubjects");

        migrationBuilder.DropTable(
            name: "VerificationRequest");

        migrationBuilder.DropTable(
            name: "AspNetRoles");

        migrationBuilder.DropTable(
            name: "Conversation");

        migrationBuilder.DropTable(
            name: "SupportTicket");

        migrationBuilder.DropTable(
            name: "Subjects");

        migrationBuilder.DropTable(
            name: "TutoringTransactions");

        migrationBuilder.DropTable(
            name: "TutoringRequests");

        migrationBuilder.DropTable(
            name: "AspNetUsers");
    }
}
