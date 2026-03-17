using FluentValidation;

namespace NoteApi.DTOs;

public class CreateNoteDto
{
    public string Title { get; set; } = null!;
    public string Content { get; set; } = null!;
}

public class CreateNoteDtoValidator : AbstractValidator<CreateNoteDto>
{
    public CreateNoteDtoValidator()
    {
        RuleFor(x => x.Title).NotNull().NotEmpty().Length(0,100);
        RuleFor(x => x.Content).NotNull().NotEmpty().Length(0,5000);
    }
}