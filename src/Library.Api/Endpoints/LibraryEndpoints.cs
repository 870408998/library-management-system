using System.Security.Claims;
using Library.Api.Contracts;
using Library.Api.Data;
using Library.Api.Domain;
using Library.Api.Security;
using Microsoft.EntityFrameworkCore;

namespace Library.Api.Endpoints;

public static class LibraryEndpoints
{
    public static RouteGroupBuilder MapLibraryEndpoints(this RouteGroupBuilder api)
    {
        api.MapPost("/auth/login", LoginAsync);
        api.MapGet("/auth/me", GetCurrentUser).RequireAuthorization();
        api.MapPost("/auth/logout", () => Results.NoContent()).RequireAuthorization();

        api.MapGet("/books", ListBooksAsync).RequireAuthorization();
        api.MapGet("/books/{id:int}", GetBookAsync).RequireAuthorization();
        api.MapPost("/books", CreateBookAsync).RequireAuthorization();
        api.MapPut("/books/{id:int}", UpdateBookAsync).RequireAuthorization();
        api.MapDelete("/books/{id:int}", ArchiveBookAsync).RequireAuthorization();

        api.MapGet("/readers", ListReadersAsync).RequireAuthorization();
        api.MapPost("/readers", CreateReaderAsync).RequireAuthorization();
        api.MapGet("/readers/{id:int}/loans", GetReaderLoansAsync).RequireAuthorization();

        api.MapGet("/loans", ListLoansAsync).RequireAuthorization();
        api.MapPost("/loans", CreateLoanAsync).RequireAuthorization();
        api.MapPost("/loans/{id:int}/return", ReturnLoanAsync).RequireAuthorization();
        api.MapPost("/loans/{id:int}/renew", RenewLoanAsync).RequireAuthorization();
        api.MapGet("/loans/overdue", ListOverdueLoansAsync).RequireAuthorization();

        api.MapGet("/reservations", ListReservationsAsync).RequireAuthorization();
        api.MapPost("/reservations", CreateReservationAsync).RequireAuthorization();
        api.MapPost("/reservations/{id:int}/cancel", CancelReservationAsync).RequireAuthorization();
        api.MapPost("/reservations/{id:int}/complete", CompleteReservationAsync).RequireAuthorization();

        api.MapGet("/dashboard", GetDashboardAsync).RequireAuthorization();

        return api;
    }

    private static async Task<IResult> LoginAsync(LoginRequest request, LibraryDbContext db, PasswordService passwords, JwtTokenService jwt)
    {
        var user = await db.Users.SingleOrDefaultAsync(x => x.UserName == request.UserName);
        if (user is null || !passwords.Verify(request.Password, user.PasswordHash))
        {
            return Results.Unauthorized();
        }

        return Results.Ok(new LoginResponse(jwt.CreateToken(user), user.UserName, user.Role, user.DisplayName));
    }

    private static IResult GetCurrentUser(ClaimsPrincipal user)
    {
        return Results.Ok(new CurrentUserDto(
            user.Identity?.Name ?? "",
            user.FindFirstValue(ClaimTypes.Role) ?? "",
            user.FindFirstValue("displayName") ?? ""));
    }

    private static async Task<IResult> ListBooksAsync(string? keyword, LibraryDbContext db)
    {
        var query = db.Books.Include(x => x.Category).Include(x => x.Copies).AsNoTracking();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            query = query.Where(x => x.Title.Contains(keyword) || x.Author.Contains(keyword) || x.Isbn.Contains(keyword));
        }

