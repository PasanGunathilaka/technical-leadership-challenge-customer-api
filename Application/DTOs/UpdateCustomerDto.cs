namespace CustomerAPI.Application.DTOs;

public record UpdateCustomerDto(
    string FirstName,
    string LastName,
    string Email,
    string Phone
);
