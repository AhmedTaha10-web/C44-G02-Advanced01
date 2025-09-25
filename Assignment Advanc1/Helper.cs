using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Advanc1
{
    public  class Helper
    {
        public static void RArraylist(ArrayList arrayList)
        {
            int lift = 0;
            int right = arrayList.Count - 1;
            while (lift < right)
            {
                var temp = arrayList[lift];
                arrayList[lift] = arrayList[right];
                arrayList[right] = temp;
                lift++;
                right--;
            }
        }

        public static List<int> Rlist<T>(List<int> numbers)
        {
             List<int> evennumber = new List<int>();

            if (numbers is not null)
            {
               foreach (int number in numbers)
                    if (number % 2 == 0)
                    {
                        evennumber.Add(number);
                    }
                
            }
            return evennumber;



        }

        public static int Firstindex(string input)
        {
            Dictionary<char, int> charCount = new Dictionary<char, int>();
            foreach (char c in input)
            {
                if (charCount.ContainsKey(c))
                {
                    charCount[c]++;
                }
                else
                {
                    charCount[c] = 1;
                }
            }
            for (int i = 0; i < input.Length; i++)
            {
                if (charCount[input[i]] == 1)
                {
                    return i;
                }
            }
            return -1;
        }

    }
}
