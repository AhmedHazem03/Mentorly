using G_P2026.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace G_P2026.Infastructure.Context
{
    public class APP_Identity : IdentityDbContext<ApplicationUser, IdentityRole, string>
    {
        public APP_Identity(DbContextOptions<APP_Identity> options) : base(options) { }

        // ── New DbSets ──────────────────────────────────────────────────────
        public DbSet<Track> Tracks { get; set; }
        public DbSet<TrackMentor> TrackMentors { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Conversation> Conversations { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Material> Materials { get; set; }
        public DbSet<Download> Downloads { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<AiConversation> AiConversations { get; set; }
        public DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // ── Track ──────────────────────────────────────────────────────
            builder.Entity<Track>(e =>
            {
                e.Property(t => t.Name).HasMaxLength(100).IsRequired();
                e.Property(t => t.Type).HasMaxLength(20).IsRequired();
                e.Property(t => t.IsActive).HasDefaultValue(true);
                e.Property(t => t.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                e.HasIndex(t => t.Type).HasDatabaseName("IX_Tracks_Type");

                var listComparer = new ValueComparer<List<string>?>(
                    (c1, c2) => c1 != null && c2 != null ? c1.SequenceEqual(c2) : c1 == c2,
                    c => c == null ? 0 : c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                    c => c == null ? null : c.ToList()
                );

                e.Property(t => t.KeyTechnologies)
                 .HasConversion(
                     v => v == null ? null : System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions?)null),
                     v => DeserializeStringList(v)
                 )
                 .Metadata.SetValueComparer(listComparer);

                e.Property(t => t.LearningPath)
                 .HasConversion(
                     v => v == null ? null : System.Text.Json.JsonSerializer.Serialize(v, (System.Text.Json.JsonSerializerOptions?)null),
                     v => DeserializeStringList(v)
                 )
                 .Metadata.SetValueComparer(listComparer);
            });

            // ── TrackMentor ────────────────────────────────────────────────
            builder.Entity<TrackMentor>(e =>
            {
                e.Property(t => t.JoinedAt).HasDefaultValueSql("GETUTCDATE()");
                e.HasAlternateKey(t => new { t.TrackId, t.MentorId })
                 .HasName("UQ_TrackMentors_Track_Mentor");
                e.HasIndex(t => t.TrackId).HasDatabaseName("IX_TrackMentors_TrackId");
                e.HasIndex(t => t.MentorId).HasDatabaseName("IX_TrackMentors_MentorId");

                e.HasOne(t => t.Track)
                 .WithMany(t => t.TrackMentors)
                 .HasForeignKey(t => t.TrackId)
                 .HasConstraintName("FK_TrackMentors_Tracks_TrackId")
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne<ApplicationUser>()
                 .WithMany()
                 .HasForeignKey(t => t.MentorId)
                 .HasConstraintName("FK_TrackMentors_AspNetUsers_MentorId")
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // ── Session ────────────────────────────────────────────────────
            builder.Entity<Session>(e =>
            {
                e.Property(s => s.Status).HasMaxLength(20).IsRequired().HasDefaultValue("Pending");
                e.Property(s => s.SessionType).HasMaxLength(20);
                e.Property(s => s.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                e.HasIndex(s => s.Status).HasDatabaseName("IX_Sessions_Status");
                e.HasIndex(s => s.MentorId).HasDatabaseName("IX_Sessions_MentorId");
                e.HasIndex(s => s.StudentId).HasDatabaseName("IX_Sessions_StudentId");
                e.HasIndex(s => s.TrackId).HasDatabaseName("IX_Sessions_TrackId");
                e.HasIndex(s => new { s.MentorId, s.Status }).HasDatabaseName("IX_Sessions_MentorId_Status");
                e.HasIndex(s => new { s.StudentId, s.Status }).HasDatabaseName("IX_Sessions_StudentId_Status");

                e.HasOne(s => s.Track)
                 .WithMany(t => t.Sessions)
                 .HasForeignKey(s => s.TrackId)
                 .HasConstraintName("FK_Sessions_Tracks_TrackId")
                 .OnDelete(DeleteBehavior.SetNull);

                e.HasOne<ApplicationUser>()
                 .WithMany()
                 .HasForeignKey(s => s.MentorId)
                 .HasConstraintName("FK_Sessions_AspNetUsers_MentorId")
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne<ApplicationUser>()
                 .WithMany()
                 .HasForeignKey(s => s.StudentId)
                 .HasConstraintName("FK_Sessions_AspNetUsers_StudentId")
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ── Conversation ───────────────────────────────────────────────
            builder.Entity<Conversation>(e =>
            {
                e.Property(c => c.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                e.HasIndex(c => c.StudentId).HasDatabaseName("IX_Conversations_StudentId");
                e.HasIndex(c => c.MentorId).HasDatabaseName("IX_Conversations_MentorId");
                e.HasIndex(c => c.SessionId).HasDatabaseName("IX_Conversations_SessionId");
                e.HasIndex(c => c.LastMessageAt)
                 .IsDescending(true)
                 .HasDatabaseName("IX_Conversations_LastMessageAt");
                // Unique constraint — prevents duplicate conversations (Race Condition protection)
                e.HasIndex(c => new { c.StudentId, c.MentorId })
                 .IsUnique()
                 .HasDatabaseName("UQ_Conversations_Student_Mentor");

                e.HasOne(c => c.Session)
                 .WithMany(s => s.Conversations)
                 .HasForeignKey(c => c.SessionId)
                 .HasConstraintName("FK_Conversations_Sessions_SessionId")
                 .OnDelete(DeleteBehavior.SetNull);

                e.HasOne<ApplicationUser>()
                 .WithMany()
                 .HasForeignKey(c => c.StudentId)
                 .HasConstraintName("FK_Conversations_AspNetUsers_StudentId")
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne<ApplicationUser>()
                 .WithMany()
                 .HasForeignKey(c => c.MentorId)
                 .HasConstraintName("FK_Conversations_AspNetUsers_MentorId")
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ── Message ────────────────────────────────────────────────────
            builder.Entity<Message>(e =>
            {
                e.Property(m => m.MessageType).HasMaxLength(20).IsRequired().HasDefaultValue("Text");
                e.Property(m => m.IsRead).HasDefaultValue(false);
                e.Property(m => m.SentAt).HasDefaultValueSql("GETUTCDATE()");
                e.HasIndex(m => m.ConversationId).HasDatabaseName("IX_Messages_ConversationId");
                e.HasIndex(m => m.SenderId).HasDatabaseName("IX_Messages_SenderId");
                e.HasIndex(m => new { m.ConversationId, m.SentAt }).HasDatabaseName("IX_Messages_ConversationId_SentAt");
                e.HasIndex(m => new { m.ConversationId, m.IsRead }).HasDatabaseName("IX_Messages_ConversationId_IsRead");
                // Idempotency index — prevents duplicate messages on client retry.
                // Includes SenderId so each user has an independent namespace of
                // clientMessageIds per conversation (avoids false conflicts between users).
                e.HasIndex(m => new { m.ConversationId, m.SenderId, m.ClientMessageId })
                 .IsUnique()
                 .HasFilter("[ClientMessageId] IS NOT NULL")
                 .HasDatabaseName("IX_Messages_ConversationId_SenderId_ClientMessageId");
                // Composite index for MarkAsRead + GetUnreadCount queries
                e.HasIndex(m => new { m.ConversationId, m.SenderId, m.IsRead })
                 .HasDatabaseName("IX_Messages_ConversationId_SenderId_IsRead");

                e.HasOne(m => m.Conversation)
                 .WithMany(c => c.Messages)
                 .HasForeignKey(m => m.ConversationId)
                 .HasConstraintName("FK_Messages_Conversations_ConversationId")
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne<ApplicationUser>()
                 .WithMany()
                 .HasForeignKey(m => m.SenderId)
                 .HasConstraintName("FK_Messages_AspNetUsers_SenderId")
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ── Material ───────────────────────────────────────────────────
            builder.Entity<Material>(e =>
            {
                e.Property(m => m.Title).HasMaxLength(200).IsRequired();
                e.Property(m => m.Subject).HasMaxLength(100);
                e.Property(m => m.MaterialType).HasMaxLength(20);
                e.Property(m => m.FileType).HasMaxLength(20);
                e.Property(m => m.DownloadCount).HasDefaultValue(0);
                e.Property(m => m.UploadedAt).HasDefaultValueSql("GETUTCDATE()");
                e.HasIndex(m => m.UserId).HasDatabaseName("IX_Materials_UserId");
                e.HasIndex(m => m.TrackId).HasDatabaseName("IX_Materials_TrackId");
                e.HasIndex(m => new { m.Year, m.Subject }).HasDatabaseName("IX_Materials_Year_Subject");
                e.HasIndex(m => m.DownloadCount)
                 .IsDescending(true)
                 .HasDatabaseName("IX_Materials_DownloadCount");

                e.HasOne(m => m.Track)
                 .WithMany(t => t.Materials)
                 .HasForeignKey(m => m.TrackId)
                 .HasConstraintName("FK_Materials_Tracks_TrackId")
                 .OnDelete(DeleteBehavior.SetNull);

                e.HasOne<ApplicationUser>()
                 .WithMany()
                 .HasForeignKey(m => m.UserId)
                 .HasConstraintName("FK_Materials_AspNetUsers_UserId")
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // ── Download ───────────────────────────────────────────────────
            builder.Entity<Download>(e =>
            {
                e.Property(d => d.DeviceInfo).HasMaxLength(200);
                e.Property(d => d.DownloadedAt).HasDefaultValueSql("GETUTCDATE()");
                e.HasIndex(d => d.MaterialId).HasDatabaseName("IX_Downloads_MaterialId");
                e.HasIndex(d => d.UserId).HasDatabaseName("IX_Downloads_UserId");
                e.HasIndex(d => new { d.MaterialId, d.UserId }).HasDatabaseName("IX_Downloads_MaterialId_UserId");

                e.HasOne(d => d.Material)
                 .WithMany(m => m.Downloads)
                 .HasForeignKey(d => d.MaterialId)
                 .HasConstraintName("FK_Downloads_Materials_MaterialId")
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne<ApplicationUser>()
                 .WithMany()
                 .HasForeignKey(d => d.UserId)
                 .HasConstraintName("FK_Downloads_AspNetUsers_UserId")
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ── Review ─────────────────────────────────────────────────────
            builder.Entity<Review>(e =>
            {
                e.Property(r => r.IsAnonymous).HasDefaultValue(false);
                e.Property(r => r.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                e.HasIndex(r => r.StudentId).HasDatabaseName("IX_Reviews_StudentId");
                e.HasIndex(r => r.MentorId).HasDatabaseName("IX_Reviews_MentorId");
                e.HasIndex(r => r.SessionId).HasDatabaseName("IX_Reviews_SessionId");
                e.HasIndex(r => new { r.MentorId, r.Rating }).HasDatabaseName("IX_Reviews_MentorId_Rating");

                // SessionId is nullable → use a unique index, not alternate key
                e.HasIndex(r => new { r.StudentId, r.SessionId })
                 .IsUnique()
                 .HasDatabaseName("UQ_Reviews_Student_Session");

                e.HasOne(r => r.Session)
                 .WithMany(s => s.Reviews)
                 .HasForeignKey(r => r.SessionId)
                 .HasConstraintName("FK_Reviews_Sessions_SessionId")
                 .OnDelete(DeleteBehavior.SetNull);

                e.HasOne<ApplicationUser>()
                 .WithMany()
                 .HasForeignKey(r => r.StudentId)
                 .HasConstraintName("FK_Reviews_AspNetUsers_StudentId")
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne<ApplicationUser>()
                 .WithMany()
                 .HasForeignKey(r => r.MentorId)
                 .HasConstraintName("FK_Reviews_AspNetUsers_MentorId")
                 .OnDelete(DeleteBehavior.Restrict);
            });

            // ── AiConversation ─────────────────────────────────────────────
            builder.Entity<AiConversation>(e =>
            {
                e.Property(a => a.Query).IsRequired();
                e.Property(a => a.AiType).HasMaxLength(50);
                e.Property(a => a.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                e.HasIndex(a => a.UserId).HasDatabaseName("IX_AiConversations_UserId");
                e.HasIndex(a => new { a.UserId, a.CreatedAt })
                 .IsDescending(false, true)
                 .HasDatabaseName("IX_AiConversations_UserId_CreatedAt");

                e.HasOne<ApplicationUser>()
                 .WithMany()
                 .HasForeignKey(a => a.UserId)
                 .HasConstraintName("FK_AiConversations_AspNetUsers_UserId")
                 .OnDelete(DeleteBehavior.Cascade);
            });

            // ── Notification ───────────────────────────────────────────────
            builder.Entity<Notification>(e =>
            {
                e.Property(n => n.Title).HasMaxLength(200).IsRequired();
                e.Property(n => n.Type).HasMaxLength(50);
                e.Property(n => n.IsRead).HasDefaultValue(false);
                e.Property(n => n.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                e.HasIndex(n => n.UserId).HasDatabaseName("IX_Notifications_UserId");
                e.HasIndex(n => new { n.UserId, n.IsRead }).HasDatabaseName("IX_Notifications_UserId_IsRead");
                e.HasIndex(n => new { n.UserId, n.CreatedAt })
                 .IsDescending(false, true)
                 .HasDatabaseName("IX_Notifications_UserId_CreatedAt");

                e.HasOne<ApplicationUser>()
                 .WithMany()
                 .HasForeignKey(n => n.UserId)
                 .HasConstraintName("FK_Notifications_AspNetUsers_UserId")
                 .OnDelete(DeleteBehavior.Cascade);
});
        }

        private static List<string>? DeserializeStringList(string? v)
        {
            if (v == null) return null;
            var trimmed = v.TrimStart();
            if (trimmed.StartsWith('['))
                return System.Text.Json.JsonSerializer.Deserialize<List<string>>(v, (System.Text.Json.JsonSerializerOptions?)null);
            // legacy plain string — split by comma
            return v.Split(',', System.StringSplitOptions.RemoveEmptyEntries | System.StringSplitOptions.TrimEntries)
                    .ToList();
        }
    }
}

