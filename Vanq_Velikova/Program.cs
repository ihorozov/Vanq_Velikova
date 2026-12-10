namespace Vanq_Velikova
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("n= ");
            int n = int.Parse(Console.ReadLine());

            int countp1 = 0;
            int countp2 = 0;
            int countp3 = 0;
            int countp4 = 0;
            int countp5 = 0;

            for (int i = 0; i < n; i++)
            {
                int num = int.Parse(Console.ReadLine());

                if (num < 200)
                {
                    countp1++;
                }
                else if (num <= 399)
                {
                    countp2++;
                }
                else if (num <= 599)
                {
                    countp3++;
                }
                else if (num <= 799)
                {
                    countp4++;
                }
                else if (num <= 1000)
                {
                    countp5++;
                }
            }

            double p1 = (double)countp1 / n * 100;
            double p2 = (double)countp2 / n * 100;
            double p3 = (double)countp3 / n * 100;
            double p4 = (double)countp4 / n * 100;
            double p5 = (double)countp5 / n * 100;

            Console.WriteLine($"{p1:f2}");
            Console.WriteLine($"{p2:f2}");
            Console.WriteLine($"{p3:f2}");
            Console.WriteLine($"{p4:f2}");
            Console.WriteLine($"{p5:f2}");
            Console.WriteLine("Git umrfghjhgfgi");
        }
    }
}
