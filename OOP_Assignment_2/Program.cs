namespace OOP_Assignment_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Q1
            //Person[] persons = new Person[3];
            //persons[0].Name = "Ali";
            //persons[0].Age = 20;

            //persons[1].Name = "Sara";
            //persons[1].Age = 25;

            //persons[2].Name = "Omar";
            //persons[2].Age = 30;

            //for (int i = 0; i < persons.Length; i++)
            //{
            //    Console.WriteLine($"Name: {persons[i].Name}, Age: {persons[i].Age}");
            //}
            /////////////////////////////////////////////////////////////////////////////////////////////////////
            //Q2
            //Point p1 = new Point();
            //Console.Write("Enter X of the first point: ");
            //p1.X = Convert.ToDouble(Console.ReadLine());
            //Console.Write("Enter Y of the first point: ");
            //p1.Y = Convert.ToDouble(Console.ReadLine());
            //Point p2 = new Point();
            //Console.Write("Enter X of the second point: ");
            //p2.X = Convert.ToDouble(Console.ReadLine());
            //Console.Write("Enter Y of the second point: ");
            //p2.Y = Convert.ToDouble(Console.ReadLine());
            //double distance=Math.Sqrt(Math.Pow((p2.X - p1.X), 2) + Math.Pow((p2.Y - p1.Y), 2));
            //Console.WriteLine($"Distance between points: {distance}");
            /////////////////////////////////////////////////////////////////////////////////////////////////////
            //Q3
            //Person[] persons = new Person[3];
            //for (int i = 0; i < persons.Length; i++)
            //{
            //    Console.Write($"Enter name of person number {i + 1}: ");
            //    persons[i].Name = Console.ReadLine();
            //    Console.Write($"Enter age of person number {i + 1}: ");
            //    persons[i].Age = Convert.ToInt32(Console.ReadLine());
            //}
            //int maxAgePos = 0;
            //int maxAge = persons[0].Age;
            //for(int i=1;i< persons.Length; i++)
            //{
            //    if(persons[i].Age > maxAgePos)
            //    {
            //        maxAgePos = i;
            //    }
            //}
            //Console.WriteLine($"Oldest person: {persons[maxAgePos].Name}, Age: {persons[maxAgePos].Age}");
            /////////////////////////////////////////////////////////////////////////////////////////////////////
            //Q4
            //Rectangle r1 = new Rectangle();
            //r1.Width = 10;
            //r1.Height = 5;
            //r1.DisplayInfo();
            //r1.Width = -3;
            //r1.Height = 8;
            /////////////////////////////////////////////////////////////////////////////////////////////////////
            //Q5
            //BankAccount account1 = new BankAccount();
            //account1.Deposit(1000);
            //account1[0] = 5000;
            //account1[1] = 1000;
            //BankAccount account2 = new BankAccount();
            //account2.Deposit(1000);
            //account2[0] = 2000;
            //account2[1]= 4000;
            //account1.TransferTo(account2, 500);
            //account2.DisplayAccount();
            /////////////////////////////////////////////////////////////////////////////////////////////////////
            //Q6
            //Student s = new Student { Name = "ahmed", Age=20 };
            //s.DisplayStudent();
            //Console.WriteLine(s.IsAdult());
            //Console.WriteLine(s.YearsUntilGraduation());
            //s[0] = 90;
            //s[1] = 85;
            /////////////////////////////////////////////////////////////////////////////////////////////////////
            //Q7
            //Employee e = new Employee();
            //e.Salary = -5;
            //e.Salary = 1000;
            //e.IncreaseSalary(1000);
            //Console.WriteLine(e.AnnualSalary());
            //e.ApplyBonus(50);
            //e.DisplayEmployee();
            //e[0] = "sql";
            //e[1] = "C#";
            /////////////////////////////////////////////////////////////////////////////////////////////////////
            //Q8
            //Car c= new Car();
            //Console.WriteLine(c.Brand);
            //c.Brand = "bmw";
            //c.Year = 2020;
            //Console.WriteLine(c.CarAge());
            //c.DisplayCar();
            //Console.WriteLine(c.IsClassic());
            //c[2020] = 1000;
            //c[2025] = 5000;
            //Console.WriteLine(c[2025]);
            /////////////////////////////////////////////////////////////////////////////////////////////////////
            //Q9
            //LibraryBook b1= new LibraryBook();
            //b1.AddBook(new LibraryBook("oop", "john", "123456", 2020, true));
            //b1.AddBook(new LibraryBook("C#", "adam", "123", 2021, true));
            //b1.AddBook(new LibraryBook("java", "sara", "456", 2022, true));
            //b1.AddBook(new LibraryBook("python", "omar", "789", 2023, true));
            //b1.BorrowBook("123456");
            //b1.BorrowBook("123456");
            //b1.ReturnBook("123456");
            //b1.ListAvailableBooks();



        }
    }
}
