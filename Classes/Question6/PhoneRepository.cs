using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NET_7_Adv01.Classes.Question6
{
    internal class PhoneRepository : IRepository<Phone>
    {
        private readonly List<Phone> _phones = new();
        public void Add(Phone item) => _phones.Add(item);
        public List<Phone> GetAll() => _phones;
        public Phone? GetById(int id) => _phones.Find(p => p.Id == id);

        public void Remove(Phone item)
        {
            Phone? phone = GetById(item.Id);
            if (phone != null)
            {
                _phones.Remove(phone);
            }
        }
    }
}
