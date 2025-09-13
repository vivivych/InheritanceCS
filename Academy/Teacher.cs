using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Academy
{
    class Teacher : Human
    {
        public string Subject { get; set; }
        public int Experience { get; set; }

        public Teacher(string lastName, string firstName, int age, string subject, int experience)
            : base(lastName, firstName, age)
        {
            Subject = subject;
            Experience = experience;
            Console.WriteLine($"TConstructor:\t{GetHashCode().ToString("X")}");
        }
        ~Teacher()
        {
            Console.WriteLine($"TDestructor:\t{GetHashCode().ToString("X")}");
        }
        public override string ToString()
        {
            return base.ToString() + $" {Subject} {Experience}";
        }
    }
}
