using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Cache;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace HW_16_9_25
{
    internal class StudentDAL
    {
        public void Input(Student std)
        {
            FileStream fin = new FileStream("Students.txt", FileMode.Append, FileAccess.Write);
            string data = $"{std.Id};{std.Name};{std.Age};{std.Department}\n";
            foreach (char ch in data)
            {
                fin.WriteByte((byte)ch);

            }
            fin.Close();
        }
        public void GetStudents()
        {
            FileStream fout = new FileStream("Students.txt", FileMode.Open, FileAccess.Read);
            string line = "";
            int singleByte;

            while ((singleByte = fout.ReadByte()) != -1)
            {
                char ch = (char)singleByte;

                if (ch == '\n')
                {
                    string[] stdArr = line.Trim().Split(';');
                    line = "";

                    if (stdArr.Length == 4)
                    {
                        Student s = new Student()
                        {
                            Id = int.Parse(stdArr[0]),
                            Name = stdArr[1],
                            Age = int.Parse(stdArr[2]),
                            Department = stdArr[3]
                        };
                        Console.WriteLine($"ID: {s.Id}, Name: {s.Name}, Age: {s.Age}, Department: {s.Department}");

                    }
                }
                else
                {
                    line = line + ch;
                }
            }

            fout.Close();
        }


    }

}
