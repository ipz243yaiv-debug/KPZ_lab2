using System;
using System.Collections.Generic;

namespace KPZ_Lab2
{

    public abstract class Subscription
    {
        public decimal MonthlyFee { get; set; }
        public int MinPeriod { get; set; }
        public List<string> Channels { get; set; }
        public string Title { get; set; }
    }

    public class DomesticSubscription : Subscription
    {
        public DomesticSubscription()
        {
            Title = "Домашня";
            MonthlyFee = 150;
            MinPeriod = 1;
            Channels = new List<string> { "1+1", "2+2", "Новий Канал" };
        }
    }

    public class EducationalSubscription : Subscription
    {
        public EducationalSubscription()
        {
            Title = "Освітня";
            MonthlyFee = 100;
            MinPeriod = 3;
            Channels = new List<string> { "Discovery", "History", "Nature" };
        }
    }

    public class PremiumSubscription : Subscription
    {
        public PremiumSubscription()
        {
            Title = "Преміум";
            MonthlyFee = 300;
            MinPeriod = 1;
            Channels = new List<string> { "Всі канали", "Кіно прем'єри", "Спорт HD" };
        }
    }

    public abstract class SubscriptionProvider
    {
        public abstract Subscription CreateSubscription(string type);
    }

    public class WebSite : SubscriptionProvider
    {
        public override Subscription CreateSubscription(string type)
        {
            if (type == "Domestic") return new DomesticSubscription();
            if (type == "Educational") return new EducationalSubscription();
            if (type == "Premium") return new PremiumSubscription();
            return null;
        }
    }

    public class MobileApp : SubscriptionProvider
    {
        public override Subscription CreateSubscription(string type)
        {
            if (type == "Domestic") return new DomesticSubscription();
            if (type == "Premium") return new PremiumSubscription();
            return null;
        }
    }

    public class ManagerCall : SubscriptionProvider
    {
        public override Subscription CreateSubscription(string type)
        {
            Console.WriteLine(">>> Оформлення через менеджера...");
            if (type == "Domestic") return new DomesticSubscription();
            if (type == "Educational") return new EducationalSubscription();
            if (type == "Premium") return new PremiumSubscription();
            return null;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            SubscriptionProvider web = new WebSite();
            SubscriptionProvider app = new MobileApp();
            SubscriptionProvider call = new ManagerCall();

            Subscription sub1 = web.CreateSubscription("Premium");            PrintInfo(sub1, "Веб-сайт");

            Subscription sub2 = app.CreateSubscription("Domestic");
            PrintInfo(sub2, "Мобільний додаток");

            Subscription sub3 = call.CreateSubscription("Educational");
            PrintInfo(sub3, "Дзвінок менеджеру");

            Console.ReadLine();
        }

        static void PrintInfo(Subscription s, string source)
        {
            if (s != null)
            {
                Console.WriteLine("Джерело: " + source);
                Console.WriteLine("Підписка: " + s.Title);
                Console.WriteLine("Ціна: " + s.MonthlyFee + " грн/міс");
                Console.WriteLine("Мін. термін: " + s.MinPeriod + " міс.");
                Console.WriteLine("Канали: " + string.Join(", ", s.Channels));
            }
            else
            {
                Console.WriteLine("Помилка: Такий тип підписки недоступний для " + source);
            }
        }
    }
}