        var books = await query.OrderByDescending(x => x.Id).Select(x => ToBookDto(x)).ToListAsync();
        return Results.Ok(books);
    }

    private static async Task<IResult> GetBookAsync(int id, LibraryDbContext db)
    {
        var book = await db.Books.Include(x => x.Category).Include(x => x.Copies).AsNoTracking().SingleOrDefaultAsync(x => x.Id == id);
        return book is null ? Results.NotFound() : Results.Ok(ToBookDto(book));
    }

    private static async Task<IResult> CreateBookAsync(CreateBookRequest request, LibraryDbContext db)
    {
        if (request.TotalCopies < 1 || string.IsNullOrWhiteSpace(request.Title) || string.IsNullOrWhiteSpace(request.Isbn))
        {
            return Results.BadRequest(new { message = "书名、ISBN 和库存数量必填" });
        }

        var category = await FindOrCreateCategoryAsync(request.CategoryName, db);
        var book = new Book
        {
            Title = request.Title.Trim(),
            Isbn = request.Isbn.Trim(),
            Author = request.Author.Trim(),
            Category = category,
            PublishedYear = request.PublishedYear,
            CoverUrl = request.CoverUrl,
            Description = request.Description,
            Status = "Active"
        };
        db.Books.Add(book);
        await db.SaveChangesAsync();

        for (var index = 1; index <= request.TotalCopies; index++)
        {
            db.BookCopies.Add(new BookCopy
            {
                BookId = book.Id,
                InventoryCode = $"BK-{book.Id:0000}-{index:000}",
                Status = "Available"
            });
        }
        await db.SaveChangesAsync();

        await db.Entry(book).Reference(x => x.Category).LoadAsync();
        await db.Entry(book).Collection(x => x.Copies).LoadAsync();
        return Results.Created($"/api/books/{book.Id}", ToBookDto(book));
    }

    private static async Task<IResult> UpdateBookAsync(int id, CreateBookRequest request, LibraryDbContext db)
    {
        var book = await db.Books.Include(x => x.Category).Include(x => x.Copies).SingleOrDefaultAsync(x => x.Id == id);
        if (book is null)
        {
            return Results.NotFound();
        }

        book.Title = request.Title.Trim();
        book.Isbn = request.Isbn.Trim();
        book.Author = request.Author.Trim();
        book.Category = await FindOrCreateCategoryAsync(request.CategoryName, db);
        book.PublishedYear = request.PublishedYear;
        book.CoverUrl = request.CoverUrl;
        book.Description = request.Description;
        await db.SaveChangesAsync();

        return Results.Ok(ToBookDto(book));
    }

    private static async Task<IResult> ArchiveBookAsync(int id, LibraryDbContext db)
    {
        var book = await db.Books.SingleOrDefaultAsync(x => x.Id == id);
        if (book is null)
        {
            return Results.NotFound();
        }

        book.Status = "Archived";
        await db.SaveChangesAsync();
        return Results.NoContent();
    }

    private static async Task<IResult> ListReadersAsync(LibraryDbContext db)
    {
        var readers = await db.ReaderProfiles
            .OrderByDescending(x => x.Id)
            .Select(x => new ReaderDto(x.Id, x.Name, x.Email, x.Phone, x.Status))
            .ToListAsync();
        return Results.Ok(readers);
    }

    private static async Task<IResult> CreateReaderAsync(CreateReaderRequest request, LibraryDbContext db)
    {
        if (string.IsNullOrWhiteSpace(request.Name) || string.IsNullOrWhiteSpace(request.Email))
        {
            return Results.BadRequest(new { message = "读者姓名和邮箱必填" });
        }

        var reader = new ReaderProfile
        {
            Name = request.Name.Trim(),
            Email = request.Email.Trim(),
            Phone = request.Phone.Trim(),
            Status = "Active"
        };
        db.ReaderProfiles.Add(reader);
        await db.SaveChangesAsync();

        return Results.Created($"/api/readers/{reader.Id}", new ReaderDto(reader.Id, reader.Name, reader.Email, reader.Phone, reader.Status));
    }

    private static async Task<IResult> GetReaderLoansAsync(int id, LibraryDbContext db)
    {
        var loans = await IncludeLoanDetails(db.Loans)
            .Where(x => x.ReaderId == id)
            .OrderByDescending(x => x.BorrowedAt)
            .Select(x => ToLoanDto(x))
            .ToListAsync();
        return Results.Ok(loans);
    }

    private static async Task<IResult> CreateLoanAsync(CreateLoanRequest request, LibraryDbContext db)
    {
        var reader = await db.ReaderProfiles.SingleOrDefaultAsync(x => x.Id == request.ReaderId && x.Status == "Active");
        var book = await db.Books.Include(x => x.Copies).SingleOrDefaultAsync(x => x.Id == request.BookId && x.Status == "Active");
        if (reader is null || book is null)
        {
            return Results.NotFound();
        }

        var copy = book.Copies.FirstOrDefault(x => x.Status == "Available");
        if (copy is null)
        {
            return Results.Conflict(new { message = "当前图书无可借副本" });
        }

        copy.Status = "Loaned";
        var loan = new Loan
        {
            ReaderId = reader.Id,
            BookId = book.Id,
            BookCopyId = copy.Id,
            BorrowedAt = DateTime.UtcNow,
            DueAt = DateTime.UtcNow.AddDays(Math.Clamp(request.Days, 1, 60)),
            Status = "Borrowed"
        };
        db.Loans.Add(loan);
        await db.SaveChangesAsync();

        loan.Reader = reader;
        loan.Book = book;
        return Results.Created($"/api/loans/{loan.Id}", ToLoanDto(loan));
    }

    private static async Task<IResult> ListLoansAsync(LibraryDbContext db)
    {
        var loans = await IncludeLoanDetails(db.Loans)
            .OrderByDescending(x => x.BorrowedAt)
            .Select(x => ToLoanDto(x))
            .ToListAsync();
        return Results.Ok(loans);
    }

    private static async Task<IResult> ReturnLoanAsync(int id, LibraryDbContext db)
    {
        var loan = await IncludeLoanDetails(db.Loans).SingleOrDefaultAsync(x => x.Id == id);
        if (loan is null)
        {
            return Results.NotFound();
        }

        loan.ReturnedAt = DateTime.UtcNow;
        loan.Status = "Returned";
        loan.BookCopy.Status = "Available";
        await db.SaveChangesAsync();
        return Results.Ok(ToLoanDto(loan));
    }

    private static async Task<IResult> RenewLoanAsync(int id, LibraryDbContext db)
    {
        var loan = await IncludeLoanDetails(db.Loans).SingleOrDefaultAsync(x => x.Id == id);
        if (loan is null || loan.ReturnedAt is not null)
        {
            return Results.NotFound();
        }

        loan.DueAt = loan.DueAt.AddDays(14);
        loan.Status = "Borrowed";
        await db.SaveChangesAsync();
        return Results.Ok(ToLoanDto(loan));
    }

    private static async Task<IResult> ListOverdueLoansAsync(LibraryDbContext db)
    {
        var now = DateTime.UtcNow;
        var loans = await IncludeLoanDetails(db.Loans)
            .Where(x => x.ReturnedAt == null && x.DueAt < now)
            .OrderBy(x => x.DueAt)
            .ToListAsync();

        foreach (var loan in loans)
        {
            loan.Status = "Overdue";
        }
        await db.SaveChangesAsync();

        return Results.Ok(loans.Select(ToLoanDto).ToList());
    }

    private static async Task<IResult> CreateReservationAsync(CreateReservationRequest request, LibraryDbContext db)
    {
        var reader = await db.ReaderProfiles.SingleOrDefaultAsync(x => x.Id == request.ReaderId && x.Status == "Active");
        var book = await db.Books.SingleOrDefaultAsync(x => x.Id == request.BookId && x.Status == "Active");
        if (reader is null || book is null)
        {
            return Results.NotFound();
        }

        var reservation = new Reservation
        {
            ReaderId = reader.Id,
            BookId = book.Id,
            Status = "Pending",
            CreatedAt = DateTime.UtcNow
        };
        db.Reservations.Add(reservation);
        await db.SaveChangesAsync();

        reservation.Reader = reader;
        reservation.Book = book;
        return Results.Created($"/api/reservations/{reservation.Id}", ToReservationDto(reservation));
    }

    private static async Task<IResult> ListReservationsAsync(LibraryDbContext db)
    {
        var reservations = await IncludeReservationDetails(db.Reservations)
            .OrderByDescending(x => x.CreatedAt)
            .Select(x => ToReservationDto(x))
            .ToListAsync();
        return Results.Ok(reservations);
    }

    private static async Task<IResult> CancelReservationAsync(int id, LibraryDbContext db)
    {
        var reservation = await IncludeReservationDetails(db.Reservations).SingleOrDefaultAsync(x => x.Id == id);
        if (reservation is null)
        {
            return Results.NotFound();
        }

        reservation.Status = "Cancelled";
        await db.SaveChangesAsync();
        return Results.Ok(ToReservationDto(reservation));
    }

    private static async Task<IResult> CompleteReservationAsync(int id, LibraryDbContext db)
    {
        var reservation = await IncludeReservationDetails(db.Reservations).SingleOrDefaultAsync(x => x.Id == id);
        if (reservation is null)
        {
            return Results.NotFound();
        }

        reservation.Status = "Completed";
        await db.SaveChangesAsync();
        return Results.Ok(ToReservationDto(reservation));
    }

    private static async Task<IResult> GetDashboardAsync(LibraryDbContext db)
    {
        var now = DateTime.UtcNow;
        var books = await db.Books.Include(x => x.Copies).AsNoTracking().ToListAsync();
        var loans = await db.Loans.Include(x => x.Book).AsNoTracking().ToListAsync();
        var trendStart = now.Date.AddDays(-29);

        var trend = loans
            .Where(x => x.BorrowedAt.Date >= trendStart)
            .GroupBy(x => x.BorrowedAt.Date)
            .ToDictionary(x => x.Key, x => x.Count());

        var trendPoints = Enumerable.Range(0, 30)
            .Select(offset => trendStart.AddDays(offset))
            .Select(day => new TrendPointDto(day.ToString("MM-dd"), trend.GetValueOrDefault(day, 0)))
            .ToList();

        var popular = loans
            .GroupBy(x => x.Book.Title)
            .OrderByDescending(x => x.Count())
            .Take(5)
            .Select(x => new BookRankDto(x.Key, x.Count()))
            .ToList();

        return Results.Ok(new DashboardDto(
            books.Count,
            books.Sum(x => x.Copies.Count),
            books.Sum(x => x.Copies.Count(copy => copy.Status == "Available")),
            await db.ReaderProfiles.CountAsync(x => x.Status == "Active"),
            loans.Count(x => x.ReturnedAt == null),
            loans.Count(x => x.ReturnedAt == null && x.DueAt < now),
            popular,
            trendPoints));
    }

    private static async Task<Category> FindOrCreateCategoryAsync(string name, LibraryDbContext db)
    {
        var categoryName = string.IsNullOrWhiteSpace(name) ? "未分类" : name.Trim();
        var category = await db.Categories.SingleOrDefaultAsync(x => x.Name == categoryName);
        if (category is not null)
        {
            return category;
        }

        category = new Category { Name = categoryName };
        db.Categories.Add(category);
        return category;
    }

    private static IQueryable<Loan> IncludeLoanDetails(IQueryable<Loan> query)
    {
        return query.Include(x => x.Reader).Include(x => x.Book).Include(x => x.BookCopy);
    }

    private static IQueryable<Reservation> IncludeReservationDetails(IQueryable<Reservation> query)
    {
        return query.Include(x => x.Reader).Include(x => x.Book);
    }

    private static BookDto ToBookDto(Book book)
    {
        return new BookDto(
            book.Id,
            book.Title,
            book.Isbn,
            book.Author,
            book.Category.Name,
            book.Copies.Count,
            book.Copies.Count(x => x.Status == "Available"),
            book.Status,
            book.PublishedYear,
            book.CoverUrl,
            book.Description);
    }

    private static LoanDto ToLoanDto(Loan loan)
    {
        var status = loan.ReturnedAt is not null ? "Returned" : loan.DueAt < DateTime.UtcNow ? "Overdue" : loan.Status;
        return new LoanDto(
            loan.Id,
            loan.ReaderId,
            loan.BookId,
            loan.Book.Title,
            loan.Reader.Name,
            loan.BorrowedAt,
            loan.DueAt,
            loan.ReturnedAt,
            status);
    }

    private static ReservationDto ToReservationDto(Reservation reservation)
    {
        return new ReservationDto(
            reservation.Id,
            reservation.ReaderId,
            reservation.BookId,
            reservation.Book.Title,
            reservation.Reader.Name,
            reservation.Status,
            reservation.CreatedAt);
    }
}
