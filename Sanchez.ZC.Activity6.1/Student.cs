using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanchez.ZC.Activity6._1
{
    internal class Student : Person
    {
        public string StudentID { get; set; }
        public string GradeLevel { get; set; }

        public void DisplayInfo()
        {
            base.DisplayInfo();

            Console.WriteLine($"Student: {StudentID}");
            Console.WriteLine($"Grade Level: {GradeLevel}");
        }
    }

}
