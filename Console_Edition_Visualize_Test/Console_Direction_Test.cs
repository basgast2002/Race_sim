using Race_sim;

namespace Console_Edition_Visualize_Test
{
    public class Console_Direction_Test
    {
        [Test]
        public void RichtingTests()
        {
            int testint = 1;
            int testresult = Visualize.ChangeRichtingRight(testint);
            Assert.That(testresult, Is.EqualTo(2));
            testresult = Visualize.ChangeRichtingRight(testresult);
            Assert.That(testresult, Is.EqualTo(3));
            testresult = Visualize.ChangeRichtingRight(testresult);
            Assert.That(testresult, Is.EqualTo(4));
            testresult = Visualize.ChangeRichtingRight(testresult);
            Assert.That(testresult, Is.EqualTo(1));

            int testint2 = 1;
            int testresult2 = Visualize.ChangeRichtingLeft(testint2);
            Assert.That(testresult2, Is.EqualTo(4));
            testresult2 = Visualize.ChangeRichtingLeft(testresult2);
            Assert.That(testresult2, Is.EqualTo(3));
            testresult2 = Visualize.ChangeRichtingLeft(testresult2);
            Assert.That(testresult2, Is.EqualTo(2));
            testresult2 = Visualize.ChangeRichtingLeft(testresult2);
            Assert.That(testresult2, Is.EqualTo(1));
        }
    }
}