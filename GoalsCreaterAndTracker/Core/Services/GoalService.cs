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

    public async Task<ObservableCollection<Goal>> LoadCompletedGoalsAsync()
    {
        try
        {
            using var db = new AppDbContext();
            await db.Database.EnsureCreatedAsync();

            var savedGoals = await db.Goals
                .Include(g => g.Steps.OrderBy(s => s.StepNumber))
                .Where(g => g.IsCompleted)
                .OrderByDescending(g => g.DueDate)
                .AsNoTracking()
                .ToListAsync();

            return new ObservableCollection<Goal>(savedGoals);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"LOAD COMPLETED GOALS ERROR: {ex}");
            System.Windows.MessageBox.Show(ex.Message, "Database Load Error");
            return new ObservableCollection<Goal>();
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

    public async Task<List<int>> GetWeeklyCompletedGoalNumbers()
    {
        using var db = new AppDbContext();

        var startDate = DateTime.Today.AddDays(-56);

        // Retrieve completed goal dates
        var completedGoals = await db.Goals
            .Where(g => g.IsCompleted && g.DueDate >= startDate)
            .Select(g => g.DueDate)
            .ToListAsync();

        // Group by week (Monday - Sunday)
        var weeklyData = completedGoals
            .GroupBy(date =>
            {
                int difference =
                    (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;

                return date.Date.AddDays(-difference);
            })
            .ToDictionary(g => g.Key, g => g.Count());

        // Generate the past 9 weeks, including empty weeks
        var today = DateTime.Today;
        int daysSinceMonday =
            (7 + (today.DayOfWeek - DayOfWeek.Monday)) % 7;

        var currentWeek = today.AddDays(-daysSinceMonday);

        return Enumerable.Range(0, 9)
            .Reverse()
            .Select(i => currentWeek.AddDays(-7 * i))
            .Select(week => weeklyData.GetValueOrDefault(week, 0))
            .ToList();
    }

    public async Task<List<int>> GetMonthlyCompletedGoalNumbers()
    {
        using var db = new AppDbContext();

        var startDate = new DateTime(
            DateTime.Today.Year,
            DateTime.Today.Month, 1).AddMonths(-11);

        // Retrieve completed goal dates
        var completedGoals = await db.Goals
            .Where(g => g.IsCompleted && g.DueDate >= startDate)
            .Select(g => g.DueDate)
            .ToListAsync();

        // Group by month
        var monthlyData = completedGoals
            .GroupBy(date => new DateTime(date.Year, date.Month, 1))
            .ToDictionary(g => g.Key, g => g.Count());

        // Generate the past 12 months, including empty months
        var currentMonth = new DateTime(
            DateTime.Today.Year, DateTime.Today.Month, 1);

        return Enumerable.Range(0, 12)
            .Reverse()
            .Select(i => currentMonth.AddMonths(-i))
            .Select(month => monthlyData.GetValueOrDefault(month, 0))
            .ToList();
    }

    public async Task<List<(DateTime Date, int TotalSteps, int RemainingSteps)>>
    GetGoalsAndRemainingStepsForBurnDownChart()
    {
        // Retrieve active goals and their steps
        using var db = new AppDbContext();

        var rawData = await db.Goals
            .Where(g => !g.IsCompleted)
            .OrderBy(g => g.DueDate)
            .Select(g => new
            {
                g.DueDate,
                TotalSteps = g.Steps.Count(),
                RemainingSteps = g.Steps.Count(s => !s.IsCompleted)
            })
            .ToListAsync();

        var burnDownData = rawData
            .Select(g => (g.DueDate, g.TotalSteps, g.RemainingSteps))
            .ToList();

        return burnDownData;
    }

    public async Task<ObservableCollection<Goal>> SearchGoals(string searchText)
    {
        using var db = new AppDbContext();

            var searchResults = await db.Goals
                .Where(g => g.Title.Contains(searchText) || g.Description.Contains(searchText))
                .ToListAsync();

            return new ObservableCollection<Goal>(searchResults);
    }

    public async Task<ObservableCollection<Goal>> SearchCompletedGoals(string searchText, string orderBy)
    {
        using var db = new AppDbContext();

        var query = db.Goals
            .Where(g => g.IsCompleted)
            .Where(g => g.Title.Contains(searchText) || g.Description.Contains(searchText));

        // Apply sorting dynamically while keeping strong types for SQL translation
        query = orderBy switch
        {
            "Title" => query.OrderBy(g => g.Title),
            "Newest" => query.OrderByDescending(g => g.DueDate),
            "Oldest" => query.OrderBy(g => g.DueDate),
            _ => query.OrderBy(g => g.DueDate)
        };

        var searchResults = await query.ToListAsync();
        return new ObservableCollection<Goal>(searchResults);
    }

    public Goal? GetGoalById(int id) => Goals.FirstOrDefault(g => g.Id == id);
}
