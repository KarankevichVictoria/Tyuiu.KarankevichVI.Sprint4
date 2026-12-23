using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.KarankevichVI.Sprint4.Task3.V18.Lib
{
    public class DataService : ISprint4Task3V18
    {
        public int Calculate(int[,] array)
        {
            int rows = array.GetUpperBound(0) + 1;
            int columns = array.Length / rows;

            int max = 0;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    if (i == rows - 1 && array[i, j] > max)
                    {
                        max = array[i, j];
                    }
                }
            }
            return max;
        }
    }
}