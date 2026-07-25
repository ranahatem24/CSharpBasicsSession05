using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpBasicsSession05.EnumExamples
{
    internal class Student
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public Gender StudentGender { get; set; }
        public Grade StudentGrade { get; set; }
    }
}
