namespace Library.Api.Domain;

public sealed class User
{
    public int Id { get; set; }
    public string UserName { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public string Role { get; set; } = "Reader";
    public string PasswordHash { get; set; } = "";
}

public sealed class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<Book> Books { get; set; } = [];
}

public sealed class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Isbn { get; set; } = "";
    public string Author { get; set; } = "";
    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;
    public int? PublishedYear { get; set; }
    public string CoverUrl { get; set; } = "";
    public string Description { get; set; } = "";
    public string Status { get; set; } = "Active";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<BookCopy> Copies { get; set; } = [];
    public List<Loan> Loans { get; set; } = [];
    public List<Reservation> Reservations { get; set; } = [];
}

public sealed class BookCopy
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;
    public string InventoryCode { get; set; } = "";
    public string Status { get; set; } = "Available";
    public List<Loan> Loans { get; set; } = [];
}

public sealed class ReaderProfile
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Phone { get; set; } = "";
    public string Status { get; set; } = "Active";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<Loan> Loans { get; set; } = [];
    public List<Reservation> Reservations { get; set; } = [];
}

public sealed class Loan
{
    public int Id { get; set; }
    public int ReaderId { get; set; }
    public ReaderProfile Reader { get; set; } = null!;
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;
    public int BookCopyId { get; set; }
    public BookCopy BookCopy { get; set; } = null!;
    public DateTime BorrowedAt { get; set; } = DateTime.UtcNow;
    public DateTime DueAt { get; set; }
    public DateTime? ReturnedAt { get; set; }
    public string Status { get; set; } = "Borrowed";
}

public sealed class Reservation
{
    public int Id { get; set; }
    public int ReaderId { get; set; }
    public ReaderProfile Reader { get; set; } = null!;
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Pending";
}
