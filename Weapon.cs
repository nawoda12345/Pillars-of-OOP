namespace Exercise1
{
    public class Weapon
    {
        private int _durability; // private field - cannot be directly changed outside

        public string Name { get; set; }
        public int Damage { get; set; }

        // Constructor
        public Weapon(string name, int damage, int durability)
        {
            Name = name;
            Damage = damage;
            _durability = durability;
        }

        // Method to simulate attacking
        public void Attack()
        {
            if (_durability > 0)
            {
                _durability--;
                Console.WriteLine($"{Name} attacks for {Damage} damage! Durability now: {_durability}");
            }
            else
            {
                Console.WriteLine($"{Name} is broken and can't be used!");
            }
        }

        // Public method to check durability
        public int GetDurability()
        {
            return _durability;
        }
    }
}
