using Model;

namespace Controller
{
    public static class Data
    {
        public static Competition competition;

        public static Race currentrace;

        //public static event EventHandler<RaceFinishedEventArgs> RaceFinished;
        public static void Initialize()
        {
            competition = new Competition();
            SetParticipants();
            SetTracks();
            NextRace();
            currentrace.SetRaceStartPosition(currentrace.Track, competition.Participants);
            currentrace.startTimer();
        }

        public static void SetParticipants()
        {
            competition.Participants.Add(new Driver("Jantje", TeamColors.Blue, new Car(50, 3, 8, false)));
            competition.Participants.Add(new Driver("Letsie", TeamColors.Grey, new Car(40, 3, 7, false)));
            competition.Participants.Add(new Driver("BoB", TeamColors.Yellow, new Car(30, 4, 5, false)));
            competition.Participants.Add(new Driver("Monkey Man", TeamColors.Red, new Car(60, 2, 9, false)));
            competition.Participants.Add(new Driver("Nasa Peepo", TeamColors.Green, new Car(90, 2, 8, false)));
            competition.Participants.Add(new Driver("Super Ellie", TeamColors.Brown, new Car(99, 2, 10, false)));
        }

        public static void SetTracks()
        {
            /* */
            competition.Tracks.Enqueue(new Track("Loopla", new[] {
            SectionTypes.StartGrid,
            SectionTypes.StartGrid,
            SectionTypes.StartGrid,
            SectionTypes.RightCorner,
            SectionTypes.Straight,
            SectionTypes.RightCorner,
            SectionTypes.Straight,
            SectionTypes.Straight,
            SectionTypes.Straight,
            SectionTypes.Straight,
            SectionTypes.RightCorner,
            SectionTypes.Straight,
            SectionTypes.RightCorner,
            SectionTypes.Finish
        }));

            competition.Tracks.Enqueue(new Track("La Zigg Zagg Go", new[] {
                SectionTypes.StartGrid,
                SectionTypes.StartGrid,
                SectionTypes.StartGrid,
                SectionTypes.Straight,
                SectionTypes.Straight,
                SectionTypes.Straight,
                SectionTypes.LeftCorner,
                SectionTypes.LeftCorner,
                SectionTypes.Straight,
                SectionTypes.Straight,
                SectionTypes.Straight,
                SectionTypes.Straight,
                SectionTypes.Straight,
                SectionTypes.RightCorner,
                SectionTypes.RightCorner,
                SectionTypes.Straight,
                SectionTypes.Straight,
                SectionTypes.Straight,
                SectionTypes.Straight,
                SectionTypes.Straight,
                SectionTypes.LeftCorner,
                SectionTypes.LeftCorner,
                SectionTypes.Straight,
                SectionTypes.Straight,
                SectionTypes.Straight,
                SectionTypes.Straight,
                SectionTypes.Straight,
                SectionTypes.Straight,
                SectionTypes.Straight,
                SectionTypes.LeftCorner,
                SectionTypes.Straight,
                SectionTypes.Straight,
                SectionTypes.LeftCorner,
                SectionTypes.Finish
        }));

            competition.Tracks.Enqueue(new Track("Loopla2", new[] {
            SectionTypes.StartGrid,
            SectionTypes.StartGrid,
            SectionTypes.StartGrid,
            SectionTypes.LeftCorner,
            SectionTypes.LeftCorner,
            SectionTypes.RightCorner,
            SectionTypes.LeftCorner,
            SectionTypes.Straight,
            SectionTypes.Straight,
            SectionTypes.LeftCorner,
            SectionTypes.RightCorner,
            SectionTypes.LeftCorner,
            SectionTypes.LeftCorner,
            SectionTypes.Finish
        }));
        }

        public static void NextRace()
        {
            Track currentTrack = competition.NextTrack();
            if (currentTrack != null)
            {
                currentrace = new Race(currentTrack, competition.Participants);
            }
            competition.AddPoints(currentrace.FinishedFroggehs);
        }
    }
}