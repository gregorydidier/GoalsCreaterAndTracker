using CommunityToolkit.Mvvm.ComponentModel;
using GoalsCreaterAndTracker.Features.MainWindow;
using System;
using System.Collections.Generic;
using System.Text;

namespace GoalsCreaterAndTracker.Features.Settings
{
    public partial class SettingsViewModel : ObservableObject
    {
        private MainWindowViewModel _mainWindowViewModel;

        public SettingsViewModel(MainWindowViewModel mainWindowViewModel)
        {
            _mainWindowViewModel = mainWindowViewModel;
        }
    }
}
