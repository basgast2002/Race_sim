using System.Collections.Generic;

namespace Model
{
    public class Competition
    {
        public List<IParticipant> Participants;

        public Queue<Track> Tracks;

        public Dictionary<IParticipant, int> points;

        public Dictionary<IParticipant, string> equipment;

        public Dictionary<IParticipant, int> timesBrokenDown;

        public RaceToData<FroggehPoints> FroggehPoints { get; set; }

        public RaceToData<FroggehSectionSpeed> FroggehSectionSpeed { get; set; }

        public RaceToData<FroggehGotBreaks> FroggehGotBreaks { get; set; }

        public RaceToData<FroggehSpeedPTrack> FroggehSpeedPTrack { get; set; }

        public Competition()
        {
            Participants = new List<IParticipant>();
            Tracks = new Queue<Track>();
            FroggehPoints = new RaceToData<FroggehPoints>();
            FroggehSectionSpeed = new RaceToData<FroggehSectionSpeed>();
            FroggehGotBreaks = new RaceToData<FroggehGotBreaks>();
            FroggehSpeedPTrack = new RaceToData<FroggehSpeedPTrack>();
        }

        public void AddTrack(Track track)
        {
            Tracks.Enqueue(track);
        }

        public Track NextTrack()
        {
            if (Tracks.Count > 0)
            {
                return Tracks.Dequeue();
            }
            else
            {
                return null;
            }
        }

        public void AddPoints(Queue<IParticipant> FinishedFroggehs)
        {
            var max = FinishedFroggehs.Count * 2;
            var points = max + 2;
            while (FinishedFroggehs.Count > 0)
            {
                points -= 2;
                var currentFrog = FinishedFroggehs.Dequeue();
                FroggehPoints.AddItemToList(new FroggehPoints()
                {
                    Points = points,
                    Name = currentFrog.Name
                });
            }
        }

        public void SectionTimesToFrog(string name, Section section)
        {
            FroggehSectionSpeed.AddItemToList(new FroggehSectionSpeed()
            {
                Name = name,
                Section = section,
                Time = 0.5
            });
        }

        public void AddFroggehBreak(string name)
        {
            FroggehGotBreaks.AddItemToList(new FroggehGotBreaks()
            {
                Name = name,
                Time = +0.5
            });
        }

        public void AddFroggehSpeedPTrack(List<IParticipant> partList, Track track)
        {
            foreach (var participant in partList)
            {
                FroggehSpeedPTrack.AddItemToList(new FroggehSpeedPTrack()
                {
                    Name = participant.Name,
                    Performance = participant.equipment.Performance,
                    Speed = participant.equipment.Speed,
                    Track = track
                });
            }
        }
    }
}