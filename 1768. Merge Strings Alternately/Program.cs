using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1768.Merge_Strings_Alternately
{
    public class Program
    {
        static void Main(string[] args)
        {
            Solution solution = new Solution();
            string marge = solution.MergeAlternately("abcd", "pq");
            Console.WriteLine(marge);
        }
    }
}
