using System;

namespace task4
{
    class Virus
    {
        public double Weight;
        public int Age;
        public string Name;
        public string View;
        public Virus[] Children;

        public Virus(string name, string species, double weight, int age, int childrenCount)
        {
            Weight = weight;
            Age = age;
            Name = name;
            View = species;
            Children = new Virus[childrenCount];
        }
        public Virus Clone()
        {
            Virus copy = new Virus(this.Name, this.View, this.Weight, this.Age, this.Children.Length);

            for (int i = 0; i < this.Children.Length; i++)
            {
                if (this.Children[i] != null)
                {
                    copy.Children[i] = this.Children[i].Clone();
                }
            }

            return copy;
        }

        public void Show(string tab = "")
        {
            Console.WriteLine(tab + "Вірус: " + Name + " [" + View + "], Вага: " + Weight);
            foreach (var child in Children)
            {
                if (child != null) child.Show(tab + "   ");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Virus grandParent = new Virus("Дід-Вірус", "Тип А", 1.5, 10, 1);
            Virus parent = new Virus("Батько-Вірус", "Тип Б", 0.8, 5, 2);
            grandParent.Children[0] = parent;
            parent.Children[0] = new Virus("Дитина-1", "Тип В", 0.2, 1, 0);
            parent.Children[1] = new Virus("Дитина-2", "Тип В", 0.2, 1, 0);

            Console.WriteLine("Сімейство");
            grandParent.Show();

            Virus clonedGrandParent = grandParent.Clone();

            clonedGrandParent.Name = "Клон-Дід";
            clonedGrandParent.Children[0].Name = "Клон-Батько";

            Console.WriteLine("\nКлоноване сімейство");
            clonedGrandParent.Show();

            Console.ReadKey();
        }
    }
}