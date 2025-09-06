
namespace Exercise1
{
    class Program
    {
        static void Main(string[] args)
        {
            // Task 1: Encapsulation
            Weapon sword = new Weapon("Iron Sword", 25, 3);
            Console.WriteLine($"Weapon: {sword.Name}, Damage: {sword.Damage}, Durability: {sword.GetDurability()}");
            sword.Attack();
            sword.Attack();
            sword.Attack();
            sword.Attack();

            Console.WriteLine("\n--- Inheritance & Polymorphism ---");
            // Task 2 & 3
            Character warrior = new Warrior("Thor", 100);
            Character mage = new Mage("Merlin", 80);
            warrior.PerformAction();
            mage.PerformAction();

            Console.WriteLine("\n--- Abstraction ---");
            // Task 4
            Vehicle car = new Car("Tesla Model S", 200);
            Vehicle jet = new FlyingVehicle("F-22 Raptor", 1500);
            car.Move();
            car.SpecialAbility();
            jet.Move();
            jet.SpecialAbility();
        }
    }
}
