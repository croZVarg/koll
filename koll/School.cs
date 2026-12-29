using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    public class School
    {
        public string Name { get; set; }
        public List<Student> listStudents { get; set; }

        public School(string name)
        {
            Name = name;
            listStudents = new List<Student>();
        }

        public void Add(Student st)
        {
            listStudents.Add(st);
        }

        public override string ToString()
        {
            return Name;
        }
    }
}