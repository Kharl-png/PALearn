using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PALearn.Models;

namespace PALearn.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Subject> Subjects => Set<Subject>();
        public DbSet<UserSubject> UserSubjects => Set<UserSubject>();
        public DbSet<UserSkill> UserSkills => Set<UserSkill>();
        public DbSet<TutorAvailability> TutorAvailabilities => Set<TutorAvailability>();
        public DbSet<TutoringRequest> TutoringRequests => Set<TutoringRequest>();
        public DbSet<RequestSubject> RequestSubjects => Set<RequestSubject>();
        public DbSet<TutorApplication> TutorApplications => Set<TutorApplication>();
        public DbSet<TutoringTransaction> TutoringTransactions => Set<TutoringTransaction>();
        public DbSet<Conversation> Conversations => Set<Conversation>();
        public DbSet<Message> Messages => Set<Message>();
        public DbSet<VerificationRequest> VerificationRequests => Set<VerificationRequest>();
        public DbSet<SupportTicket> SupportTickets => Set<SupportTicket>();
        public DbSet<TicketAttachment> TicketAttachments => Set<TicketAttachment>();
        public DbSet<UserBan> UserBans => Set<UserBan>();
        public DbSet<TransactionPayment> TransactionPayments => Set<TransactionPayment>();
        public DbSet<SessionMaterial> SessionMaterials => Set<SessionMaterial>();
        public DbSet<Notification> Notifications => Set<Notification>();

        // Store every enum as readable text ("Pending") instead of a number
        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            base.ConfigureConventions(configurationBuilder);
            configurationBuilder.Properties<Enum>().HaveConversion<string>().HaveMaxLength(30);
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder); // keep this, Identity needs it

            builder.Entity<UserSubject>()
                .HasKey(us => new { us.UserId, us.SubjectId });

            // Free-text tutor skills (one row per skill, no duplicates per user)
            builder.Entity<UserSkill>(s =>
            {
                s.HasOne(x => x.User).WithMany(u => u.Skills)
                    .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
                s.HasIndex(x => new { x.UserId, x.Name }).IsUnique();
            });

            // Weekly available hours (many slots per tutor)
            builder.Entity<TutorAvailability>(a =>
            {
                a.HasOne(x => x.User).WithMany(u => u.Availability)
                    .HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
                a.HasIndex(x => x.UserId);
            });

            builder.Entity<RequestSubject>()
                .HasKey(rs => new { rs.RequestId, rs.SubjectId });

            // Deleting a user must never silently delete their requests or money records
            builder.Entity<TutoringRequest>()
                .HasOne(r => r.Author).WithMany()
                .HasForeignKey(r => r.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<TutorApplication>()
                .HasOne(a => a.Applicant).WithMany()
                .HasForeignKey(a => a.ApplicantId)
                .OnDelete(DeleteBehavior.Restrict);

            // One application per tutor per request
            builder.Entity<TutorApplication>()
                .HasIndex(a => new { a.RequestId, a.ApplicantId }).IsUnique();

            builder.Entity<TutoringTransaction>(t =>
            {
                t.HasOne(x => x.Student).WithMany().HasForeignKey(x => x.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);
                t.HasOne(x => x.Tutor).WithMany().HasForeignKey(x => x.TutorId)
                    .OnDelete(DeleteBehavior.Restrict);
                t.HasOne(x => x.Request).WithMany().HasForeignKey(x => x.RequestId)
                    .OnDelete(DeleteBehavior.Restrict);

                // One transaction per request
                t.HasIndex(x => x.RequestId).IsUnique();
            });

            builder.Entity<Conversation>(c =>
            {
                c.HasOne(x => x.Student).WithMany().HasForeignKey(x => x.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);
                c.HasOne(x => x.Tutor).WithMany().HasForeignKey(x => x.TutorId)
                    .OnDelete(DeleteBehavior.Restrict);
                c.HasOne(x => x.Transaction).WithMany().HasForeignKey(x => x.TransactionId)
                    .OnDelete(DeleteBehavior.Restrict);

                c.HasIndex(x => x.TransactionId).IsUnique(); // one chat per transaction
                c.HasIndex(x => x.ExpiresAt);                // fast lookup for the cleanup job
            });

            builder.Entity<Message>(m =>
            {
                m.HasOne(x => x.Conversation).WithMany(c => c.Messages)
                    .HasForeignKey(x => x.ConversationId)
                    .OnDelete(DeleteBehavior.Cascade);       // deleting a chat deletes its messages
                m.HasOne(x => x.Sender).WithMany().HasForeignKey(x => x.SenderId)
                    .OnDelete(DeleteBehavior.Restrict);
                m.HasIndex(x => new { x.ConversationId, x.SentAt });
            });

            builder.Entity<VerificationRequest>(v =>
            {
                v.HasOne(x => x.Applicant).WithMany().HasForeignKey(x => x.ApplicantId)
                    .OnDelete(DeleteBehavior.Restrict);
                v.HasOne(x => x.ReviewedBy).WithMany().HasForeignKey(x => x.ReviewedById)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            builder.Entity<SupportTicket>(t =>
            {
                t.HasOne(x => x.Customer).WithMany().HasForeignKey(x => x.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);
                t.HasOne(x => x.ReportedUser).WithMany().HasForeignKey(x => x.ReportedUserId)
                    .OnDelete(DeleteBehavior.Restrict);
                t.HasOne(x => x.Transaction).WithMany().HasForeignKey(x => x.TransactionId)
                    .OnDelete(DeleteBehavior.Restrict);
                t.HasMany(x => x.Attachments).WithOne(a => a.Ticket).HasForeignKey(a => a.TicketId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<TransactionPayment>(p =>
            {
                p.HasOne(x => x.Transaction).WithMany(t => t.Payments)
                    .HasForeignKey(x => x.TransactionId).OnDelete(DeleteBehavior.Restrict);
                p.HasOne(x => x.RecordedBy).WithMany()
                    .HasForeignKey(x => x.RecordedById).OnDelete(DeleteBehavior.Restrict);
                p.HasIndex(x => x.TransactionId);
            });

            builder.Entity<SessionMaterial>(m =>
            {
                m.HasOne(x => x.Transaction).WithMany()
                    .HasForeignKey(x => x.TransactionId).OnDelete(DeleteBehavior.Restrict);
                m.HasIndex(x => x.TransactionId);
            });

            builder.Entity<Notification>(n =>
            {
                n.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);
                n.HasIndex(x => new { x.UserId, x.CreatedAt });
            });
        }
    }
}