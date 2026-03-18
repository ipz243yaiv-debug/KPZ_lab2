using System;
using System.Collections.Generic;

namespace task5
{
    class Character
    {
        public string Name { get; set; }
        public string Body { get; set; }
        public string Eyes { get; set; }
        public string Clothes { get; set; }
        public List<string> Features { get; set; } = new List<string>();

        public void Show()
        {
            Console.WriteLine($"{Name}");
            Console.WriteLine($"Статура: {Body}, Очі: {Eyes}, Одяг: {Clothes}");
            Console.WriteLine("Особливості: " + string.Join(", ", Features));

        }
    }

    interface IBuilder
    {
        IBuilder SetName(string name);
        IBuilder SetBody(string body);
        IBuilder SetEyes(string eyes);
        IBuilder SetClothes(string clothes);
        Character Build();
    }

    class HeroBuilder : IBuilder
    {
        private Character _hero = new Character();

        public HeroBuilder SetName(string name) { _hero.Name = name; return this; }
        public HeroBuilder SetBody(string body) { _hero.Body = body; return this; }
        public HeroBuilder SetEyes(string eyes) { _hero.Eyes = eyes; return this; }
        public HeroBuilder SetClothes(string clothes) { _hero.Clothes = clothes; return this; }

        IBuilder IBuilder.SetName(string name) => SetName(name);
        IBuilder IBuilder.SetBody(string body) => SetBody(body);
        IBuilder IBuilder.SetEyes(string eyes) => SetEyes(eyes);
        IBuilder IBuilder.SetClothes(string clothes) => SetClothes(clothes);

        public HeroBuilder AddGoodDeed(string deed)
        {
            _hero.Features.Add("Добра справа: " + deed);
            return this;
        }

        public Character Build() => _hero;
    }
    class EnemyBuilder : IBuilder
    {
        private Character _enemy = new Character();

        public EnemyBuilder SetName(string name) { _enemy.Name = name; return this; }
        public EnemyBuilder SetBody(string body) { _enemy.Body = body; return this; }
        public EnemyBuilder SetEyes(string eyes) { _enemy.Eyes = eyes; return this; }
        public EnemyBuilder SetClothes(string clothes) { _enemy.Clothes = clothes; return this; }

        IBuilder IBuilder.SetName(string name) => SetName(name);
        IBuilder IBuilder.SetBody(string body) => SetBody(body);
        IBuilder IBuilder.SetEyes(string eyes) => SetEyes(eyes);
        IBuilder IBuilder.SetClothes(string clothes) => SetClothes(clothes);

        public EnemyBuilder AddEvilDeed(string deed)
        {
            _enemy.Features.Add("Злочин: " + deed);
            return this;
        }

        public Character Build() => _enemy;
    }
    class Director
    {
        public void ConstructStrongHero(IBuilder builder)
        {
            builder.SetBody("Атлетична")
                   .SetEyes("Блакитні")
                   .SetClothes("Світлі обладунки");
        }

        public void ConstructDarkEnemy(IBuilder builder)
        {
            builder.SetBody("Худорлява")
                   .SetEyes("Червоні")
                   .SetClothes("Темна мантія");
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Director director = new Director();

            HeroBuilder hb = new HeroBuilder();
            director.ConstructStrongHero(hb);
            hb.SetName("Артур").AddGoodDeed("Врятував село"); 
            Character myHero = hb.Build();

            EnemyBuilder eb = new EnemyBuilder();
            director.ConstructDarkEnemy(eb);
            eb.SetName("Моргот").AddEvilDeed("Викрав кристал");
            Character myEnemy = eb.Build();

            myHero.Show();
            myEnemy.Show();

            Console.ReadKey();
        }
    }
}