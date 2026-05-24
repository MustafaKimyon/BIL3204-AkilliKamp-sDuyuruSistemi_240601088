using SmartCampus.Domain.Entities;
using SmartCampus.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace SmartCampus.Infrastructure.Data;

public class SmartCampusDbContext : DbContext
{
    public SmartCampusDbContext(DbContextOptions<SmartCampusDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Announcement> Announcements => Set<Announcement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasDiscriminator(u => u.Role)
                .HasValue<Student>(Role.Student)
                .HasValue<Teacher>(Role.Teacher);
        });

        modelBuilder.Entity<Announcement>(entity =>
        {
            entity.HasDiscriminator<string>("AnnouncementType")
                .HasValue<ExamAnnouncement>("Exam")
                .HasValue<EventAnnouncement>("Event");

            entity.HasOne(a => a.Author)
                .WithMany()
                .HasForeignKey(a => a.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Teacher>().HasData(
            new Teacher
            {
                Id = 1,
                Name = "Ahmet Yılmaz",
                Email = "ahmetyilmaz@bakircay.edu.tr",
                Password = "ahmetPassword1",
                Role = Role.Teacher,
                Department = "Bilgisayar Mühendisliği",
                PreferredNotificationType = NotificationType.Email
            },
            new Teacher
            {
                Id = 2,
                Name = "Elif Kaya",
                Email = "elifkaya@bakircay.edu.tr",
                Password = "elifPassword2",
                Role = Role.Teacher,
                Department = "Bilgisayar Mühendisliği",
                PreferredNotificationType = NotificationType.Push
            });

        modelBuilder.Entity<Student>().HasData(
            new Student
            {
                Id = 3,
                Name = "Mustafa Kimyon",
                Email = "mustafakimyon@bakircay.edu.tr",
                Password = "mustafaPassword3",
                Role = Role.Student,
                StudentNumber = "210000000",
                PreferredNotificationType = NotificationType.SMS
            },
            new Student
            {
                Id = 4,
                Name = "Ayşe Demir",
                Email = "aysedemir@bakircay.edu.tr",
                Password = "aysePassword4",
                Role = Role.Student,
                StudentNumber = "210000001",
                PreferredNotificationType = NotificationType.Push
            },
            new Student
            {
                Id = 5,
                Name = "Mehmet Çelik",
                Email = "mehmetcelik@bakircay.edu.tr",
                Password = "mehmetPassword5",
                Role = Role.Student,
                StudentNumber = "210000002",
                PreferredNotificationType = NotificationType.Email
            },
            new Student
            {
                Id = 6,
                Name = "Fatma Şahin",
                Email = "fatmasahin@bakircay.edu.tr",
                Password = "fatmaPassword6",
                Role = Role.Student,
                StudentNumber = "210000003",
                PreferredNotificationType = NotificationType.SMS
            });
    }
}
