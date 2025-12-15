using Model;

namespace ModelToTheTest
{
    public class FrogRacerTests
    {
        [Test]
        public void FrogFactoryTest()
        {
            int quality = 1;
            int performance = 10;
            int speed = 100;
            bool isBroken = false;
            Car testCar = new Car(quality, performance, speed, isBroken);

            Assert.That(testCar.Quality, Is.EqualTo(quality));
            Assert.That(testCar.Performance, Is.EqualTo(performance));
            Assert.That(testCar.Speed, Is.EqualTo(speed));
            Assert.That(testCar.IsBroken, Is.EqualTo(isBroken));
        }

        [Test]
        public void Driver_Is_Alive()
        {
            string name = "testsubject-1";
            TeamColors teamColor = TeamColors.Yellow;
            Car newcar = new Car(1, 10, 100, false);

            Driver driver = new Driver(name, teamColor, newcar);

            Assert.That(driver.Name, Is.EqualTo(name));
            Assert.That(driver.teamColors, Is.EqualTo(teamColor));
            Assert.That(driver.equipment, Is.EqualTo(newcar));
        }
    }
}