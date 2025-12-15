using Model;
using Race_sim;

namespace Console_Edition_Visualize_Test
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
        }

        [Test]
        public void ReplaceStrings_Test()
        {
            Car testcar = new Car(1, 10, 100, false);
            Driver driver1 = new Driver("Jantje", TeamColors.Red, testcar);

            Car testcar2 = new Car(2, 20, 200, false);
            Driver driver2 = new Driver("Henk", TeamColors.Yellow, testcar2);

            string[] test_track = { " L  R " };
            test_track = Visualize.ReplacepPlaceholders(test_track, driver1, driver2);

            Assert.That(test_track[0], Is.EqualTo("-J--H-"));

            string[] testR = { " R  L " };
            testR = test_track = Visualize.ReplacepPlaceholders(testR, driver1, driver2);
            Assert.That(testR[0], Is.EqualTo("-H--J-"));

            testR[0] = " R  L ";
            testR = test_track = Visualize.ReplacepPlaceholders(testR, driver1, null);
            Assert.That(testR[0], Is.EqualTo("   -J-"));

            testR[0] = " R  L ";
            testR = test_track = Visualize.ReplacepPlaceholders(testR, null, driver2);
            Assert.That(testR[0], Is.EqualTo("-H-   "));

            testR[0] = " R  L ";
            driver1.equipment.IsBroken = true;
            driver2.equipment.IsBroken = true;
            testR = test_track = Visualize.ReplacepPlaceholders(testR, driver1, driver2);
            Assert.That(testR[0], Is.EqualTo("XHXXJX"));
        }
    }
}