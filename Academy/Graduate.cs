using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Academy
{
    class Graduate : Student
    {

        public string ThesisTopic { get; set; }

        public Graduate(string lastName, string firstName, int age,
                         string speciality, string group, double rating, double attendance,
                         string thesisTopic)
            : base(lastName, firstName, age, speciality, group, rating, attendance)
        {
            ThesisTopic = thesisTopic;
            Console.WriteLine($"GConstructor:\t{GetHashCode().ToString("X")}");
        }
        ~Graduate()
        {
            Console.WriteLine($"GDestructor:\t{GetHashCode().ToString("X")}");
        }
        public override string ToString()
        {
            return base.ToString() + $" {ThesisTopic}";
        }
    }
}
