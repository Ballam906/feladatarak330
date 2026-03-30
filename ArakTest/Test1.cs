using ArakCLI;

namespace ArakTest
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        [DataRow(2000,4000,2000)]
        [DataRow(2000,1000,-1000)]
        [DataRow(2000,2000,0)]
        public void TestMethod1(int januar, int december, int szamitott)
        {
            Arak ar1 = new Arak(december, januar, "0101", "ar1");
            Assert.AreEqual(ar1.Valtozas(), szamitott);
        }
    }
}
