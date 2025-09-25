using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_Advanc1
{
    internal class Fixedsizelist<T> : IEnumerable<T>
    {
        
        public List<T> size { get; set; }
        public int capacity { get; set; }
        public Fixedsizelist(int capacity) 
        {
           capacity = capacity;
              size = new List<T>(capacity);

        }

        public void Add(T item)
        {
            if (size.Count < capacity)
            {
                size.Add(item);
            }
            else
            {
                throw new InvalidOperationException("List has reached its fixed size capacity.");
            }

            
        }

        public T getindex(int index)
        {
            if (index < 0 || index >= size.Count)
            {
                throw new ArgumentOutOfRangeException("Index is out of range.");
            }
            return size[index];
        }

        public IEnumerator<T> GetEnumerator()
        {
           return size.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();

        }
    }
}
