using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using GoalsCreaterAndTracker.Data;
using GoalsCreaterAndTracker.Features.MainWindow;
using GoalsCreaterAndTracker.Features.Steps;
using GoalsCreaterAndTracker.Models;
using GoalsCreaterAndTracker.Services; // Adjust namespace to match where OpenAiGoalService lives
using Microsoft.Identity.Client;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;

namespace GoalsCreaterAndTracker.Features.GoalForm
{
    public partial class GoalFormViewModel : ObservableObject
    {
        private readonly MainWindowViewModel _mainWindowViewModel;
        private readonly OpenAiGoalService _aiService = new();

        public IEnumerable<GoalPriority> Priorities { get; } = Enum.GetValues<GoalPriority>();
        public IEnumerable<GoalCategory> Categories { get; } = Enum.GetValues<GoalCategory>();

        [ObservableProperty]
        private string _pageTitle = "Create New Goal";

        [ObservableProperty]
        private bool _isCreateMode = true;

        private readonly Goal? _existingGoal;

        // --- AI Creation Properties ---
        [ObservableProperty]
        private string _aiPrompt = string.Empty;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsNotBusy))]
        private bool _isBusy;

        public bool IsNotBusy => !IsBusy;

        // --- Goal Form Properties ---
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

        public GoalFormViewModel(MainWindowViewModel mainWindowViewModel, Goal? goalToEdit = null)
        {
            _mainWindowViewModel = mainWindowViewModel;
            _existingGoal = goalToEdit;
            IsCreateMode = goalToEdit == null;
            PageTitle = IsCreateMode ? "Create New Goal" : "Edit Goal";

            if (!IsCreateMode && _existingGoal != null)
            {
                GoalTitle = _existingGoal.Title;
                GoalDescription = _existingGoal.Description;
                GoalPriority = _existingGoal.Priority;
                GoalCategory = _existingGoal.Category;
                GoalStartDate = _existingGoal.StartDate;
                GoalEndDate = _existingGoal.DueDate;
                GoalSteps = new ObservableCollection<Step>(_existingGoal.Steps);
            }
            else
            {
                GoalStartDate = DateTime.Today;
                GoalSteps = new ObservableCollection<Step>();
            }
        }

        [RelayCommand]
        private async Task GenerateAiGoalAsync()
        {
            if (string.IsNullOrWhiteSpace(AiPrompt))
            {
                MessageBox.Show("Please describe the goal you want to create first.",
                                "Prompt Required", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                IsBusy = true;

                Goal? generatedGoal = await _aiService.GenerateGoalAsync(AiPrompt);

                if (generatedGoal != null)
                {
                    GoalTitle = generatedGoal.Title;
                    GoalDescription = generatedGoal.Description;
                    GoalPriority = generatedGoal.Priority;
                    GoalCategory = generatedGoal.Category;
                    GoalStartDate = DateTime.Today;
                    GoalEndDate = generatedGoal.DueDate;

                    GoalSteps.Clear();
                    if (generatedGoal.Steps != null)
                    {
                        int stepNum = 1;
                        foreach (var step in generatedGoal.Steps)
                        {
                            step.StepNumber = stepNum++;
                            step.IsCompleted = false;
                            GoalSteps.Add(step);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "AI Generation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            finally
            {
                IsBusy = false;
            }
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

            var step = new Step
            {
                StepNumber = GoalSteps.Count + 1,
                Description = StepDescription.Trim(),
                IsCompleted = false
            };

            GoalSteps.Add(step);
            StepDescription = string.Empty;
        }

        [RelayCommand]
        private async Task SaveGoal()
        {
            if (!IsCreateMode && _existingGoal != null)
            {
                _existingGoal.Title = GoalTitle;
                _existingGoal.Description = GoalDescription;
                _existingGoal.Priority = GoalPriority;
                _existingGoal.Category = GoalCategory;
                _existingGoal.StartDate = GoalStartDate;
                _existingGoal.DueDate = GoalEndDate;
                _existingGoal.Steps = GoalSteps;
                using (var db = new AppDbContext())
                {
                    db.Goals.Update(_existingGoal);
                    await db.SaveChangesAsync();
                }
            }
            else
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
            }
            _mainWindowViewModel.NavigateToDashboard();
        }

        [RelayCommand]
        private void DeleteStep(Step step)
        {
            if (step is null) return;
            GoalSteps.Remove(step);
        }

        [RelayCommand]
        private void MoveStepUp(Step? step)
        {
            if (step is null) return;

            int currentIndex = GoalSteps.IndexOf(step);
            if (currentIndex <= 0) return;

            int targetIndex = currentIndex - 1;
            Step stepAbove = GoalSteps[targetIndex];

            stepAbove.StepNumber++;
            step.StepNumber--;

            GoalSteps.Move(currentIndex, targetIndex);
        }

        [RelayCommand]
        private void MoveStepDown(Step? step)
        {
            if (step is null) return;

            int currentIndex = GoalSteps.IndexOf(step);
            if (currentIndex < 0 || currentIndex >= GoalSteps.Count - 1) return;

            int targetIndex = currentIndex + 1;
            Step stepBelow = GoalSteps[targetIndex];

            stepBelow.StepNumber--;
            step.StepNumber++;

            GoalSteps.Move(currentIndex, targetIndex);
        }
    }
}
