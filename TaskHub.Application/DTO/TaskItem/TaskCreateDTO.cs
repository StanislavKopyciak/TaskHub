using System.ComponentModel.DataAnnotations;

namespace TaskHub.Application.DTO.TaskItem;

public class TaskCreateDTO
{
    public Guid Id { get; set; }
    [Required(ErrorMessage = "Введіть назву.")]
    [StringLength(100, ErrorMessage = "Назва — до 100 символів.")]
    public string Title { get; set; } = string.Empty;
    [StringLength(1000, ErrorMessage = "Опис — до 1000 символів.")]
    public string? Description { get; set; }
    [Required(ErrorMessage = "Вкажіть дату та час дедлайну.")]
    public DateTime? DeadLine { get; set; }
    [Required(ErrorMessage = "Вкажіть години (можна 0).")]
    [Range(0, 35791393, ErrorMessage = "Некоректна кількість годин.")]
    public int? Hours { get; set; }
    [Required(ErrorMessage = "Вкажіть хвилини (можна 0).")]
    [Range(0, 59, ErrorMessage = "Хвилини — від 0 до 59.")]
    public int? Minutes { get; set; }
    [Required(ErrorMessage = "Оберіть важливість.")]
    [Range(1, 5, ErrorMessage = "Оцінка — від 1 до 5.")]
    public int? Importance { get; set; }
    [Required(ErrorMessage = "Оберіть наслідки запізнення.")]
    [Range(1, 5, ErrorMessage = "Оцінка — від 1 до 5.")]
    public int? Consequences { get; set; }

    public int? EstimatedMinutes =>
        Hours is >= 0 and <= 35791393 && Minutes is >= 0 and <= 59
            ? Hours.Value * 60 + Minutes.Value : null;
}
