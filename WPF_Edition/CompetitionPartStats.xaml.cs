using System.Windows;

namespace WPF_Edition
{
    /// <summary>
    /// Interaction logic for CompetitionPartStats.xaml
    /// </summary>
    public partial class CompetitionPartStats : Window
    {
        public CompetitionPartStats(CompetitionDataContext _DataContext)
        {
            InitializeComponent();
            this.DataContext = _DataContext;
        }
    }
}