
using EfProject.Model;
using EfProject.SqlServer;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ICountries = EfProject.Model.ICountries;
namespace EfProject.SqlServer
{
    internal class SqlServerStorage : ICountries
    {
        private readonly ApplicationDbContext _db;
        public SqlServerStorage(ApplicationDbContext db)
        {
            _db = db;
        }
        public List<Country> ListAll()
        {
            return _db.Countries.ToList();
        }
        public Country ? SelectById(int id)
        {
            return _db.Countries.FirstOrDefault(country => country.Id == id);
        }
        public void Insert(Country country)
        {
            _db.Countries.Add(country);
        }
        public void deleteById(int id)
        {
            Country? deleted = _db.Countries.FirstOrDefault(country => country.Id == id);
            if(deleted == null)
            {
                return;
            }
            _db.Countries.Remove(deleted);
            _db.SaveChanges();
        }
        public void Update(Country country)
        {
            Country ? updated=_db.Countries.FirstOrDefault(country => country.Id == country.Id);
            if(updated == null)
            {
                _db.Countries.Add(country);
            }
            updated.ShortName = country.ShortName;
            updated.LongName = country.LongName;
            updated.Alpha2Code = country.Alpha2Code;
            updated.Alpha3Code = country.Alpha3Code;
            updated.NumericCode = country.NumericCode;
            updated.Population = country.Population;
            updated.Area = country.Area;
            _db.SaveChanges();
        }
        public void Dispose()
        {
            _db.Dispose();
        }
       
    }
}
