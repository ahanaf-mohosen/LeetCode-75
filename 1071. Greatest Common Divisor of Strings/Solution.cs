using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1071.Greatest_Common_Divisor_of_Strings
{
    public class Solution
    {
        public string GcdOfStrings(string str1, string str2)
        {
            if (str1 == "") 
            { 
                return str2; 
            }
            if (str2 == "")
            {
                return str1;
            }

            if (str1.Length < str2.Length)
            {
                return GcdOfStrings(str2, str1);
            }
            if(str1.StartsWith(str2))
            {
                return GcdOfStrings(str1.Substring(str2.Length), str2);
            }
            else
            {
                return "";
            }
        }
    }
}
