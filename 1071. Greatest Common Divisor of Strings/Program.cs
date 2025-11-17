using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1071.Greatest_Common_Divisor_of_Strings
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();

            Console.WriteLine(solution.GcdOfStrings("ABCABC", "ABC")); 
            Console.WriteLine(solution.GcdOfStrings("ABABAB", "ABAB"));
            Console.WriteLine(solution.GcdOfStrings("LEET", "CODE"));
        }
    }
}
