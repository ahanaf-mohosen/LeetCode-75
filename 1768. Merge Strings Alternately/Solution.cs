using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1768.Merge_Strings_Alternately
{
    public class Solution
    {
        public string MergeAlternately(string word1, string word2)
        {
            string temp = "";
            int length = Math.Max(word1.Length, word2.Length);
            for (int i = 0; i < length; i++)
            {
                if (i < word1.Length)
                    temp += word1[i];
                if( i < word2.Length)
                    temp += word2[i];
            }
            return temp;
        }
    }
}
