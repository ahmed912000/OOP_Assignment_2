using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_2
{
    public class Employee
    {
        private double salary;
        public double Salary 
        {
            get => salary;
            set
            {
                if(value > 0)
                {
                    salary = value;
                }
                else
                {
                    Console.WriteLine("the salary can't be negative");
                }
            }
        }
        public string[] skills = new string[2];

        public string this[int i]
        {
            get => skills[i];
            set
            {
                skills[i] = value;
            }
        }
        public void IncreaseSalary(double amount)
        {
            if(amount > 0)
            {
                salary+= amount; 
            }
            else
            {
                Console.WriteLine("the increased amount can't be negative");
            }
        }

        public double AnnualSalary()
        {
            return salary * 12;
        }

        public double ApplyBonus(double percentage)
        {
            IncreaseSalary((percentage/100.0)*salary);
            return salary;
        }

        public void DisplayEmployee()
        {
            Console.WriteLine($"the salary: {salary}, the annual salary: {AnnualSalary()}");
        }
    }
}
