using System;
using System.Collections.Generic;
using System.Text;

namespace GoalsCreaterAndTracker.Models
{
    public class Step
    {
        public int Id { get; set; }
        public int StepNumber { get; set; }
        public string Description { get; set; }
        public bool IsCompleted { get; set; }
        public int GoalId { get; internal set; }
    }
}
