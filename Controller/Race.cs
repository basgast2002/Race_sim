using System;
using System.Collections.Generic;
using System.Linq;
using System.Timers;
using Model;

namespace Controller
{
    public class Race
    {
        private const int interval = 500;

        public Dictionary<Section, SectionData> _positions { get; set; }

        public Track Track { get; set; }

        public List<IParticipant> Participants { get; set; }

        public DateTime StartTime { get; set; }

        private Random _random = new Random();

        private Timer _timer;

        private static bool EquipmentRandomized = false;

        private SectionData finishsection;

        private const int laps = 1;

        public Dictionary<string, int> _players { get; set; } = new Dictionary<string, int>();

        public event EventHandler<DriversChangedEventArgs> DriversChanged;

        public event EventHandler<RaceFinishedEventArgs> RaceFinished;

        public Queue<IParticipant> FinishedFroggehs { get; set; } = new Queue<IParticipant>();

        public Race(Track track, List<IParticipant> participants)
        {
            this.Track = track;
            this.Participants = participants;
            _positions = new Dictionary<Section, SectionData>();
            Timer timer = new Timer(interval);
            SetRaceStartPosition(Track, Participants);
            RandomizeEquipment();

            this.DriversChanged += DriversChanged;
            this.RaceFinished += RaceFinished;

            _timer = timer;
            _timer.Elapsed += OnTimedEvent;

            Console.Write("Race: " + Track.Name + " is begonnen!");
        }

        public void InitializeRoundCount()
        {
            _players = new Dictionary<string, int>();

            //Console.SetCursorPosition(0, 0);
            finishsection = GetSectionData(Track.Sections.Last());
            foreach (IParticipant participant in Participants)
            {
                _players.Add(participant.Name, 0);
            }
        }

        public void EventCleanUp()
        {
            DriversChanged = null;
            RaceFinished = null;

            //Console.Clear();
        }

        public void TimerStop()
        {
            _timer.Stop();
        }

        private void RoundCountUp(IParticipant participant, SectionData finishSectionData)
        {
            _players[participant.Name]++;

            if (DriverIsFinished(participant))
            {
                if (participant.Equals(finishSectionData.left))
                {
                    Remove_Driver_Left(finishSectionData);
                }
                else if (participant.Equals(finishSectionData.right))
                {
                    Remove_Driver_Right(finishSectionData);
                }
                AddToFinalScore(participant);
                if (FinishedFroggehs.Count() >= _players.Count)
                {
                    Data.competition.AddPoints(FinishedFroggehs);
                }
            }
        }

        private bool DriverIsFinished(IParticipant participant) => _players[participant.Name] >= laps;

        private bool CheckRaceFinished()
        {
            int i = 0;
            foreach (SectionData sectiondata in this._positions.Values)
            {
                if (sectiondata.left is null && sectiondata.right is null)
                {
                    i++;
                }
            }
            if (i == _positions.Count())
            {
                i = 0;
                return true;
            }
            else
            {
                return false;
            }
        }

        public void startTimer()
        {
            _timer.Start();
            InitializeRoundCount();
        }

        private void OnTimedEvent(Object sender, ElapsedEventArgs e)
        {
            MoveDrivers(e.SignalTime);

            if (CheckRaceFinished())
            {
                if (Data.competition.Tracks.Count() == 0)
                {
                    //Console.Clear();
                    //Console.WriteLine("No Races Left In Competition!");
                    this.TimerStop();
                    return;
                }
                Race temprace = new Race(Data.competition.Tracks.Peek(), Data.competition.Participants);

                RaceFinished?.Invoke(this, new RaceFinishedEventArgs(temprace));
            }
        }

