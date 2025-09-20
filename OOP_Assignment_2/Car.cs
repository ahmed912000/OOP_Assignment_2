using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_2
{
    public class Car
    {
        public string Brand { get; set; } = "Toyota";
        public int Year { get; set; }

        public double[] maintenanceCostPerYear = new double[10];

        public double this[int i]
        {
            get => maintenanceCostPerYear[i-Year];
            set => maintenanceCostPerYear[i-Year] = value;
        }
        public void UpdateYear(int y)
        {   
            if(y>= 1886)
            {
                Year = y;
            }
            else
            {
                Console.WriteLine("Can't update the year");
            }
        }

        public int CarAge()
        {   int currentYear = DateTime.Now.Year;
            return currentYear - Year;
        }
        
        public bool IsClassic()
        {
            return CarAge() > 25;
        }

        public void DisplayCar()
        {
            Console.WriteLine($"the brand is: {Brand}, the year: {Year}, the age: {CarAge()}, classic: {(IsClassic()?"yes":"No")} ");
        }
    }
}
