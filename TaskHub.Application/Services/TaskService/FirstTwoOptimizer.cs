using TaskHub.Application.DTO.TaskItem;

namespace TaskHub.Application.Services.TaskService;

public sealed class FirstTwoOptimizer
{
    public bool Optimize(IList<TaskItemDTO> ordered)
    {
        if (ordered.Count < 2) return false;
        var a = ordered[0];
        var b = ordered[1];
        if (a.Calculation?.Score is null || b.Calculation?.Score is null ||
            a.Calculation.MinutesUntilDeadline is not double dA ||
            b.Calculation.MinutesUntilDeadline is not double dB ||
            a.EstimatedMinutes is not int eA || b.EstimatedMinutes is not int eB ||
            eA <= 0 || eB <= 0)
            return false;

        double total = (double)eA + eB;
        bool currentFits = eA <= dA && total <= dB;
        bool swappedFits = eB <= dB && total <= dA;
        if (currentFits || !swappedFits) return false;

        ordered[0] = b;
        ordered[1] = a;
        b.QueueExplanation = "Піднято на перше місце: якщо виконати це завдання перед другим, обидва можна завершити вчасно. Бали не змінено.";
        a.QueueExplanation = "Перенесено на друге місце, щоб обидва перші завдання встигли до дедлайнів. Бали не змінено.";
        return true;
    }
}
