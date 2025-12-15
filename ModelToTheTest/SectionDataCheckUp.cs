using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model;

namespace ModelToTheTest
{
    public class SectionDataCheckUp
    {
        private Driver _driver;
        private Driver _driver2;
        [SetUp]
        public void SetUp()
        {
            Car testCar = new Car(1, 10, 100, false);
            _driver = new Driver("testsubject-",TeamColors.Green ,testCar );
            _driver2 = new Driver("testsubject-2",TeamColors.Blue ,testCar );
        }

        [Test]
        public void DistanceL_PrecenseL()
        {
            SectionData sectionData = new SectionData();
            int testDistance = Section.SectionLength - 1;
            sectionData.left = _driver;
            sectionData.distanceLeft = testDistance;

            Assert.AreEqual(_driver, sectionData.left);
            Assert.AreEqual(testDistance, sectionData.distanceLeft);
        }
        [Test]
        public void DistanceR_PrecenseR()
        {
            SectionData sectionData = new SectionData();
            int testDistance = Section.SectionLength - 1;
            sectionData.right = _driver;
            sectionData.distanceRight = testDistance;

            Assert.AreEqual(_driver, sectionData.right);
            Assert.AreEqual(testDistance, sectionData.distanceRight);
        }
        [Test]
        public void Check_SectionData_Storage()
        {
            int leftDistance = 100;
            int rightDistance = 200;
            SectionData sectionData = new SectionData();
            sectionData.left = _driver;
            sectionData.right = _driver2;
            sectionData.distanceLeft = leftDistance;
            sectionData.distanceRight = rightDistance;
            
            Assert.AreEqual(_driver, sectionData.left);
            Assert.AreEqual(_driver2, sectionData.right);
            Assert.AreEqual(leftDistance, sectionData.distanceLeft);
            Assert.AreEqual(rightDistance, sectionData.distanceRight);
        }
    }
}