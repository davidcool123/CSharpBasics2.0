using System;

namespace CSharpBasics2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");

            char myChar = 'c'; // 2 bytes
            int myInt = 3; // 4 bytes 
            byte myByte = 4; // 1 byte  unsigned ( only positive) (0 - 255)
            short myShort = 5; // 2 bytes
            long myLong = 23409827304982374L; // 8 bytes
            float myFloat = 2.3f; // 4 bytes
            double myDouble = 2.3; // 8 bytes 
            bool myBool = false; // 1 byte

            string myString = "Hi"; // lots of bytes

            float myFloat2 = (float)2.3;

            double myDouble2 = 2.3f;

            // unsigned numbers 
            sbyte mySignedByte = -3; // -128 to 127 both positive , and negatives and 0
            uint myUint = 3;
            ushort myUshort = 65000;
            ulong myUlong = 40000000000000;
            PrintMyAge(5);
            
            Console.WriteLine(myInt.ToString()); // methods on their (primitive like types)
            // values types instead of primitive 

            string? nullString = null;
            int? nullInt = null;
        }

        public static void PrintMyAge(uint age)
        {
            Console.WriteLine(age);
        }
    }
}