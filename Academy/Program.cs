using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Academy
{
    class Program
    {
        static void Main(string[] args)
        {
            Human human = new Human("\tFranziska", "VonKarma", 20);
            Console.WriteLine(human);

            Student student = new Student("\tPhoenix", "Wright", 34, "Law", "LW", 90, 100);
            Console.WriteLine(student);

            List<object> group = new List<object>();
            group.Add(new Human("\tApollo", "Justice", 24));
            group.Add(new Student("\tAthena", "Cykes", 18, "Psychology", "PS", 95, 100));
            group.Add(new Teacher("\tMiya", "Fey", 25, "Law", 110));
            group.Add(new Graduate("\tMiles", "Edgeworth", 35, "Prosecution", "PR", 99, 95, "Law and order"));
            group.Add(new Human("\tMaya", "Fey", 26));

            Console.WriteLine("Группа:");
            foreach (object person in group)
            {
                Console.WriteLine(person);
            }

            string filename = "group.txt";
            SaveGroupToFile(group, filename);
           
        }
        //
        static void SaveGroupToFile(List<object> group, string filename)
        {
         
                using (StreamWriter sw = new StreamWriter(filename))
                {
                    foreach (object person in group)
                    {
                        sw.WriteLine(person.GetType().FullName);
                        sw.WriteLine(person);
                    }
                }

        }   
     
       
    }
}
    


