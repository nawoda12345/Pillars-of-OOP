namespace Exercise1
{
    public abstract class Vehicle
    {
        public string Model { get; set; }
        public int TopSpeed { get; set; }

        public Vehicle(string model, int topSpeed)
        {
            Model = model;
            TopSpeed = topSpeed;
        }

        public abstract void Move();
        public abstract void SpecialAbility();
    }

    public class Car : Vehicle
    {
        public Car(string model, int topSpeed) : base(model, topSpeed) { }

        public override void Move()
        {
            Console.WriteLine($"{Model} drives on the road at {TopSpeed} km/h.");
        }

        public override void SpecialAbility()
        {
            Console.WriteLine($"{Model} activates turbo boost!");
        }
    }

    public class FlyingVehicle : Vehicle
    {
        public FlyingVehicle(string model, int topSpeed) : base(model, topSpeed) { }

        public override void Move()
        {
            Console.WriteLine($"{Model} flies in the sky at {TopSpeed} km/h.");
        }

        public override void SpecialAbility()
        {
            Console.WriteLine($"{Model} engages stealth mode!");
        }
    }
}
