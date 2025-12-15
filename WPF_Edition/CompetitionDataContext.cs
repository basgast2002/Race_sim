using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using Controller;
using Model;

namespace WPF_Edition
{
    public class CompetitionDataContext : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private IEnumerable<string> frogpoint;

        private string best;

        public CompetitionDataContext()
        {
            frogpoint = new List<string>();
            best = string.Empty;
        }

        public IEnumerable<string> AllPoints
        {
            get { return frogpoint; }

            set
            {
                frogpoint = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(""));
            }
        }

        public string BestFroggeh
        {
            get { return best; }
            set { best = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs("")); }
        }

        public void OnRaceFinished(Object sender, EventArgs e)
        {
            AllPoints = Data.competition.FroggehPoints.GetList()
            .Select(i => $"{i.Name} - {((FroggehPoints)i).Points}");
            BestFroggeh = Data.competition.FroggehPoints.GetBest(Data.competition.FroggehPoints.GetList());
        }
    }
}