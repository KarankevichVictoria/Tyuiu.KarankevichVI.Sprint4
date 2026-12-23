using Tyuiu.KarankevichVI.Sprint4.Task5.V2.Lib;

namespace Tyuiu.KarankevichVI.Sprint4.Task5.V2.Test
{
    [TestClass]
    public class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();

            int[,] mas2 = new int[5, 5] { { -7, 2, 0, 5, -3 },
                                          { 4, -1, 5, -2, 2 },
                                          { 3, 2, -4, 0, 4 },
                                          { -3, 1, 4, 5, -4 },
                                          { 2, 4, 0, 4, 2 } };

            int res = ds.Calculate(mas2);
            int wait = 7;

            Assert.AreEqual(wait, res);
        }
    }
}