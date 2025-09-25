using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Advanc1
{
    public class Range <T> where T : IComparable<T>
    {
        public T min { get; set; }
        public T max { get; set; }

        public Range(T min, T max)
        {
           if(min.CompareTo(max)>0)
            {
                throw new ArgumentException("min should be less than or equal to max");
            }
            this.min = min;
            this.max = max;
        }

        public static bool isinRange(T value, Range<T> range)
        {
            if (value is not null)
            {
                if (value.CompareTo(range.min)>=0 && value.CompareTo(range.max)<=0)
                {
                    return true;
                }
                else
                {
                    return false;
                }

            }
            return false;
        }


        public static T ranrglength()
        {
            dynamic length = default(T);
            if (length is int)
            {
                length = (int)(dynamic)length + 1;
            }
            else if (length is double)
            {
                length = (double)(dynamic)length + 1.0;
            }
            else if (length is float)
            {
                length = (float)(dynamic)length + 1.0f;
            }
            else if (length is long)
            {
                length = (long)(dynamic)length + 1L;
            }
            else
            {
                throw new NotSupportedException("Type not supported for range length calculation.");
            }
            return length;



        }

    }
}
