namespace GoalsCreaterAndTracker.Models
{
    public class Step
    {
        public int Id { get; set; }
        public int StepNumber { get; set; }
        public string Description { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
        public int GoalId { get; set; }
    }
}
