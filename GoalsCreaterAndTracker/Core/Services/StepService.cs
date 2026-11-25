using GoalsCreaterAndTracker.Data;
using GoalsCreaterAndTracker.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GoalsCreaterAndTracker.Core.Services
{
    public class StepService
    {
        public async Task UpdateStepCompletion(Step step)
        {
            using var db = new AppDbContext();
            db.Steps.Update(step);
            await db.SaveChangesAsync();
        }

        public async Task ToggleStepCompletion(Step step)
        {
            using var db = new AppDbContext();
            db.Attach(step);
            db.Entry(step).Property(s => s.IsCompleted).IsModified = true;
            await db.SaveChangesAsync();
        }
    }
}
