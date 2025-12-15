using System;


namespace Controller
{
    public class RaceFinishedEventArgs : EventArgs
    {
        public Race race { get; set; } = null;

        public RaceFinishedEventArgs(Race raceInput)
        {
            this.race = raceInput;
        }
    }
}