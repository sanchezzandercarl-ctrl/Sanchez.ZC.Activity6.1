using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanchez.ZC.Activity6._1
{
    internal class CollegeStudent : Teacher
    {
        public string UniversyName { get; set; }

        public void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"University Name: {UniversyName}");

        }
    }
}
