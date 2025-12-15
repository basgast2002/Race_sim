using Controller;
using Model;
using System;
using System.Windows;
using System.Windows.Threading;

namespace WPF_Edition
{
    public partial class MainWindow : Window
    {
        private CompetitionPartStats _competitionPartStats;

        private CurrentRaceStats _currentRaceStats;

        private RaceDataContext racestats = new RaceDataContext();

        private DataContextMainWindow mainwindowstats = new DataContextMainWindow();

        private CompetitionDataContext competitionstats = new CompetitionDataContext();

        public MainWindow()
        {
            InitializeComponent();
            Data.Initialize();

            AssetHandler.Initialize();
            DataEventsInit();
        }

        private void DataEventsInit()
        {
            Data.currentrace.DriversChanged += OnDriversChanged;
            Data.currentrace.RaceFinished += OnNextRace;
            Data.currentrace.RaceFinished += competitionstats.OnRaceFinished;
            Data.currentrace.DriversChanged += racestats.OnDriversChanged;
        }

        public void OnDriversChanged(object sender, EventArgs e)
        {
            DriversChangedEventArgs driverE = (DriversChangedEventArgs)e;
            this.TrackImg.Dispatcher.BeginInvoke(
                DispatcherPriority.Render,
                new Action(() =>
                {
                    this.TrackImg.Source = null;
                    this.TrackImg.Source = WPFVisualize.DrawRace(driverE.track);
                }));
        }

        public void OnNextRace(object sender, EventArgs e)
        {
            AssetHandler.ClearCache();
            Data.currentrace.EventCleanUp();
            Data.competition.FroggehGotBreaks.Reset();
            Data.competition.FroggehSectionSpeed.Reset();
            Data.NextRace();

            Data.currentrace.DriversChanged += mainwindowstats.OnDriversChanged;

            Data.currentrace.DriversChanged += OnDriversChanged;
            Data.currentrace.RaceFinished += OnNextRace;
            Data.currentrace.startTimer();
        }

        public void MenuItem_ShowCurrentRaceStats_Click(object sender, RoutedEventArgs e)
        {
            _currentRaceStats = new CurrentRaceStats();
            _currentRaceStats.Show();
        }

        public void MenuItem_ShowCompPartStats_Click(object sender, RoutedEventArgs e)
        {
            _competitionPartStats = new CompetitionPartStats(competitionstats);
            _competitionPartStats.Show();
        }

        public void MenuItem_Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}