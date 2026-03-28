using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NET_7_Adv01.Classes.Question2
{
    internal class Container<T>
    {
        public List<T> _items { get; set; }

        public Container(int size)
        {
            _items = new List<T>(size);
        }
        public void Add(T item)
        {
            if (_items == null)
            {
                _items = new List<T>();
            }
            _items.Add(item);
        }
        // get specific
       public T GetItem(int index)
        {
            if (_items == null || index < 0 || index >= _items.Count)
            {
                throw new IndexOutOfRangeException("Index is out of range.");
            }
            return _items[index];
        }
        // get all
        public List<T> GetAll()
        {
            if (_items == null)
            {
                return new List<T>();
            }
            return _items.ToList();
        }
        public override string ToString()
        {
            if (_items == null || _items.Count == 0)
            {
                return "Container is empty.";
            }

            return string.Join(", ", _items.Select(item => item?.ToString()));
        }
    }
}
