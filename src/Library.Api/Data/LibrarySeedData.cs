using Library.Api.Domain;
using Library.Api.Security;

namespace Library.Api.Data;

public static class LibrarySeedData
{
    public static void Seed(LibraryDbContext db)
    {
        if (db.Users.Any())
        {
            return;
        }

        var passwordService = new PasswordService();
        db.Users.AddRange(
            new User
            {
                UserName = "admin",
                DisplayName = "系统管理员",
                Role = "Admin",
                PasswordHash = passwordService.Hash("admin123")
            },
            new User
            {
                UserName = "librarian",
                DisplayName = "图书管理员",
                Role = "Librarian",
                PasswordHash = passwordService.Hash("lib123456")
            },
            new User
            {
                UserName = "reader",
                DisplayName = "示例读者",
                Role = "Reader",
                PasswordHash = passwordService.Hash("reader123")
            });

        var tech = new Category { Name = "技术" };
        var design = new Category { Name = "设计" };
        db.Categories.AddRange(tech, design);

        var reader = new ReaderProfile
        {
            Name = "示例读者",
            Email = "reader@example.com",
            Phone = "13800000000",
            Status = "Active"
        };
        db.ReaderProfiles.Add(reader);

        var book = new Book
        {
            Title = "ASP.NET Core 全栈实战",
            Isbn = "9787111000001",
            Author = "Library Team",
            Category = tech,
            PublishedYear = 2026,
            CoverUrl = "",
            Description = "用于演示借阅、逾期和统计的种子图书",
            Status = "Active"
        };
        db.Books.Add(book);
        db.SaveChanges();

        var copy = new BookCopy
        {
            BookId = book.Id,
            InventoryCode = $"BK-{book.Id:0000}-001",
            Status = "Loaned"
        };
        db.BookCopies.Add(copy);
        db.SaveChanges();

        db.Loans.Add(new Loan
        {
            ReaderId = reader.Id,
            BookId = book.Id,
            BookCopyId = copy.Id,
            BorrowedAt = DateTime.UtcNow.AddDays(-20),
            DueAt = DateTime.UtcNow.AddDays(-5),
            Status = "Borrowed"
        });
        db.SaveChanges();
    }
}
