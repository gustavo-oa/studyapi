namespace StudyApi.Application.Users.Models
{
    public record LoginResponseDto(
        Guid UserId,
        string Nome,
        string Email,
        string Token
    );
}
