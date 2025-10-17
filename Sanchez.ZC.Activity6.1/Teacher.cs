using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sanchez.ZC.Activity6._1
{
    internal class Teacher : Person
    {
        public string TeacherID { get; set; }
        public string Subject {  get; set; }

        public void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"TeacherID: {TeacherID}");
            Console.WriteLine($"Subject: {Subject}");
        }
    }
}
