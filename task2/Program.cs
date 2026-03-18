using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task2
{

    
        public interface ILaptop { void ShowInfo(); }
        public interface INetbook { void ShowInfo(); }
        public interface IEBook { void ShowInfo(); }
        public interface ISmartphone { void ShowInfo(); }


        public class IProneLaptop : ILaptop
        {
            public void ShowInfo() => Console.WriteLine("Ноутбук: IProne Air Pro");
        }
        public class IProneNetbook : INetbook
        {
            public void ShowInfo() => Console.WriteLine("Нетбук: IProne Mini");
        }
        public class IProneEBook : IEBook
        {
            public void ShowInfo() => Console.WriteLine("Ел. книга: IProne Read");
        }
        public class IProneSmartphone : ISmartphone
        {
            public void ShowInfo() => Console.WriteLine("Смартфон: IProne 15 Ultra");
        }
        public class KiaomiLaptop : ILaptop
        {
            public void ShowInfo() => Console.WriteLine("Ноутбук: Kiaomi MiBook");
        }
        public class KiaomiNetbook : INetbook
        {
            public void ShowInfo() => Console.WriteLine("Нетбук: Kiaomi NetPad");
        }
        public class KiaomiEBook : IEBook
        {
            public void ShowInfo() => Console.WriteLine("Ел. книга: Kiaomi Paper");
        }
        public class KiaomiSmartphone : ISmartphone
        {
            public void ShowInfo() => Console.WriteLine("Смартфон: Kiaomi Redmi");
        }

        public class BalaxyLaptop : ILaptop
        {
            public void ShowInfo() => Console.WriteLine("Ноутбук: Balaxy Book");
        }
        public class BalaxyNetbook : INetbook
        {
            public void ShowInfo() => Console.WriteLine("Нетбук: Balaxy Go");
        }
        public class BalaxyEBook : IEBook 
        {
          public void ShowInfo() => Console.WriteLine("Ел. книга: Balaxy Note");
        }
        public class BalaxySmartphone : ISmartphone
        {
            public void ShowInfo() => Console.WriteLine("Смартфон: Balaxy S25");
        }

        public interface Factory
        {
            ILaptop CreateLaptop();
            INetbook CreateNetbook();
            IEBook CreateEBook();
            ISmartphone CreateSmartphone();
        }

        public class IProneFactory : Factory
        {
            public ILaptop CreateLaptop() => new IProneLaptop();
            public INetbook CreateNetbook() => new IProneNetbook();
            public IEBook CreateEBook() => new IProneEBook();
            public ISmartphone CreateSmartphone() => new IProneSmartphone();
        }

        public class KiaomiFactory : Factory
        {
            public ILaptop CreateLaptop() => new KiaomiLaptop();
            public INetbook CreateNetbook() => new KiaomiNetbook();
            public IEBook CreateEBook() => new KiaomiEBook();
            public ISmartphone CreateSmartphone() => new KiaomiSmartphone();
        }

        public class BalaxyFactory : Factory
        {
            public ILaptop CreateLaptop() => new BalaxyLaptop();
            public INetbook CreateNetbook() => new BalaxyNetbook();
            public IEBook CreateEBook() => new BalaxyEBook();
            public ISmartphone CreateSmartphone() => new BalaxySmartphone();
        }

        class Program
        {
            static void ClientCode(Factory factory)
            {
                Console.WriteLine($"Виробництво техніки бренду: {factory.GetType().Name}");

                var laptop = factory.CreateLaptop();
                var netbook = factory.CreateNetbook();
                var ebook = factory.CreateEBook();
                var phone = factory.CreateSmartphone();

                laptop.ShowInfo();
                netbook.ShowInfo();
                ebook.ShowInfo();
                phone.ShowInfo();

            }

            static void Main(string[] args)
            {
                Console.OutputEncoding = System.Text.Encoding.UTF8;

                Factory iproneFactory = new IProneFactory();
                Factory kiaomiFactory = new KiaomiFactory();
                Factory balaxyFactory = new BalaxyFactory();

                ClientCode(iproneFactory);
                ClientCode(kiaomiFactory);
                ClientCode(balaxyFactory);

                Console.ReadKey();
            }
        }
    
}

