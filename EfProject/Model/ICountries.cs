using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EfProject.Model
{
    internal interface ICountries : IDisposable
    {
        List<Country> ListAll();
        Country? SelectById(int id);
        void Insert(Country country);
        void deleteById(int id);
        void Update(Country country);
    }
}


