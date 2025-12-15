using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Controller;
using Model;

namespace ControllerTest
{
    
    public class Race_Move_Tests
    {

        private Track testTrack;
       
        
        private Driver jan;
        private Driver han;
        private Race race;
        
        [SetUp]
        public void SetUp()
        {
            
             SectionTypes[] sections =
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
             testTrack = new Track("testTrack", sections);
               jan = new Driver("jan", TeamColors.Red, new Car(0, 0, 0, false));
               han = new Driver("han", TeamColors.Red, new Car(1, 2, 3, false));
              race = new Race(testTrack, new List<IParticipant>() { jan, han });
            race._players.Add(jan.Name, 0);
            race._players.Add(han.Name, 0);
        }

        [Test] 
        public void Race_Move_To_Next() 
        {
            race.SetRaceStartPosition(race.Track, race.Participants);
            race.MoveDriverToNextSection(race.GetSectionData(race.Track.Sections.ElementAt(0)), race.GetSectionData(race.Track.Sections.ElementAt(1)), race.Participants.ElementAt(0));
            Assert.That(race._positions.ElementAt(1).Value.left, Is.EqualTo(jan));

            race.MoveDriverToNextSection(race.GetSectionData(race.Track.Sections.ElementAt(0)), race.GetSectionData(race.Track.Sections.ElementAt(1)), race.Participants.ElementAt(1));
            Assert.That(race._positions.ElementAt(1).Value.right, Is.EqualTo(han));

            
            
            
            race.MoveDriverToNextSection(race.GetSectionData(race.Track.Sections.ElementAt(1)), race.GetSectionData(race.Track.Sections.ElementAt(2)), race.Participants.ElementAt(1));
            Assert.That(race._positions.ElementAt(1).Value.left, Is.Not.EqualTo(han));

            race.MoveDriverToNextSection(race.GetSectionData(race.Track.Sections.ElementAt(1)), race.GetSectionData(race.Track.Sections.ElementAt(2)), race.Participants.ElementAt(0));
            Assert.That(race._positions.ElementAt(1).Value.right, Is.Not.EqualTo(jan));
        }
        [Test]
        public void StopCalculatingWhenBrokenTest()
        {
            race.SetRaceStartPosition(race.Track, race.Participants);
            race.MoveDriverToNextSection(race.GetSectionData(race.Track.Sections.ElementAt(0)), race.GetSectionData(race.Track.Sections.ElementAt(1)), race.Participants.ElementAt(0));
            Assert.That(race._positions.ElementAt(1).Value.left, Is.EqualTo(jan));

            race.MoveDriverToNextSection(race.GetSectionData(race.Track.Sections.ElementAt(0)), race.GetSectionData(race.Track.Sections.ElementAt(1)), race.Participants.ElementAt(1));
            Assert.That(race._positions.ElementAt(1).Value.right, Is.EqualTo(han));




            race.MoveDriverToNextSection(race.GetSectionData(race.Track.Sections.ElementAt(1)), race.GetSectionData(race.Track.Sections.ElementAt(2)), race.Participants.ElementAt(1));
            Assert.That(race._positions.ElementAt(1).Value.left, Is.Not.EqualTo(han));

            race.MoveDriverToNextSection(race.GetSectionData(race.Track.Sections.ElementAt(1)), race.GetSectionData(race.Track.Sections.ElementAt(2)), race.Participants.ElementAt(0));
            Assert.That(race._positions.ElementAt(1).Value.right, Is.Not.EqualTo(jan));
        }

    }
}
