using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Controller;

namespace ControllerTest
{
    [TestFixture]
    public class Data_Initialize_Tests
    {
        [Test]
        public void Initialize_Contains_Something()
        {
            Data.Initialize();
            Assert.IsTrue(Data.competition.Participants.Count > 0);
            Assert.IsTrue(Data.competition.Tracks.Count > 0);
        }
    }
}
