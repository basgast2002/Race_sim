using Controller;
using Model;

namespace ControllerTest
{
    [TestFixture]
    public class Data_CurrentRace_NextRace_Tests
    {
        private Competition _competition;

        [SetUp]
        public void SetUp()
        {
            _competition = new Competition();
            SectionTypes[] sections1 =
            {
                SectionTypes.StartGrid,
                SectionTypes.RightCorner,
                SectionTypes.RightCorner,
                SectionTypes.Finish,
                SectionTypes.RightCorner,
                SectionTypes.RightCorner
            };
            Track testTrack1 = new Track("testTrack1", sections1);

            SectionTypes[] sections2 =
            {
                SectionTypes.StartGrid,
                SectionTypes.LeftCorner,
                SectionTypes.Straight,
                SectionTypes.LeftCorner,
                SectionTypes.Finish,
                SectionTypes.LeftCorner,
                SectionTypes.Straight,
                SectionTypes.LeftCorner
            };
            Track testTrack2 = new Track("testTrack2", sections2);
            _competition.Tracks.Enqueue(testTrack1);
            _competition.Tracks.Enqueue(testTrack2);
            Car car1 = new Car(1, 10, 100, false);
            Driver driver1 = new Driver("testdriver1", TeamColors.Blue, car1);

            Car car2 = new Car(2, 20, 200, false);
            Driver driver2 = new Driver("testdriver2", TeamColors.Red, car2);
            _competition.Participants.Add(driver1);
            _competition.Participants.Add(driver2);
        }

        [Test]
        public void NextRace_TwoTracks_CurrentTrack()
        {
            SectionTypes[] sections1 =
            {
                SectionTypes.StartGrid,
                SectionTypes.RightCorner,
                SectionTypes.RightCorner,
                SectionTypes.LeftCorner,
                SectionTypes.Finish,
                SectionTypes.LeftCorner,
                SectionTypes.RightCorner,
                SectionTypes.RightCorner
            };
            Track testTrack1 = new Track("testTrack1", sections1);
            _competition.AddTrack(testTrack1);
            Track currentTrack = _competition.NextTrack();
            Assert.That(currentTrack.Name, Is.EqualTo(testTrack1.Name));
        }

        [Test]
        public void NextRace_TwoTracks_NextTrack()
        {
            SectionTypes[] sections2 =
            {
                SectionTypes.StartGrid,
                SectionTypes.LeftCorner,
                SectionTypes.Straight,
                SectionTypes.LeftCorner,
                SectionTypes.Finish,
                SectionTypes.LeftCorner,
                SectionTypes.Straight,
                SectionTypes.LeftCorner
            };
            Track testTrack2 = new Track("testTrack2", sections2);
            _competition.AddTrack(testTrack2);
            _competition.NextTrack();
            Track currentTrack = _competition.NextTrack();
            Assert.That(currentTrack.Name, Is.EqualTo(testTrack2.Name));

            // for (int i = 0; i < currentTrack.Sections.Count; i++)
            // {
            //     Assert.That(currentTrack.Sections.ElementAt(i), Is.EqualTo(testTrack2.Sections.ElementAt(i)));
            // }
        }

        [Test]
        public void NextRace_TwoTracks_NextTrackToNull()
        {
            _competition.NextTrack();
            _competition.NextTrack();
            Track currentTrack = _competition.NextTrack();
            Assert.IsNull(currentTrack);
        }

        [Test]
        public void InitializeStartPositions_ParticipantsOnStartGrid()
        {
            SectionTypes[] sections2 =
            {
                SectionTypes.StartGrid,
                SectionTypes.LeftCorner,
                SectionTypes.Straight,
                SectionTypes.LeftCorner,
                SectionTypes.Finish,
                SectionTypes.LeftCorner,
                SectionTypes.Straight,
                SectionTypes.LeftCorner
            };
            Track testTrack2 = new Track("testTrack2", sections2);
            Race race = new Race(testTrack2, new List<IParticipant>() {new Driver("jan", TeamColors.Red, new Car(0, 0, 0, false)), new Driver("han", TeamColors.Red, new Car(0,0,0, false)
            )});
            int count = 0;
            foreach (Section section in race.Track.Sections)
            {
                SectionData sectionData = race.GetSectionData(section);

                if (section.SectionType == SectionTypes.StartGrid && sectionData.right != null)
                {
                    count++;
                }
                if (section.SectionType == SectionTypes.StartGrid && sectionData.left != null)
                {
                    count++;
                }
            }

            Assert.That(race.Participants.Count, Is.EqualTo(count));
        }
    }
}