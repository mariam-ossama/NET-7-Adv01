using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NET_7_Adv01.Classes.Question20
{
    class Cache<TKey, TValue>
    {
        private List<CacheItem<TKey, TValue>> _items = new List<CacheItem<TKey, TValue>>();

        public void Add(TKey key, TValue value, int seconds)
        {
            _items.RemoveAll(x => EqualityComparer<TKey>.Default.Equals(x.Key, key));

            _items.Add(new CacheItem<TKey, TValue>
            {
                Key = key,
                Value = value,
                Expiration = DateTime.Now.AddSeconds(seconds)
            });
        }

        public TValue Get(TKey key)
        {
            var item = _items.Find(x => EqualityComparer<TKey>.Default.Equals(x.Key, key));

            if (item == null)
                return default;

            if (DateTime.Now > item.Expiration)
            {
                _items.Remove(item);
                return default;
            }

            return item.Value;
        }

        public bool Contains(TKey key)
        {
            var item = _items.Find(x => EqualityComparer<TKey>.Default.Equals(x.Key, key));
            return item != null && DateTime.Now <= item.Expiration;
        }

        public void Remove(TKey key)
        {
            _items.RemoveAll(x => EqualityComparer<TKey>.Default.Equals(x.Key, key));
        }
        //public void PrintAll()
        //{
        //    foreach (var item in _items)
        //    {
        //        Console.WriteLine($"{item.Key} -> {item.Value}, expires at {item.Expiration}");
        //    }
        //}
    }
}
