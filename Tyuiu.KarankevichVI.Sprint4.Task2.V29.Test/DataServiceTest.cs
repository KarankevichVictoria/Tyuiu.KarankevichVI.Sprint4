using Tyuiu.KarankevichVI.Sprint4.Task2.V29.Lib;

namespace Tyuiu.KarankevichVI.Sprint4.Task2.V29.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int[] numsArray = { 2, 5, 4, 3, 6, 7, 1, 8, 3, 5, 2 };
            int res = ds.Calculate(numsArray);
            int wait = 768;

            Assert.AreEqual(wait, res);
        }
    }
}