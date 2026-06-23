using Microsoft.EntityFrameworkCore;
using StudentEventManagementSystem.Core.Entities;

namespace StudentEventManagementSystem.Infrastructure.Data
{
    /// <summary>
    /// EF Core database context for the Student Event Management System.
    /// Models the Student &lt;-&gt; Event many-to-many relationship via the
    /// Registration join entity, plus the Feedback entity.
    /// </summary>
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Student> Students => Set<Student>();
        public DbSet<Event> Events => Set<Event>();
        public DbSet<Registration> Registrations => Set<Registration>();
        public DbSet<Feedback> Feedbacks => Set<Feedback>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ---------- Student ----------
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(s => s.StudentId);
                entity.Property(s => s.FullName).IsRequired().HasMaxLength(150);
                entity.Property(s => s.Email).IsRequired().HasMaxLength(150);
                entity.Property(s => s.RollNumber).IsRequired().HasMaxLength(50);
                entity.Property(s => s.Department).HasMaxLength(100);

                // A student's email and roll number must be unique.
                entity.HasIndex(s => s.Email).IsUnique();
                entity.HasIndex(s => s.RollNumber).IsUnique();
            });

            // ---------- Event ----------
            modelBuilder.Entity<Event>(entity =>
            {
                entity.HasKey(e => e.EventId);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(150);
                entity.Property(e => e.Venue).IsRequired().HasMaxLength(150);
                entity.Property(e => e.Description).HasMaxLength(2000);
                entity.Property(e => e.Category).HasMaxLength(50);

                entity.HasIndex(e => e.EventDate);
                entity.HasIndex(e => e.Venue);
            });

            // ---------- Registration (Student <-> Event many-to-many join entity) ----------
            modelBuilder.Entity<Registration>(entity =>
            {
                entity.HasKey(r => r.RegistrationId);

                entity.HasOne(r => r.Student)
                      .WithMany(s => s.Registrations)
                      .HasForeignKey(r => r.StudentId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(r => r.Event)
                      .WithMany(e => e.Registrations)
                      .HasForeignKey(r => r.EventId)
                      .OnDelete(DeleteBehavior.Cascade);

                // A student can register for the same event only once.
                entity.HasIndex(r => new { r.StudentId, r.EventId }).IsUnique();
            });

            // ---------- Feedback ----------
            modelBuilder.Entity<Feedback>(entity =>
            {
                entity.HasKey(f => f.FeedbackId);
                entity.Property(f => f.Comment).HasMaxLength(2000);
                entity.Property(f => f.Rating).IsRequired();

                entity.HasOne(f => f.Student)
                      .WithMany(s => s.Feedbacks)
                      .HasForeignKey(f => f.StudentId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(f => f.Event)
                      .WithMany(e => e.Feedbacks)
                      .HasForeignKey(f => f.EventId)
                      .OnDelete(DeleteBehavior.Cascade);

                // A student can only submit one feedback entry per event.
                entity.HasIndex(f => new { f.StudentId, f.EventId }).IsUnique();
            });
        }
    }
}
