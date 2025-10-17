using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanchez.ZC.Activity6._1
{
    internal class Person
    {
        public string FirstName { get; set; }    
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; }
        public DateTime BirthDay { get; set; }

        public void DisplayInfo()
        {
            Console.WriteLine($"Name: {FirstName} {MiddleName} {LastName}");
            Console.WriteLine($"Address: {Address}");
            Console.WriteLine($"BirthDay: YYYY-MM-DD {BirthDay}");
        }
    }
}
