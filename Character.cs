namespace Exercise1
{
    public class Character
    {
        public string Name { get; set; }
        public int Health { get; set; }

        public Character(string name, int health)
        {
            Name = name;
            Health = health;
        }

        public virtual void PerformAction()
        {
            Console.WriteLine($"{Name} performs a generic action.");
        }
    }

    public class Warrior : Character
    {
        public Warrior(string name, int health) : base(name, health) { }

        public override void PerformAction()
        {
            Console.WriteLine($"{Name} attacks with a sword!");
        }
    }

    public class Mage : Character
    {
        public Mage(string name, int health) : base(name, health) { }

        public override void PerformAction()
        {
            Console.WriteLine($"{Name} casts a powerful spell!");
        }
    }
}
