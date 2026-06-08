using System;
using System.Collections.Generic;
using System.Text;

namespace SingletonDesign
{
    internal class Single
    {
        private static Single instance;

        private Single()
        {
            Console.WriteLine("Singleton Object Created");
        }

        public static Single GetInstance()
        {
            if (instance == null)
            {
                instance = new Single();
            }

            return instance;
        }

        public void ShowMessage()
        {
            Console.WriteLine("Hello from Singleton Class");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Single s1 = Single.GetInstance();
            s1.ShowMessage();

            Single s2 = Single.GetInstance();

            Console.WriteLine(s1 == s2);
        }
    }
}