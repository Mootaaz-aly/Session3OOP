using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session3OOP
{
    internal class HiringDate
    {
        
        public int Day {  get; set; }
        public int Month { get; set; }
        public int Year { get; set; }

        public HiringDate()
        {
                Day = Month = Year = default(int);
        }
        
        public HiringDate(int day, int month, int year)
        {
            Day = day;
            Month = month;
            Year = year;
        }

        public override string ToString()
        {
            return $"{Day}/{Month}/{Year}";
        }

    }
}
