using System;
using System.Collections.Generic;
using System.Text;

namespace Musafir_MS_DOTNET_Test
{
    public class Task4
    {
        public static void Main(string[] args)
        {
            int A = 20;
            int B = 10;

            string result = Comparison.CompareVariables(A, B);
            Console.WriteLine(result);
        }
    }


    public class Comparison
    {
        public static string CompareVariables(int A, int B)
        {
            int sign = Math.Sign(A - B);

            return sign switch
            {
                1 => "A is greater",
                -1 => "B is greater",
                _ => "A and B are equal"
            };
        }
    }
}
