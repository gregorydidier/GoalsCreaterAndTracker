using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using GoalsCreaterAndTracker.Data;
using GoalsCreaterAndTracker.Features.MainWindow;
using GoalsCreaterAndTracker.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GoalsCreaterAndTracker.Features.Settings
{
    public partial class SettingsViewModel : ObservableObject
    {
        private readonly MainWindowViewModel _mainWindowViewModel;

        [ObservableProperty] private string _selectedModel = "gpt-4o-mini";
        [ObservableProperty] private bool _enableNotifications;
        [ObservableProperty] private int _defaultGoalDuration = 30;
        [ObservableProperty] private string _apiKeyStatusText = string.Empty;

        public List<string> AvailableModels { get; } = new() { "gpt-4o-mini", "gpt-4o" };

        public SettingsViewModel(MainWindowViewModel mainWindowViewModel)
        {
            _mainWindowViewModel = mainWindowViewModel;
            LoadSettings();
        }

        private void LoadSettings()
        {
            using var db = new AppDbContext();
            var settings = db.Settings.FirstOrDefault();
            if (settings == null) return;

            SelectedModel = settings.OpenAIModel;
            EnableNotifications = settings.EnableNotifications;
            DefaultGoalDuration = settings.DefaultGoalDuration;

            ApiKeyStatusText = !string.IsNullOrEmpty(settings.OpenAIKey)
                ? "✓ API Key is saved and encrypted"
                : "No API Key saved yet";
        }

        [RelayCommand]
        private async Task SaveSettingsAsync(object? parameter)
        {
            using var db = new AppDbContext();
            var settings = db.Settings.FirstOrDefault();
            if (settings == null)
            {
                settings = new Models.Settings();
                db.Settings.Add(settings);
            }

            settings.OpenAIModel = SelectedModel;
            settings.EnableNotifications = EnableNotifications;
            settings.DefaultGoalDuration = DefaultGoalDuration;

            // Encrypt the new password if the user entered one
            if (parameter is System.Windows.Controls.PasswordBox passwordBox &&
                !string.IsNullOrWhiteSpace(passwordBox.Password))
            {
                settings.OpenAIKey = EncryptionHelper.Encrypt(passwordBox.Password);
                passwordBox.Clear();
                ApiKeyStatusText = "✓ API Key updated and encrypted";
            }

            await db.SaveChangesAsync();
        }
    }
}
