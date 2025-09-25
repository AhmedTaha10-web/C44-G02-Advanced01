using System.Collections;

namespace Assignment_Advanc1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayList arrayList = new ArrayList(10) { 1, 2, 3, 4, 5, 6 };

            arrayList.Reverse();

            List<int> numbers = new List<int>() { 1, 2, 3, 4, 5, 6 };
            List<int> ints = Helper.Rlist<int>(numbers); // Specify the type argument explicitly
            Console.WriteLine( ints); // Use string.Join to display list contents

            string input = "swathii";
            Console.WriteLine(Helper.Firstindex(input));

            Fixedsizelist<int> fixedsizelist = new Fixedsizelist<int>(3);
            fixedsizelist.Add(1);
            fixedsizelist.Add(2);
            fixedsizelist.Add(3);
            Helper.RArraylist(arrayList);
            //foreach (int item in arrayList)  
            //{  
            //    Console.WriteLine(item);  
            //}  
        }
    }
}
