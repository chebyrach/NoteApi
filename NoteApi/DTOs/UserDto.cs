using FluentValidation;

namespace NoteApi.DTOs;

public class UserDto
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
}

public class UserDtoValidator : AbstractValidator<UserDto>
{
    public UserDtoValidator()
    {
        RuleFor(x => x.Email).NotNull().NotEmpty().Length(0,30).EmailAddress();
        RuleFor(x => x.Password).NotNull().NotEmpty().Length(6,20);
    }
}