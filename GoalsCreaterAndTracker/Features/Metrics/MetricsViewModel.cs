
using CommunityToolkit.Mvvm.ComponentModel;
using GoalsCreaterAndTracker.Features.MainWindow;
using GoalsCreaterAndTracker.Services;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using System.Collections.ObjectModel;

namespace GoalsCreaterAndTracker.Features.Metrics
{
    public partial class MetricsViewModel : ObservableObject
    {
        [ObservableProperty]
        private int _completedGoalsCount;

        [ObservableProperty]
        private int _totalGoalsCount;

        [ObservableProperty]
        private ObservableCollection<ISeries> _weeklyCompletedGoalsSeries = new();

        [ObservableProperty]
        private ObservableCollection<ISeries> _monthlyCompletedGoalsSeries = new();

        [ObservableProperty]
        private ObservableCollection<ISeries> _burnDownGoalsSeries = new();

        private readonly MainWindowViewModel _mainWindowViewModel;

        public List<Axis> WeeklyXAxes { get; }
        public List<Axis> MonthlyXAxes { get; }
        public List<Axis> BurnDownXAxes { get; }

        public List<Axis> WeeklyYAxes { get; }
        public List<Axis> MonthlyYAxes { get; }
        public List<Axis> BurnDownYAxes { get; }

        public MetricsViewModel(MainWindowViewModel mainWindowViewModel)
        {
            _mainWindowViewModel = mainWindowViewModel;

            WeeklyXAxes = new List<Axis>
            {
                new Axis
                {
                    Labels = GenerateWeekLabels(),
                    Name = "Week"
                }
            };

            MonthlyXAxes = new List<Axis>
            {
                new Axis
                {
                    Labels = GenerateMonthLabels(),
                    Name = "Month"
                }
            };

            BurnDownXAxes = new List<Axis>
            {
                new Axis
                {
                    Name = "Goal Due Date",
                    Labeler = value =>
                    {
                        var dates = BurnDownXAxes.FirstOrDefault()?.Labels;
                        int index = (int)value;

                        return dates != null &&
                               index >= 0 &&
                               index < dates.Count
                            ? dates[index]
                            : string.Empty;
                    }
                }
            };

            WeeklyYAxes = CreateCountAxis("Completed Goals");
            MonthlyYAxes = CreateCountAxis("Completed Goals");
            BurnDownYAxes = CreateCountAxis("Steps");

            // Load metrics from database
            _ = RefreshMetrics();
        }

        private static List<Axis> CreateCountAxis(string name)
        {
            return new List<Axis>
            {
                new Axis
                {
                    Name = name,
                    MinLimit = 0,
                    MinStep = 1,
                    Labeler = value => value.ToString("N0")
                }
            };
        }

        private static string[] GenerateWeekLabels()
        {
            var today = DateTime.Today;
            var startOfWeek = GetStartOfWeek(today);

            return Enumerable.Range(0, 9)
                .Reverse()
                .Select(i => startOfWeek.AddDays(-7 * i))
                .Select(date => date.ToString("dd MMM"))
                .ToArray();
        }

        private static string[] GenerateMonthLabels()
        {
            var today = DateTime.Today;

            return Enumerable.Range(0, 12)
                .Reverse()
                .Select(i => new DateTime(today.Year, today.Month, 1).AddMonths(-i))
                .Select(date => date.ToString("MMM yy"))
                .ToArray();
        }

        private static DateTime GetStartOfWeek(DateTime date)
        {
            int difference =
                (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;

            return date.AddDays(-difference).Date;
        }

        public async Task RefreshMetrics()
        {
            try
            {
                var goalService = new GoalService();

                // Retrieve weekly completed goals
                var weeklyData =
                    await goalService.GetWeeklyCompletedGoalNumbers();

                // Retrieve monthly completed goals
                var monthlyData =
                    await goalService.GetMonthlyCompletedGoalNumbers();

                // Retrieve active goals and their total/remaining steps
                var burnDownData =
                    await goalService.GetGoalsAndRemainingStepsForBurnDownChart();

                // Update charts
                UpdateWeeklyData(weeklyData);
                UpdateMonthlyData(monthlyData);

                UpdateBurnDownData(
                    burnDownData.Select(g => g.Date),
                    burnDownData.Select(g => g.TotalSteps),
                    burnDownData.Select(g => g.RemainingSteps));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    $"Failed to refresh metrics: {ex}");
            }
        }

        public void UpdateWeeklyData(IEnumerable<int> values)
        {
            WeeklyCompletedGoalsSeries = new ObservableCollection<ISeries>
            {
                new ColumnSeries<int>
                {
                    Name = "Completed Goals",
                    Values = new ObservableCollection<int>(values)
                }
            };
        }

        public void UpdateMonthlyData(IEnumerable<int> values)
        {
            MonthlyCompletedGoalsSeries = new ObservableCollection<ISeries>
            {
                new ColumnSeries<int>
                {
                    Name = "Completed Goals",
                    Values = new ObservableCollection<int>(values)
                }
            };
        }

        public void UpdateBurnDownData(
            IEnumerable<DateTime> dates,
            IEnumerable<int> totalSteps,
            IEnumerable<int> remainingSteps)
        {
            var dateLabels = dates
                .Select(date => date.ToString("dd MMM"))
                .ToArray();

            BurnDownXAxes[0].Labels = dateLabels;

            BurnDownGoalsSeries = new ObservableCollection<ISeries>
            {
                new LineSeries<int>
                {
                    Name = "Total Steps",
                    Values = new ObservableCollection<int>(totalSteps),
                    GeometrySize = 0
                },
                new LineSeries<int>
                {
                    Name = "Remaining Steps",
                    Values = new ObservableCollection<int>(remainingSteps)
                }
            };
        }
    }
}
