using CommunityToolkit.Mvvm.ComponentModel;
using GoalsCreaterAndTracker.Features.MainWindow;
using System;
using System.Collections.Generic;
using System.Text;

namespace GoalsCreaterAndTracker.Features.CompletedGoals
{
    public partial class CompletedGoalsViewModel : ObservableObject
    {
        private MainWindowViewModel _mainWindowViewModel;

        public CompletedGoalsViewModel(MainWindowViewModel mainWindowViewModel)
        {
            _mainWindowViewModel = mainWindowViewModel;
        }
    }
}