        private void MoveDrivers(DateTime signalTime)
        {
            LinkedListNode<Section> positionSection = Track.Sections.Last;

            LinkedListNode<Section> nextPositionSection = positionSection.Next;

            while (positionSection != null)
            {
                if (nextPositionSection is null)
                {
                    nextPositionSection = Track.Sections.First;
                }

                if (!(GetSectionData(positionSection.Value).left is null))
                {
                    SaveSectionTimes(positionSection.Value, GetSectionData(positionSection.Value), "left");

                    CalculateDriverDistance(GetSectionData(positionSection.Value).left, GetSectionData(positionSection.Value), GetSectionData(nextPositionSection.Value));

                    //Console.WriteLine("we gaan nu: " + GetSectionData(positionSection.Value).left.Name.ToString() + " verplaatsen!");
                }

                if (!(GetSectionData(positionSection.Value).right is null))
                {
                    SaveSectionTimes(positionSection.Value, GetSectionData(positionSection.Value), "right");
                    CalculateDriverDistance(GetSectionData(positionSection.Value).right, GetSectionData(positionSection.Value), GetSectionData(nextPositionSection.Value));

                    //Console.WriteLine("we gaan nu: " + GetSectionData(positionSection.Value).right.Name.ToString() + " verplaatsen!");
                }

                nextPositionSection = positionSection;
                positionSection = positionSection.Previous;
            }
        }

        private void Remove_Driver_Left(SectionData remSectionL)
        {
            remSectionL.left = null;
            remSectionL.distanceLeft = 0;
            if (DriversChanged != null)
            {
                DriversChanged.Invoke(this, new DriversChangedEventArgs(this.Track));
            }
        }

        private void Remove_Driver_Right(SectionData remSectionR)
        {
            //Console.WriteLine(remSectionR.right.Name + " was set to null");

            remSectionR.right = null;
            remSectionR.distanceRight = 0;
            if (DriversChanged != null)
            {
                DriversChanged.Invoke(this, new DriversChangedEventArgs(this.Track));
            }
        }

        public void MoveDriverToNextSection(SectionData currentSectionData, SectionData nextsectionData, IParticipant participant)
        {
            if (currentSectionData.Equals(finishsection))
            {
                if (currentSectionData != null)
                {
                    RoundCountUp(participant, finishsection);
                }
            }

            if (!DriverIsFinished(participant))
            {
                if (participant.Equals(currentSectionData.left))
                {
                    if (nextsectionData.left is null)
                    {
                        nextsectionData.left = currentSectionData.left;
                        nextsectionData.distanceLeft = currentSectionData.distanceLeft - Section.SectionLength;
                    }
                    else if (nextsectionData.right is null)
                    {
                        nextsectionData.right = currentSectionData.left;
                        nextsectionData.distanceRight = (currentSectionData.distanceLeft - Section.SectionLength) - 5;
                    }

                    Remove_Driver_Left(currentSectionData);
                }
                else if (participant.Equals(currentSectionData.right))
                {
                    if (nextsectionData.left is null)
                    {
                        nextsectionData.left = currentSectionData.right;
                        nextsectionData.distanceLeft = (currentSectionData.distanceRight - Section.SectionLength) - 5;
                    }
                    else if (nextsectionData.right is null)
                    {
                        nextsectionData.right = currentSectionData.right;
                        nextsectionData.distanceRight = currentSectionData.distanceRight - Section.SectionLength;
                    }
                    Remove_Driver_Right(currentSectionData);
                }
            }
        }

        private void CalculateDriverDistance(IParticipant participant, SectionData thisSectionData, SectionData nextSectionData)
        {
            GetABreak(participant);
            if (participant == thisSectionData.left)
            {
                if (participant.equipment.IsBroken == true)
                {
                    thisSectionData.distanceLeft += 0;
                }
                else
                {
                    thisSectionData.distanceLeft += (participant.equipment.Performance * participant.equipment.Speed);
                    if (thisSectionData.distanceLeft >= Section.SectionLength)
                    {
                        IsGoTime(participant, thisSectionData, nextSectionData);
                    }
                }
            }
            else if (participant == thisSectionData.right)
            {
                if (participant.equipment.IsBroken == true)
                {
                    thisSectionData.distanceLeft += 0;
                    return;
                }
                else
                {
                    thisSectionData.distanceRight += (participant.equipment.Performance * participant.equipment.Speed);
                    if (thisSectionData.distanceRight >= Section.SectionLength)
                    {
                        IsGoTime(participant, thisSectionData, nextSectionData);
                    }
                }
            }
        }

