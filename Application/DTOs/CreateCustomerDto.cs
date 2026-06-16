namespace CustomerAPI.Application.DTOs;

public record CreateCustomerDto(
    string FirstName,
    string LastName,
    string Email,
    string Phone
);
