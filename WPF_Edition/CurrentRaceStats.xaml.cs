using System.Windows;

namespace WPF_Edition
{
    /// <summary>
    /// Interaction logic for CurrentRaceStats.xaml
    /// </summary>
    public partial class CurrentRaceStats : Window
    {
        public CurrentRaceStats()
        {
            InitializeComponent();
            DataContext = new RaceDataContext();
        }
    }
}