        public void GetABreak(IParticipant participant)
        {
            _random = new Random();
            if (!participant.equipment.IsBroken)
            {
                int chance = 100 - participant.equipment.Quality;
                if (chance < 0)
                {
                    chance = 10;
                }
                if (_random.Next(0, 100) < chance)
                {
                    participant.equipment.IsBroken = true;
                    participant.equipment.Speed -= 1;
                    if (participant.equipment.Speed < 5)
                    {
                        participant.equipment.Speed = 5;
                    }
                    Data.competition.AddFroggehBreak(participant.Name);
                }
            }
            else
            {
                int chance = 20;
                if (_random.Next(0, 100) <= chance)
                {
                    participant.equipment.IsBroken = false;
                    participant.equipment.Quality += 1;
                }
            }

            if (DriversChanged != null)
            {
                DriversChanged.Invoke(this, new DriversChangedEventArgs(this.Track));
            }
        }

        private void IsGoTime(IParticipant driverToGo, SectionData currentSectionData, SectionData nextSectionData)
        {
            if (driverToGo.Equals(currentSectionData.left))
            {
                if (nextSectionData.left is null)
                {
                    MoveDriverToNextSection(currentSectionData, nextSectionData, driverToGo);
                }
                else if (nextSectionData.right is null)
                {
                    MoveDriverToNextSection(currentSectionData, nextSectionData, driverToGo);
                }
                else
                {
                    currentSectionData.distanceLeft = Section.SectionLength - 2;
                }
            }

            if (driverToGo.Equals(currentSectionData.right))
            {
                if (nextSectionData.left is null)
                {
                    MoveDriverToNextSection(currentSectionData, nextSectionData, driverToGo);
                }
                else if (nextSectionData.right is null)
                {
                    MoveDriverToNextSection(currentSectionData, nextSectionData, driverToGo);
                }
                else
                {
                    currentSectionData.distanceRight = Section.SectionLength - 2;
                }
            }
        }

        public SectionData GetSectionData(Section section)
        {
            if (!_positions.ContainsKey(section))
            {
                _positions.Add(section, new SectionData());
            }

            return _positions[section];
        }

        private void RandomizeEquipment()
        {
            if (EquipmentRandomized == false)
                foreach (IParticipant participant in Participants)
                {
                    _random = new Random();

                    participant.equipment.Performance = _random.Next(2, 5); // map: 1 - 5 // 2 - 5 = beter
                    participant.equipment.Quality = _random.Next(90, 100); // map: 0 - 99 // 90 99 for fairness
                    participant.equipment.Speed = _random.Next(5, 10); // map = 0 - 10 // 5 - 10 to save time and money
                }
            EquipmentRandomized = true;
        }

        public void SetRaceStartPosition(Track track, List<IParticipant> _participants)
        {
            List<Section> startGrids = new List<Section>();
            int iStart = 0;
            foreach (Section section in track.Sections)
            {
                if (section.SectionType.Equals(SectionTypes.StartGrid))
                {
                    startGrids.Add(section);

                    //Console.WriteLine(section.SectionType.ToString() + " was added");
                }
            }

            for (int i = 0; i < _participants.Count(); i++)
            {
                if (i > startGrids.Count * 2)
                {
                    //Console.WriteLine("niet genoeg StartGrids");
                    return;
                }
                if (i % 2 == 0)
                {
                    this.GetSectionData(startGrids[iStart]).left = Participants[i];
                }
                else
                {
                    //Console.WriteLine(i);
                    this.GetSectionData(startGrids[iStart]).right = Participants[i];
                }

                _positions[startGrids[iStart]] = GetSectionData(startGrids[iStart]);
                if (i % 2 == 1)
                {
                    iStart++;
                }
            }
        }

        public void SaveSectionTimes(Section section, SectionData sectionData, string side)
        {
            String name = "";
            switch (side)
            {
                case "left":
                    name = sectionData.left.Name;
                    break;

                case "right":
                    name = sectionData.right.Name;
                    break;

                case "default":
                    break;
            }

            Data.competition.SectionTimesToFrog(name, section);
        }

        public void AddToFinalScore(IParticipant participant)
        {
            FinishedFroggehs.Enqueue(participant);
        }
    }
}