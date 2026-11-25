using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GoalsCreaterAndTracker.Core.Helpers;
using GoalsCreaterAndTracker.Features.GoalForm;
using GoalsCreaterAndTracker.Features.Dashboard;
using GoalsCreaterAndTracker.Models;
using GoalsCreaterAndTracker.Services;

namespace GoalsCreaterAndTracker.Features.MainWindow
{
    public partial class MainWindowViewModel: ObservableObject
    {
        [ObservableProperty]
        private ObservableObject _currentViewModel;
        public readonly GoalService goalService;

        public MainWindowViewModel()
        {
            goalService = new GoalService();
            CurrentViewModel = new DashboardViewModel(this);
            _ = goalService.LoadGoalsAsync();
            NavigationHelper.MainViewModel = this;
        }

        public void NavigateToGoalForm(Goal? goal = null)
        {
            CurrentViewModel = new GoalFormViewModel(this, goal);
        }

        // Navigate to Edit Goal View

        [RelayCommand]
        public void NavigateToDashboard()
        {
            CurrentViewModel = new DashboardViewModel(this);
        }

        // Navigate to Completed Goals View
        [RelayCommand]
        public void NavigateToCompletedGoals()
        {
        }

        // Navigate to Metrics View
        [RelayCommand]
        public void NavigateToMetrics()
        {
        }

        // Navigate to Settings View
        [RelayCommand]
        public void NavigateToSettings()
        {
        }
    }
}
