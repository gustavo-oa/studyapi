namespace StudyApi.Application.Users.Models;

public record UserDto(
    Guid Id,
    string Nome,
    string Email,
    bool IsActive,
    DateTime CreateDate,
    DateTime UpdateDate
);
