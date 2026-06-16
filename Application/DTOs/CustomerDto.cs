namespace CustomerAPI.Application.DTOs;

public record CustomerDto(
    Guid Id,
    string FirstName,
    string LastName,
    string FullName,
    string Email,
    string Phone,
    DateTime CreatedAt,
    DateTime? UpdatedAt,
    bool IsActive
);
