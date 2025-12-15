using Model;

namespace DataContextTests
{
    [TestFixture]
    public class BreakTests
    {
        private List<IData> _list;

        [SetUp]
        public void Setup()
        {
            _list = new List<IData>();
        }

        [Test]
        public void SumTimesBreaks()
        {
            double time = 0.5;
            string name = "BOAH";
            var firstBrokenTime = new FroggehGotBreaks() { Name = name, Time = time };
            var secondBrokenTime = new FroggehGotBreaks() { Name = name, Time = time * 2 };
            var thirdBrokenTime = new FroggehGotBreaks() { Name = name, Time = time * 3 };

            double expectedTime = 3;

            firstBrokenTime.Add(_list);
            secondBrokenTime.Add(_list);
            thirdBrokenTime.Add(_list);

            double timeActual = _list.Cast<FroggehGotBreaks>().First().Time;
            Assert.That(timeActual, Is.EqualTo(expectedTime));
        }

        [Test]
        public void testmultipleparticipantsadded()
        {
            double time = 0.5;
            var firstBrokenTime = new FroggehGotBreaks() { Name = "a", Time = time };
            var secondBrokenTime = new FroggehGotBreaks() { Name = "b", Time = time * 3 };
            var thirdBrokenTime = new FroggehGotBreaks() { Name = "c", Time = time * 5 };

            firstBrokenTime.Add(_list);
            secondBrokenTime.Add(_list);
            thirdBrokenTime.Add(_list);

            double firstTime = _list.Cast<FroggehGotBreaks>().First().Time;
            double secondTime = _list.Cast<FroggehGotBreaks>().ElementAt(1).Time;
            double thirdTime = _list.Cast<FroggehGotBreaks>().Last().Time;

            Assert.That(firstTime, Is.EqualTo(time));
            Assert.That(secondTime, Is.EqualTo(time * 3));
            Assert.That(thirdTime, Is.EqualTo(time * 5));
        }

        /*
        [Test]
        public void BrokenRandomness()
        {
            for (int i = 0; i < 1000; i++)
            {
            }
        }
        */
    }
}