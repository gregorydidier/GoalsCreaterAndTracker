using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GoalsCreaterAndTracker.Core;
using GoalsCreaterAndTracker.Features.GoalView;
using GoalsCreaterAndTracker.Features.MainWindow;
using GoalsCreaterAndTracker.Models;
using System.Collections.ObjectModel;
using System.Collections.Specialized;

namespace GoalsCreaterAndTracker.Features.Dashboard
{
    public partial class DashboardViewModel : ObservableObject
    {
        public ObservableCollection<GoalSummaryViewModel> GoalSummaries { get; } = new();

        [ObservableProperty]
        private GoalSummaryViewModel? _selectedGoal;

        [ObservableProperty]
        private GoalDetailedViewModel? _selectedGoalDetails;

        [ObservableProperty]
        private string _searchText = string.Empty;

        public ObservableCollection<Goal> Goals => _mainWindowViewModel.goalService.Goals;
        private readonly MainWindowViewModel _mainWindowViewModel;

        public DashboardViewModel(MainWindowViewModel mainWindowViewModel)
        {
            _mainWindowViewModel = mainWindowViewModel;

            // Populate any goals already loaded
            RefreshGoalSummaries();

            // Listen for async database loads or new goals added to GoalService.Goals
            Goals.CollectionChanged += OnGoalsCollectionChanged;
        }

        private void OnGoalsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            RefreshGoalSummaries();
        }

        private void RefreshGoalSummaries()
        {
            GoalSummaries.Clear();
            foreach (var goal in Goals.Where(g => !g.IsCompleted))
            {
                GoalSummaries.Add(new GoalSummaryViewModel(goal));
            }
        }

        partial void OnSelectedGoalChanged(GoalSummaryViewModel? value)
        {
            var matchedGoal = value != null
                ? _mainWindowViewModel.goalService.GetGoalById(value.Id)
                : null;

            SelectedGoalDetails = matchedGoal != null
                ? new GoalDetailedViewModel(matchedGoal)
                : null;
        }

        [RelayCommand]
        private void OpenNewGoalWindow()
        {
            _mainWindowViewModel.NavigateToGoalForm();
        }

        [RelayCommand]
        private async Task Search()
        {
            GoalSummaries.Clear();
            ObservableCollection<Goal> searchResults = await _mainWindowViewModel.goalService.SearchGoals(SearchText);
            foreach (var goal in searchResults)
            {
                GoalSummaries.Add(new GoalSummaryViewModel(goal));
            }
        }
    }
}
