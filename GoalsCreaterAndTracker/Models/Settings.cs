using System;
using System.Collections.Generic;
using System.Text;

namespace GoalsCreaterAndTracker.Models
{
    public class Settings
    {
        public int Id { get; set; }
        public string OpenAIKey { get; set; } = string.Empty;
        public string OpenAIModel { get; set; } = "gpt-4o-mini";
        public int DefaultGoalDuration { get; set; } = 30;
        public bool EnableNotifications { get; set; } = true;
    }
}
