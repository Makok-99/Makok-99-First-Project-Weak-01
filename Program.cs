using System;

namespace Task_Weak_01
{
    internal class Program
    {
        static void RoomServes()
        {
            int Per_Small = 25;
            int Per_Large = 35;
            Console.WriteLine("Welcome to our cleaning service");
            Console.WriteLine("");
            Console.WriteLine($"The small room costs = {Per_Small}$");
            Console.WriteLine("");
            Console.WriteLine($"The large room costs = {Per_Large}$");
            Console.WriteLine("");
            Console.WriteLine("Tax 6% For 30 days");
            Console.WriteLine("______________________________________________________");
            Console.Write("Enter The number of small rooms entered ");
            int RoomSmale = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("");
            Console.Write("Enter The number of large rooms entered ");
            int RoomLarge = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("");

            Console.WriteLine($"Small number of rooms {RoomSmale}");
            Console.WriteLine("");
            Console.WriteLine($"Large number of rooms {RoomLarge}");
            Console.WriteLine("");
            Console.WriteLine("_________________________________________________");
            int SumRoom = (RoomSmale * Per_Small) + (RoomLarge * Per_Large);
            double Tax = SumRoom + (SumRoom * 6) / 100;

            Console.WriteLine($"This is the total for the small room and the large room = {Tax}$");
            Console.WriteLine("");
            Console.WriteLine("This estimate is valid for 30 days");
        }
        static void Main(string[] args)
        {
            RoomServes();

        }
    }
}
