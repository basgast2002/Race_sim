using Controller;
using System;
using System.ComponentModel;

namespace WPF_Edition
{
    public class DataContextMainWindow : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public DataContextMainWindow()
        {
            if (Data.currentrace != null)
            {
                Data.currentrace.DriversChanged += OnDriversChanged;
            }
        }

        public string CurrentTrackName
        {
            get => Data.currentrace != null
                ? $"Current track:\n{Data.currentrace.Track.Name}"
                : "All races\nhave finished!";
        }

        public void OnDriversChanged(Object sender, EventArgs e)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(""));
        }
    }
}