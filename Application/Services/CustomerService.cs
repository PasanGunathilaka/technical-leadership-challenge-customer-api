using CustomerAPI.Application.DTOs;
using CustomerAPI.Application.Interfaces;
using CustomerAPI.Domain.Entities;
using CustomerAPI.Domain.Exceptions;

namespace CustomerAPI.Application.Services;

public sealed class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _repository;

    public CustomerService(ICustomerRepository repository)
    {
        _repository = repository;
    }

    public async Task<CustomerDto> CreateAsync(CreateCustomerDto dto, CancellationToken cancellationToken = default)
    {
        var existing = await _repository.GetByEmailAsync(dto.Email, cancellationToken);
        if (existing is not null)
            throw new CustomerEmailAlreadyExistsException(dto.Email);

        var customer = Customer.Create(dto.FirstName, dto.LastName, dto.Email, dto.Phone);
        await _repository.AddAsync(customer, cancellationToken);
        return ToDto(customer);
    }

    public async Task<CustomerDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var customer = await _repository.GetByIdAsync(id, cancellationToken)
            ?? throw new CustomerNotFoundException(id);

        return ToDto(customer);
    }

    public async Task<IReadOnlyList<CustomerDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var customers = await _repository.GetAllAsync(cancellationToken);
        return customers.Select(ToDto).ToList();
    }

    public async Task<CustomerDto> UpdateAsync(Guid id, UpdateCustomerDto dto, CancellationToken cancellationToken = default)
    {
        var customer = await _repository.GetByIdAsync(id, cancellationToken)
            ?? throw new CustomerNotFoundException(id);

        var emailOwner = await _repository.GetByEmailAsync(dto.Email, cancellationToken);
        if (emailOwner is not null && emailOwner.Id != id)
            throw new CustomerEmailAlreadyExistsException(dto.Email);

        customer.Update(dto.FirstName, dto.LastName, dto.Email, dto.Phone);
        await _repository.UpdateAsync(customer, cancellationToken);
        return ToDto(customer);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var customer = await _repository.GetByIdAsync(id, cancellationToken)
            ?? throw new CustomerNotFoundException(id);

        await _repository.DeleteAsync(customer, cancellationToken);
    }

    private static CustomerDto ToDto(Customer c) => new(
        c.Id,
        c.FirstName,
        c.LastName,
        c.FullName,
        c.Email,
        c.Phone,
        c.CreatedAt,
        c.UpdatedAt,
        c.IsActive
    );
}
