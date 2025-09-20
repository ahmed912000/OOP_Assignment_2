using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_2
{
    public struct Rectangle
    {
        private double _width;
        private double _height;

        public  double Width
        {
            get { return _width; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Error: Width cannot be negative.");
                    return;
                }
                _width = value; }
        }
        public double Height 
        { 
            get { return _height; }
            set
            {

                if (value < 0)
                {
                    Console.WriteLine("Error: Height cannot be negative.");
                    return;
                }
                _height = value;
            }
        }
        public readonly double Area
        {
            get =>_width * _height;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Width: {_width}, Height: {_height}, Area: {Area}");
        }
    }
}
