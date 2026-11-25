using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GoalsCreaterAndTracker.Core.Services;
using GoalsCreaterAndTracker.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace GoalsCreaterAndTracker.Features.Steps
{
    public partial class StepViewModel : ObservableObject
    {
        public Step Model { get; }

        [ObservableProperty]
        private string _description = string.Empty;
        [ObservableProperty]
        private bool _isCompleted = false;

        public StepViewModel(Step step)
        {
            Model = step;
            _description = step.Description;
            _isCompleted = step.IsCompleted;
        }

        [RelayCommand]
        private async Task ChangeCompletion(StepViewModel? stepVm)
        {
            if (stepVm is null) return;
            StepService stepService = new StepService();
            Step step = stepVm.Model;
            step.IsCompleted = !step.IsCompleted;
            await stepService.ToggleStepCompletion(step);
        }
    }
}
