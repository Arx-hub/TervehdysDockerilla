namespace TervehdysDockerilla;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Anna nimesi:");
        string name = Console.ReadLine();

        Console.WriteLine($"Moikka, {name}!");
    }
}
