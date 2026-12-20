using Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using DAL;
namespace DAL
{
    public class LibraryContext : DbContext
    {
        public DbSet<LibrarySubject> LibrarySubjects { get; set; }
        public DbSet<LibraryBook> LibraryBooks { get; set; }
        public DbSet<BookChapter> BookChapters { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Loan> Loans { get; set; }
        public DbSet<Reservation> Reservations { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Data Source=DESKTOP-SVITPH4;Initial Catalog=SylabusDB_Teacher;Integrated Security=True;Trust Server Certificate=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<LibrarySubject>()
                .HasMany(s => s.LibraryBooks)
                .WithOne(b => b.LibrarySubject)
                .HasForeignKey(b => b.LibrarySubjectId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<LibraryBook>()
                .HasMany(b => b.Chapters)
                .WithOne(c => c.LibraryBook)
                .HasForeignKey(c => c.LibraryBookId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Loan>()
                .HasOne(l => l.User)
                .WithMany(u => u.Loans)
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Loan>()
                .HasOne(l => l.LibraryBook)
                .WithMany(b => b.Loans)
                .HasForeignKey(l => l.LibraryBookId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LibrarySubject>().HasData(
                new LibrarySubject { Id = 1, SubjectName = "הלכה ופוסקים" },
                new LibrarySubject { Id = 2, SubjectName = "מחשבת ישראל" }
            );

            modelBuilder.Entity<LibraryBook>().HasData(
                new LibraryBook
                {
                    Id = 1,
                    Title = "קיצור שולחן ערוך ",
                    Author = "רבי שלמה גאנפריד ",
                    PageCont = 350,
                    Notes = "מהדורה מנוקדת",
                    LibrarySubjectId = 1
                },
                new LibraryBook
                {
                    Id = 2,
                    Title = "מסילת ישרים ",
                    Author = "",
                    PageCont = 200,
                    Notes = "ספר יסוד במוסר",
                    LibrarySubjectId = 2
                }
            );

            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, FirstName = "שרה", LastName = "כהן", Email = "sara@example.com" },
                new User { Id = 2, FirstName = "רחל", LastName = "לוי", Email = "rachel@example.com" }
            );

            modelBuilder.Entity<Loan>().HasData(
                new Loan
                {
                    Id = 1,
                    LoanDate = new DateTime(2026, 11, 1),
                    ReturnDate = null,
                    IsReturned = false,
                    UserId = 1,
                    LibraryBookId = 1
                }
            );

            modelBuilder.Entity<Reservation>().HasData(
                new Reservation
                {
                    Id = 1,
                    ReservationDate = new DateTime(2026, 11, 10),
                    Status = "ממתין",
                    UserId = 2,
                    LibraryBookId = 1
                }
            );
        }
    }
}