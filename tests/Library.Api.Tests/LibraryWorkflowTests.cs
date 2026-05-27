using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace Library.Api.Tests;

public sealed class LibraryWorkflowTests : IClassFixture<LibraryApiFactory>
{
    private readonly HttpClient _client;

    public LibraryWorkflowTests(LibraryApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task AdminCanManageBooksAndCompleteLoanWorkflow()
    {
        await LoginAsAdminAsync();

        var readerResponse = await _client.PostAsJsonAsync("/api/readers", new
        {
            name = "王小明",
            email = "reader.workflow@example.com",
            phone = "13800000001"
        });
        readerResponse.EnsureSuccessStatusCode();
        var reader = await readerResponse.Content.ReadFromJsonAsync<ReaderDto>();

        var bookResponse = await _client.PostAsJsonAsync("/api/books", new
        {
            title = "Vue 与 ASP.NET Core 实战",
            isbn = "9787111111111",
            author = "Library Team",
            categoryName = "软件工程",
            publishedYear = 2026,
            totalCopies = 2,
            coverUrl = "https://example.com/vue-dotnet.jpg",
            description = "从前端视角学习 .NET 全栈开发"
        });
        bookResponse.EnsureSuccessStatusCode();
        var book = await bookResponse.Content.ReadFromJsonAsync<BookDto>();

        Assert.NotNull(reader);
        Assert.NotNull(book);
        Assert.Equal(2, book.AvailableCopies);

        var loanResponse = await _client.PostAsJsonAsync("/api/loans", new
        {
            readerId = reader.Id,
            bookId = book.Id,
            days = 14
        });
        loanResponse.EnsureSuccessStatusCode();
        var loan = await loanResponse.Content.ReadFromJsonAsync<LoanDto>();

        Assert.NotNull(loan);
        Assert.Equal("Borrowed", loan.Status);

        var returnResponse = await _client.PostAsync($"/api/loans/{loan.Id}/return", null);
        returnResponse.EnsureSuccessStatusCode();
        var returnedLoan = await returnResponse.Content.ReadFromJsonAsync<LoanDto>();

        Assert.NotNull(returnedLoan);
        Assert.Equal("Returned", returnedLoan.Status);
        Assert.NotNull(returnedLoan.ReturnedAt);
    }

    [Fact]
    public async Task ReaderCanReserveUnavailableBookAndDashboardShowsActivity()
    {
        await LoginAsAdminAsync();

        var reader = await (await _client.PostAsJsonAsync("/api/readers", new
        {
            name = "李预约",
            email = "reservation@example.com",
            phone = "13800000002"
        })).Content.ReadFromJsonAsync<ReaderDto>();

        var book = await (await _client.PostAsJsonAsync("/api/books", new
        {
            title = "只有一本的架构书",
            isbn = "9787111222222",
            author = "Library Team",
            categoryName = "架构",
            publishedYear = 2026,
            totalCopies = 1,
            coverUrl = "",
            description = "用于验证预约流程"
        })).Content.ReadFromJsonAsync<BookDto>();

        Assert.NotNull(reader);
        Assert.NotNull(book);

        await (await _client.PostAsJsonAsync("/api/loans", new
        {
            readerId = reader.Id,
            bookId = book.Id,
            days = 7
        })).Content.ReadFromJsonAsync<LoanDto>();

        var reservationResponse = await _client.PostAsJsonAsync("/api/reservations", new
        {
            readerId = reader.Id,
            bookId = book.Id
        });
        reservationResponse.EnsureSuccessStatusCode();
        var reservation = await reservationResponse.Content.ReadFromJsonAsync<ReservationDto>();

        Assert.NotNull(reservation);
        Assert.Equal("Pending", reservation.Status);

        var dashboard = await _client.GetFromJsonAsync<DashboardDto>("/api/dashboard");

        Assert.NotNull(dashboard);
        Assert.True(dashboard.TotalBooks >= 1);
        Assert.True(dashboard.ActiveLoans >= 1);
        Assert.NotEmpty(dashboard.BorrowTrend);
    }

    [Fact]
    public async Task OverdueEndpointReturnsSeededOverdueLoan()
    {
        await LoginAsAdminAsync();

        var overdueLoans = await _client.GetFromJsonAsync<List<LoanDto>>("/api/loans/overdue");

        Assert.NotNull(overdueLoans);
        Assert.Contains(overdueLoans, loan => loan.Status == "Overdue");
    }

    [Fact]
    public async Task ProtectedEndpointsRequireAuthentication()
    {
        var response = await _client.GetAsync("/api/books");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private async Task LoginAsAdminAsync()
    {
        var response = await _client.PostAsJsonAsync("/api/auth/login", new
        {
            userName = "admin",
            password = "admin123"
        });
        response.EnsureSuccessStatusCode();
        var login = await response.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.NotNull(login);
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login.Token);
    }

    private sealed record LoginResponse(string Token, string UserName, string Role, string DisplayName);
    private sealed record BookDto(int Id, string Title, string Isbn, string Author, string CategoryName, int TotalCopies, int AvailableCopies, string Status);
    private sealed record ReaderDto(int Id, string Name, string Email, string Phone, string Status);
    private sealed record LoanDto(int Id, int ReaderId, int BookId, string BookTitle, string ReaderName, DateTime BorrowedAt, DateTime DueAt, DateTime? ReturnedAt, string Status);
    private sealed record ReservationDto(int Id, int ReaderId, int BookId, string BookTitle, string ReaderName, string Status, DateTime CreatedAt);
    private sealed record DashboardDto(int TotalBooks, int TotalCopies, int AvailableCopies, int ActiveReaders, int ActiveLoans, int OverdueLoans, IReadOnlyList<TrendPoint> BorrowTrend);
    private sealed record TrendPoint(string Date, int Count);
}
