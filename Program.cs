using System.Reflection.Metadata;

namespace Variables_Price_Austin
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Declaring integer
            int favoriteNumber;
            //assigning integer
            favoriteNumber = 4;

            //Initializing bool
            bool isJumping = false, isRunning = false;

            //Declaring float
            float jumpForce;
            //Assigning float value
            jumpForce = 2f;

            //Initializing double
            double finalGrade = 95.84;

            //prints fav number
            Console.WriteLine($"My favorite number is {favoriteNumber}");
            //checks isJumping bool
            Console.WriteLine($"Is the character jumping? {isJumping}");
            //checks isRunning bool
            Console.WriteLine($"Is the character running? {isRunning}");
            //prints jumpForce
            Console.WriteLine($"Current jump force: {jumpForce}");
            //prints finalGrade
            Console.WriteLine($"Finale grade: {finalGrade}");
        }
    }
}
