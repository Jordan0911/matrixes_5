namespace matrixes_5
{
    internal class Program
    {
        static int[,]Rook_sum(int[,] matrix)
        { int sum=0;
            int[,] result = new int[matrix.GetLength(0), matrix.GetLength(1)];
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int s= 0; s < matrix.GetLength(1); s++)
                {
                    for (int j = 0;j < matrix.GetLength(0); j++)
                    {
                        for (int t = 0; t < matrix.GetLength(1); t++)
                        {
                            if(j!=i||t!=s)
                            {
                                sum += matrix[j,t];
                            }
                        }
                    }
                    result[i,s] = sum;
                    sum = 0;
                }
            }
            return result;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
