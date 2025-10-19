using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EfProject.Model
{
    public class Country
    {
        public Country() { }
        public int Id { get; set; }
        public string ShortName { get; set; }
        public string LongName { get; set; }
        public string Alpha2Code { get; set; }
        public string Alpha3Code { get; set; }
        public string NumericCode { get; set; }
        public long Population { get; set; }
        public long Area { get; set; }

        public override string ToString()
        {
            return $"{Id}-{ShortName}-{LongName}-{Alpha2Code}-{Alpha3Code}-{NumericCode}-{Population}-{Area}";
        }

    }
}
