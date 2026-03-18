using System;

namespace SingletonTask
{
    public class Authenticator
    {
        private static Authenticator instance = new Authenticator();
        private Authenticator() { }
        public static Authenticator GetInstance()
        {
            return instance;
        }

        public void AuthenticateUser(string name)
        {
            Console.WriteLine("Користувач " + name + " авторизований.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Authenticator a1 = Authenticator.GetInstance();
            Authenticator a2 = Authenticator.GetInstance();

            a1.AuthenticateUser("1");
            a2.AuthenticateUser("2");

            Console.WriteLine("\nОб'єкти однакові: " + ReferenceEquals(a1, a2)); //перевірка на що вказують об'єкти

            Console.ReadKey();
        }
    }
}