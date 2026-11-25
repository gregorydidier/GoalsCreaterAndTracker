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
                .Include(g => g.Steps)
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

    public Goal? GetGoalById(int id) => Goals.FirstOrDefault(g => g.Id == id);
}
