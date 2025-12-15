using Model;

namespace ControllerTest
{
    [TestFixture]
    internal class Model_Competition_NextTrackShould
    {
        private Competition _competition;

        [SetUp]
        public void SetUp()
        {
            this._competition = new Competition();
        }

        [Test]
        public void NextTrack_EmptyQueue_ReturnNull()
        {
            Track result = _competition.NextTrack();
            Assert.IsNull(result);
        }

        [Test]
        public void NextTrack_OneInQueue_ReturnTrack()
        {
            Track _track = new Track("Test Queue", new SectionTypes[] { SectionTypes.Straight });
            _competition.AddTrack(_track);
            Track result = _competition.NextTrack();
            Assert.That(result, Is.EqualTo(_track));
        }

        [Test]
        public void NextTrack_OneInQueue_RemoveTrackFromQueue()
        {
            Competition _competition = new Competition();
            Track _track = new Track("Test Queue", new SectionTypes[] { SectionTypes.Straight });
            _competition.AddTrack(_track);
            Track result = _competition.NextTrack();
            result = _competition.NextTrack();
            Assert.IsTrue(result == null);
        }

        [Test]
        public void NextTrack_TwoInQueue_ReturnNextTrack()
        {
            Competition _competition = new Competition();
            Track _track = new Track("Test Queue1", new SectionTypes[] { SectionTypes.Straight });
            _competition.AddTrack(_track);
            Track _track2 = new Track("Test Queue2", new SectionTypes[] { SectionTypes.Straight });
            _competition.AddTrack(_track2);
            Track result = _competition.NextTrack();
            result = _competition.NextTrack();
            Assert.IsTrue(result != _track);
            Assert.IsTrue(result == _track2);
        }
    }
}