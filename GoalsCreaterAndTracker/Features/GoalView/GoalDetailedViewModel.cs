using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GoalsCreaterAndTracker.Core.Helpers;
using GoalsCreaterAndTracker.Core.Services;
using GoalsCreaterAndTracker.Features.MainWindow;
using GoalsCreaterAndTracker.Features.Steps;
using GoalsCreaterAndTracker.Models;
using GoalsCreaterAndTracker.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace GoalsCreaterAndTracker.Features.GoalView
{
    public partial class GoalDetailedViewModel: ObservableObject
    {
        private readonly Goal _goal;
        [ObservableProperty]
        private string _title = string.Empty;

        [ObservableProperty]
        private string _description = string.Empty;

        [ObservableProperty]
        private GoalState _progress;

        [ObservableProperty]
        private GoalPriority _priority;

        [ObservableProperty]
        private GoalCategory _category;

        [ObservableProperty]
        private DateTime _dueDate = DateTime.Today;

        [ObservableProperty]
        private ObservableCollection<StepViewModel> _steps = new ObservableCollection<StepViewModel>();

        public GoalDetailedViewModel(Goal goal)
        {
            _goal = goal;
            _title = goal.Title;
            _description = goal.Description;
            _progress = goal.State;
            _priority = goal.Priority;
            _category = goal.Category;
            _dueDate = goal.DueDate;
            _steps = new ObservableCollection<StepViewModel>(goal.Steps.Select(s => new StepViewModel(s)));
        }

        [RelayCommand]
        private async Task CompleteGoal(Goal? goal)
        {
            if (goal is null) return;
            GoalService goalService = new GoalService();
            await goalService.CompleteGoalAsync(goal);
        }

        [RelayCommand]
        private async Task UpdateGoal(Goal? goal)
        {
            NavigationHelper.MainViewModel?.NavigateToGoalForm(_goal);
        }

        [RelayCommand]
        private async Task DeleteGoal(Goal? goal)
        {
            if (goal is null) return;
            GoalService goalService = new GoalService();
            await goalService.DeleteGoalAsync(goal);
        }
    }
}
