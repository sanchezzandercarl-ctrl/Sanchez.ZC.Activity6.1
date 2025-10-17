using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanchez.ZC.Activity6._1
{
    internal class HighSchoolStudent : Student
    {
        public string SchoolName { get; set; }
    }

    public void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"School Name; {SchoolName}");

        }
    }
}
