using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using GoalsCreaterAndTracker.Data;
using GoalsCreaterAndTracker.Features.MainWindow;
using GoalsCreaterAndTracker.Models;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using static GoalsCreaterAndTracker.Core.Messages.GoalCreatedMessages;

namespace GoalsCreaterAndTracker.Features.AddGoal
{
    public partial class NewGoalViewModel : ObservableObject
    {
        private readonly MainWindowViewModel _mainWindowViewModel;
        public IEnumerable<GoalPriority> Priorities { get; } = Enum.GetValues<GoalPriority>();
        public IEnumerable<GoalCategory> Categories { get; } = Enum.GetValues<GoalCategory>();

        [ObservableProperty]
        private string _goalTitle = string.Empty;
        [ObservableProperty]
        private string _goalDescription = string.Empty;
        [ObservableProperty]
        private GoalPriority _goalPriority = GoalPriority.Medium;
        [ObservableProperty]
        private GoalCategory _goalCategory = GoalCategory.Personal;
        [ObservableProperty]
        private DateTime _goalStartDate = DateTime.Today;
        [ObservableProperty]
        private DateTime _goalEndDate = DateTime.Today;
        [ObservableProperty]
        private ObservableCollection<Step> _goalSteps = new ObservableCollection<Step>();
        [ObservableProperty]
        private string _stepDescription = string.Empty;

        public NewGoalViewModel(MainWindowViewModel mainWindowViewModel)
        {
            _mainWindowViewModel = mainWindowViewModel;
        }

        [RelayCommand]
        private void OpenDashboardWindow()
        {
            _mainWindowViewModel.NavigateToDashboard();
        }

        [RelayCommand]
        private void AddStep()
        {
            if (string.IsNullOrWhiteSpace(StepDescription))
                return;

            // 1. Create the Step from the bound string
            var step = new Step
            {
                Description = StepDescription.Trim(), // Replace 'Description' with your Step property name
                IsCompleted = false
            };

            // 2. Add it to the goal's step list
            GoalSteps.Add(step);

            // 3. Clear the input box automatically
            StepDescription = string.Empty;
        }

        [RelayCommand]
        private async Task SaveGoal()
        {
            Goal newGoal = new Goal
            {
                Title = GoalTitle,
                Description = GoalDescription,
                Priority = GoalPriority,
                Category = GoalCategory,
                StartDate = GoalStartDate,
                DueDate = GoalEndDate,
                Steps = GoalSteps
            };

            using (var db = new AppDbContext())
            {
                db.Goals.Add(newGoal);
                await db.SaveChangesAsync();
            }
            _mainWindowViewModel.goalService.Goals.Add(newGoal);

            _mainWindowViewModel.NavigateToDashboard();
        }
    }
}
