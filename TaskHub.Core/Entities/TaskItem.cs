namespace TaskHub.Core.Entities
{
    public class TaskItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }   
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
        public Enums.State State { get; set; }


        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime DeadLine { get; set; }
        public Enums.Priority Priority { get; set; } 
        public int? EstimatedMinutes { get; set; }
        public int? Importance { get; set; }
        public int? Consequences { get; set; }
        public User? User { get; set; }
    }
}
