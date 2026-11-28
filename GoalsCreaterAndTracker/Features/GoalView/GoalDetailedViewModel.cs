using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GoalsCreaterAndTracker.Core.Helpers;
using GoalsCreaterAndTracker.Features.Steps;
using GoalsCreaterAndTracker.Models;
using GoalsCreaterAndTracker.Services;
using System.Collections.ObjectModel;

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
        private async Task CompleteGoal()
        {
            if (_goal is null) return;
            GoalService goalService = new GoalService();
            await goalService.CompleteGoalAsync(_goal);
        }

        [RelayCommand]
        private async Task UpdateGoal()
        {
            NavigationHelper.MainViewModel?.NavigateToGoalForm(_goal);
        }

        [RelayCommand]
        private async Task DeleteGoal()
        {
            if (_goal is null) return;
            GoalService goalService = new GoalService();
            await goalService.DeleteGoalAsync(_goal);
        }

        partial void OnProgressChanged(GoalState value)
        {
            if (_goal is null || _goal.State == value) return;

            _goal.State = value;
            GoalService goalService = new GoalService();
            _ = goalService.UpdateGoalAsync(_goal); // Replace with your actual save/update method
        }
    }
}
