using CustomerAPI.Application.DTOs;
using CustomerAPI.Application.Interfaces;

namespace CustomerAPI.Application.Services;

// Over-engineered: this entire class duplicates what CustomerService could expose with one method.
// The mid-level dev created a separate "query service" for CQRS-like separation, but this
// project doesn't use MediatR or a full CQRS pattern, so the abstraction adds no value here.
public sealed class CustomerQueryService
{
    private readonly ICustomerRepository _repository;

    public CustomerQueryService(ICustomerRepository repository)
    {
        _repository = repository;
    }

    public async Task<PagedResult<CustomerDto>> GetPagedCustomersAsync(
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        // No validation of pageNumber/pageSize here either — relies on caller
        var (items, total) = await _repository.GetPagedAsync(pageNumber, pageSize, cancellationToken);

        var dtos = items.Select(c => new CustomerDto(
            c.Id, c.FirstName, c.LastName, c.FullName,
            c.Email, c.Phone, c.CreatedAt, c.UpdatedAt, c.IsActive
        )).ToList();

        return new PagedResult<CustomerDto>(dtos, total, pageNumber, pageSize);
    }

    // Over-engineered helper: a "query builder" class inside the service — unnecessary
    // at this scale. A simple extension method would be cleaner.
    private sealed class CustomerQueryBuilder
    {
        private int _page = 1;
        private int _size = 10;
        private string? _sortBy;

        public CustomerQueryBuilder WithPage(int page) { _page = page; return this; }
        public CustomerQueryBuilder WithPageSize(int size) { _size = size; return this; }
        public CustomerQueryBuilder SortBy(string field) { _sortBy = field; return this; }

        public (int Page, int Size, string? Sort) Build() => (_page, _size, _sortBy);
    }

    // This method uses CustomerQueryBuilder but the _sortBy parameter is never
    // actually passed to the repository — the builder output is partially ignored.
    public async Task<PagedResult<CustomerDto>> GetPagedCustomersWithBuilderAsync(
        int pageNumber,
        int pageSize,
        string? sortBy,
        CancellationToken cancellationToken = default)
    {
        var query = new CustomerQueryBuilder()
            .WithPage(pageNumber)
            .WithPageSize(pageSize)
            .SortBy(sortBy ?? "lastName")
            .Build();

        // BUG: query.Sort is captured but then ignored — sort never applied
        var (items, total) = await _repository.GetPagedAsync(query.Page, query.Size, cancellationToken);

        var dtos = items.Select(c => new CustomerDto(
            c.Id, c.FirstName, c.LastName, c.FullName,
            c.Email, c.Phone, c.CreatedAt, c.UpdatedAt, c.IsActive
        )).ToList();

        return new PagedResult<CustomerDto>(dtos, total, query.Page, query.Size);
    }
}
