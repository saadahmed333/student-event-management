using StudentEventManagementSystem.Core.Entities;

namespace StudentEventManagementSystem.Infrastructure.Data
{
    /// <summary>
    /// Seeds a small amount of sample data on startup (development convenience only).
    /// Safe to call repeatedly - it only seeds when the tables are empty.
    /// </summary>
    public static class DbInitializer
    {
        public static void Seed(AppDbContext context)
        {
            // NOTE: pending migrations are applied separately in Program.cs via
            // context.Database.Migrate() before this method is called.
            if (!context.Students.Any())
            {
                context.Students.AddRange(
                    new Student { FullName = "Ayesha Khan", Email = "ayesha.khan@university.edu", RollNumber = "BSE-101", Department = "Software Engineering" },
                    new Student { FullName = "Bilal Ahmed", Email = "bilal.ahmed@university.edu", RollNumber = "BSE-102", Department = "Software Engineering" },
                    new Student { FullName = "Sara Malik", Email = "sara.malik@university.edu", RollNumber = "BCS-201", Department = "Computer Science" }
                );
            }

            if (!context.Events.Any())
            {
                context.Events.AddRange(
                    new Event
                    {
                        Title = "AI & Machine Learning Workshop",
                        Description = "A hands-on workshop covering the fundamentals of AI and machine learning.",
                        Venue = "Main Auditorium",
                        EventDate = DateTime.UtcNow.AddDays(14),
                        Capacity = 100,
                        Category = "Technical"
                    },
                    new Event
                    {
                        Title = "Annual Sports Gala",
                        Description = "University-wide sports competition across multiple disciplines.",
                        Venue = "Sports Complex",
                        EventDate = DateTime.UtcNow.AddDays(30),
                        Capacity = 500,
                        Category = "Sports"
                    },
                    new Event
                    {
                        Title = "Freshers Orientation",
                        Description = "Orientation session for newly admitted students.",
                        Venue = "Seminar Hall A",
                        EventDate = DateTime.UtcNow.AddDays(-5),
                        Capacity = 200,
                        Category = "Academic"
                    }
                );
            }

            context.SaveChanges();

            // Pre-register the first student for the past "Freshers Orientation" event
            // so the sample feedback request in StudentEventManagementSystem.API.http
            // works immediately after a fresh seed (feedback requires prior registration).
            if (!context.Registrations.Any())
            {
                var firstStudent = context.Students.OrderBy(s => s.StudentId).First();
                var pastEvent = context.Events.OrderBy(e => e.EventDate).First();

                context.Registrations.Add(new Registration
                {
                    StudentId = firstStudent.StudentId,
                    EventId = pastEvent.EventId,
                    RegisteredAt = pastEvent.EventDate.AddDays(-3)
                });

                context.SaveChanges();
            }
        }
    }
}
