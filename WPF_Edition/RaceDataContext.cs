using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Controller;
using Model;

namespace WPF_Edition
{
    public class RaceDataContext : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private IEnumerable<string>? _sectionTimes;

        public IEnumerable<string> SectionTimes
        {
            get
            {
                return _sectionTimes;
            }

            set
            {
                _sectionTimes = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(""));
            }
        }

        private IEnumerable<string>? _timesBroken;

        public IEnumerable<string> TimesBroken
        {
            get
            {
                return _timesBroken;
            }

            set
            {
                _timesBroken = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(""));
            }
        }

        private IEnumerable<string>? _frogRounds;

        public IEnumerable<string> FrogRounds
        {
            get
            {
                return _frogRounds;
            }

            set
            {
                _frogRounds = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(""));
            }
        }

        public RaceDataContext()
        {
            if (Data.currentrace != null)
            {
                Data.currentrace.DriversChanged += OnDriversChanged;
            }
        }

        public void OnDriversChanged(object sender, EventArgs e)
        {
            TimesBroken = Data.competition.FroggehGotBreaks.GetList().Select(i => $"{i.Name} - {((FroggehGotBreaks)i).Time}");
            SectionTimes = Data.competition.FroggehSectionSpeed.GetList().Select(i => $"{i.Name} - {((FroggehSectionSpeed)i).Time}");
            List<string> result = new List<string>();

            for (int i = 0; i < Data.currentrace._players.Count; i++)
            {
                result.Add(" " + Data.currentrace._players.ElementAt(i).ToString());
            }

            FrogRounds = result;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(""));
        }
    }
}