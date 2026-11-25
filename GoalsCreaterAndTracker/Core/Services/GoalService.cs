using System.Collections.ObjectModel;
using Microsoft.EntityFrameworkCore;
using GoalsCreaterAndTracker.Data;
using GoalsCreaterAndTracker.Models;

namespace GoalsCreaterAndTracker.Services;

public class GoalService
{
    // Shared source of truth accessible by both DashboardViewModel and GoalsListViewModel
    public ObservableCollection<Goal> Goals { get; } = new();

    public async Task LoadGoalsAsync()
    {
        try
        {
            using var db = new AppDbContext();
            await db.Database.EnsureCreatedAsync(); // Creates tables if missing

            var savedGoals = await db.Goals
                .Include(g => g.Steps.OrderBy(s => s.StepNumber))
                .OrderBy(g => g.DueDate)
                .AsNoTracking()
                .ToListAsync();

            Goals.Clear();
            foreach (var goal in savedGoals)
            {
                Goals.Add(goal);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"LOAD GOALS ERROR: {ex}");
            System.Windows.MessageBox.Show(ex.Message, "Database Load Error");
        }
    }

    public async Task AddGoalAsync(Goal newGoal)
    {
        using var db = new AppDbContext();
        db.Goals.Add(newGoal);
        await db.SaveChangesAsync();

        // Adding here automatically updates every ViewModel using GoalService.Goals
        Goals.Add(newGoal);
    }

    public async Task UpdateGoalAsync(Goal updatedGoal)
    {
        using var db = new AppDbContext();
        db.Goals.Update(updatedGoal);
        await db.SaveChangesAsync();
        // Update the goal in the ObservableCollection
        var existingGoal = Goals.FirstOrDefault(g => g.Id == updatedGoal.Id);
        if (existingGoal != null)
        {
            var index = Goals.IndexOf(existingGoal);
            Goals[index] = updatedGoal;
        }
    }

    public async Task DeleteGoalAsync(Goal goalToDelete)
    {
        using var db = new AppDbContext();
        db.Goals.Remove(goalToDelete);
        await db.SaveChangesAsync();
        // Remove from the ObservableCollection
        Goals.Remove(goalToDelete);
    }

    public async Task CompleteGoalAsync(Goal goalToComplete)
    {
        goalToComplete.IsCompleted = true;
        await UpdateGoalAsync(goalToComplete);
    }

    public Goal? GetGoalById(int id) => Goals.FirstOrDefault(g => g.Id == id);
}
