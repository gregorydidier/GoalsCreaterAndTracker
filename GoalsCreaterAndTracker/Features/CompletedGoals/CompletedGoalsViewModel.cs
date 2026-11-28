using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GoalsCreaterAndTracker.Features.MainWindow;
using GoalsCreaterAndTracker.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace GoalsCreaterAndTracker.Features.CompletedGoals
{
    public partial class CompletedGoalsViewModel : ObservableObject
    {
        private readonly MainWindowViewModel _mainWindowViewModel;

        [ObservableProperty]
        private string _searchText = string.Empty;

        [ObservableProperty]
        private string _orderBy = "Newest";

        [ObservableProperty]
        private ObservableCollection<Goal> _completedGoals = new();

        public CompletedGoalsViewModel(MainWindowViewModel mainWindowViewModel)
        {
            _mainWindowViewModel = mainWindowViewModel;

            // Automatically load completed goals when this ViewModel is created
            _ = LoadCompletedGoalsAsync();
        }

        [RelayCommand]
        private async Task LoadCompletedGoalsAsync()
        {
            await _mainWindowViewModel.goalService.LoadCompletedGoalsAsync();
            await SearchCompletedGoalsAsync();
        }

        [RelayCommand]
        private async Task SearchCompletedGoalsAsync()
        {
            // Always query the service (which already handles empty SearchText + OrderBy)
            CompletedGoals = await _mainWindowViewModel.goalService.SearchCompletedGoals(SearchText, OrderBy);
        }

        partial void OnSearchTextChanged(string value) => _ = SearchCompletedGoalsAsync();
        partial void OnOrderByChanged(string value) => _ = SearchCompletedGoalsAsync();
    }

}
