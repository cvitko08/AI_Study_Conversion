---
trigger: model_decision
description: creating or editing a unit test for the c# files in BRS_API
---

# BRS_API Testing Rules

## Test Project

- Project name: `BRS_API.Tests`
- Run with: `dotnet test BRS_API.Tests`
- Mirrors the `BRS_API` folder structure (e.g., `Controllers/`, `Services/`)

## Libraries

| Purpose | Package |
|---|---|
| Test framework | `xUnit` |
| Mocking | `Moq` |
| EF Core mocking | `Moq.EntityFrameworkCore` |
| Assertions | xUnit built-in (`Assert`) |

## Test Structure

- One test class per class under test, named `<ClassName>Tests`
- File path mirrors the source: `Services/OrderServiceTests.cs` tests `Services/OrderService.cs`
- Use `[Fact]` for single-case tests, `[Theory]` + `[InlineData]` for parameterized tests
- Method naming: `MethodName_StateUnderTest_ExpectedBehavior`

```csharp
public class OrderServiceTests
{
    private readonly Mock<BrsIdentityDbContext> _dbMock;
    private readonly OrderService _sut;

    public OrderServiceTests()
    {
        _dbMock = new Mock<BrsIdentityDbContext>();
        _sut = new OrderService(_dbMock.Object);
    }

    [Fact]
    public async Task GetByIdAsync_ExistingId_ReturnsOrder() { }

    [Fact]
    public async Task GetByIdAsync_MissingId_ReturnsNotFoundResult() { }
}
```

## Service Tests

- Mock `BrsIdentityDbContext` using `Moq.EntityFrameworkCore`
- Use `.ReturnsDbSet(list)` to mock `DbSet<T>` properties
- Verify `Result<T>` shape: check `IsSuccess`, `Error.Type`, and value
- Do not test EF Core internals — test service behavior only

```csharp
_dbMock.Setup(db => db.Orders).ReturnsDbSet(new List<Order> { order });
var result = await _sut.GetByIdAsync(order.Id);
Assert.True(result.IsSuccess);
Assert.Equal(order.Id, result.Value.Id);
```

## Controller Tests

- Instantiate the controller directly with mocked services
- Assert HTTP status codes via the `IActionResult` returned
- Do not test routing or middleware — that belongs in integration tests

```csharp
_serviceMock.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(Result<Order>.Success(order));
var result = await _controller.GetById(1);
var ok = Assert.IsType<OkObjectResult>(result);
```

## Result Pattern

Services return `Result<T>`. Map errors to HTTP codes in tests the same way controllers do:

| `Error.Type` | Expected HTTP |
|---|---|
| `Validation` | 400 |
| `NotFound` | 404 |
| `Unauthorized` | 401 |
| `Conflict` | 409 |

## What to Test

- Happy path (valid input, expected output)
- Each `Error.Type` the service can return
- Boundary/edge cases for validation logic
- Do NOT test framework behavior (EF change tracking, ASP.NET model binding, JWT parsing)

## What Not to Do

- Do not use `new DbContext(options)` with an in-memory provider — use `Moq.EntityFrameworkCore`
- Do not write tests that depend on database state or network
- Do not assert log output or internal implementation details
- Do not skip `async`/`await` — all async methods must be awaited in tests
