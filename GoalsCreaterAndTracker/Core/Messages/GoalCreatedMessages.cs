using GoalsCreaterAndTracker.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GoalsCreaterAndTracker.Core.Messages
{
    public class GoalCreatedMessages
    {
        public record GoalCreatedMessage(Goal NewGoal);
    }
}
