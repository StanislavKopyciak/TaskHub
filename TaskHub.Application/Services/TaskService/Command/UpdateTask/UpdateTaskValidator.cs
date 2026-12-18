using FluentValidation;
using TaskHub.Application.Services.TaskService.Command.UpdateTask;

public class UpdateTaskValidator : AbstractValidator<UpdateTaskCommand>
{
    public UpdateTaskValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().WithMessage("Введіть назву.")
            .MaximumLength(100).WithMessage("Назва — до 100 символів.");
        RuleFor(x => x.Description).MaximumLength(1000).WithMessage("Опис — до 1000 символів.");
        RuleFor(x => x.DeadLine).Must(x => x.HasValue && x.Value != default && x.Value.Kind == DateTimeKind.Utc)
            .WithMessage("Вкажіть коректну дату і час дедлайну.");
        RuleFor(x => x.EstimatedMinutes).Must(x => x.HasValue && x.Value > 0)
            .WithMessage("Тривалість має бути більшою за 0 хвилин.");
        RuleFor(x => x.Importance).Must(x => x is >= 1 and <= 5).WithMessage("Важливість — від 1 до 5.");
        RuleFor(x => x.Consequences).Must(x => x is >= 1 and <= 5).WithMessage("Наслідки — від 1 до 5.");
    }
}
