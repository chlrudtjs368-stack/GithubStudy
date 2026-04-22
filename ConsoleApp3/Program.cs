using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        { }
        public class Solution
        {
            public string solution(string my_string, int s, int e)
            {
                string left = my_string.Substring(0, s);
                string mid = my_string.Substring(s, e - s + 1);
                string right = my_string.Substring(e + 1);

                char[] arr = mid.ToCharArray();
                Array.Reverse(arr);
                string reversedMid = new string(arr);

                return left + reversedMid + right;
            }

        }



    }
    }
