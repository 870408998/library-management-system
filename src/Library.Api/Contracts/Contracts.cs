namespace Library.Api.Contracts;

public sealed record LoginRequest(string UserName, string Password);
public sealed record LoginResponse(string Token, string UserName, string Role, string DisplayName);
public sealed record CurrentUserDto(string UserName, string Role, string DisplayName);

public sealed record CreateBookRequest(
    string Title,
    string Isbn,
    string Author,
    string CategoryName,
    int? PublishedYear,
    int TotalCopies,
    string CoverUrl,
    string Description);

public sealed record BookDto(
    int Id,
    string Title,
    string Isbn,
    string Author,
    string CategoryName,
    int TotalCopies,
    int AvailableCopies,
    string Status,
    int? PublishedYear,
    string CoverUrl,
    string Description);

public sealed record CreateReaderRequest(string Name, string Email, string Phone);
public sealed record ReaderDto(int Id, string Name, string Email, string Phone, string Status);

public sealed record CreateLoanRequest(int ReaderId, int BookId, int Days);
public sealed record LoanDto(
    int Id,
    int ReaderId,
    int BookId,
    string BookTitle,
    string ReaderName,
    DateTime BorrowedAt,
    DateTime DueAt,
    DateTime? ReturnedAt,
    string Status);

public sealed record CreateReservationRequest(int ReaderId, int BookId);
public sealed record ReservationDto(int Id, int ReaderId, int BookId, string BookTitle, string ReaderName, string Status, DateTime CreatedAt);

public sealed record DashboardDto(
    int TotalBooks,
    int TotalCopies,
    int AvailableCopies,
    int ActiveReaders,
    int ActiveLoans,
    int OverdueLoans,
    IReadOnlyList<BookRankDto> PopularBooks,
    IReadOnlyList<TrendPointDto> BorrowTrend);

public sealed record BookRankDto(string Title, int Count);
public sealed record TrendPointDto(string Date, int Count);
