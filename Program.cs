
class conveyor_belt_capacity_check
{
    static void Main()
    {
        // Prompt for motors
        Console.Write("How many motors are carrying the packages? ");
        int motors = Convert.ToInt32(Console.ReadLine());

        // Prompt for package weight
        Console.Write("How many kg of packages do we expect? ");
        double weight = Convert.ToDouble(Console.ReadLine());

        // Calculate load per motor
        double loadPerMotor = weight / motors;

        // Check if within capacity (5.6 kg per motor)
        if (loadPerMotor <= 5.6)
        {
            Console.WriteLine("Yes! The conveyor belt can carry the packages.");
        }
        else
        {
            Console.WriteLine("No. The conveyor belt cannot carry the packages.");
        }
    }
}