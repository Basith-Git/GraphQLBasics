using FluentValidation;
using GraphQL.Api.GraphQL.Mutations;

namespace GraphQL.Api.GraphQL.Validators;

public class CreatePostInputValidator : AbstractValidator<CreatePostInput>
{
    public CreatePostInputValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters");

        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("Content is required")
            .MinimumLength(10).WithMessage("Content must be at least 10 characters");

        RuleFor(x => x.AuthorId)
            .GreaterThan(0).WithMessage("Author ID must be greater than 0");
    }
}

