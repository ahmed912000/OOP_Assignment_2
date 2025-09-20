using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_2
{
    public class Student
    {
        public string Name { get; init; }
        public int Age 
        { get => Age;
          init 
            {
                if (value < 0)
                {
                    Console.WriteLine("Age must be greater than or equal to 0.");
                    return;
                }   
                Age = value;
            }
        }
        public int[] Grades = new int[5];

        public int this[int i]
        {
            get => Grades[i];
            set => Grades[i] = value;
        }
      
        public bool IsAdult()
        {
            return Age >= 18;
        }
        public int YearsUntilGraduation(int graduationAge = 22) 
        {
            return 22 - Age;
        }
        public void DisplayStudent()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}, years until Graduation: {YearsUntilGraduation()}");
        }
    }
}
