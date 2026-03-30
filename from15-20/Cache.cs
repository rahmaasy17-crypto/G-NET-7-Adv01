using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.from15_20
{    //Q20: Complete Exercise - Create a generic Cache<TKey, TValue>with Add, Get, Remove, Contains, and expiration support.
    class Cache<TKey, TValue>
    {
        private List<(TKey key, TValue value, DateTime expiry)> data = new List<(TKey, TValue, DateTime)>();
        public void Add(TKey key, TValue value, int seconds)
        {
            data.Add((key, value, DateTime.Now.AddSeconds(seconds)));
        }

        public TValue Get(TKey key)
        {
            foreach (var item in data)//LOOP
            {
                if (item.key.Equals(key)) // CKEAK IF EXIST
                {
                    if (DateTime.Now < item.expiry)// CKEAK IF NOT expired
                        return item.value;
                    else
                    {
                        data.Remove(item); // expired
                        break;
                    }
                }
            }

            return default;
        }

     
        public bool Contains(TKey key)
        {
            foreach (var item in data)
            {
                if (item.key.Equals(key))
                    return DateTime.Now < item.expiry;
            }

            return false;
        }

        public void Remove(TKey key)
        {
            data.RemoveAll(x => x.key.Equals(key));
        }
    }
}
