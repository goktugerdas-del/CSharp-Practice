namespace capsullation_and_properties;

class Program
{
    static void Main(string[] args)
    {
        Capsul C = new Capsul();
        Console.WriteLine(C.Age);
        Console.WriteLine(C.Name);
        C.Name = "Goktug";
        C.Age = 19;
        Console.WriteLine(C.Age);
        Console.WriteLine(C.Name);
    }
}

class Capsul
{
    private string name="Gokay";
    private int age = 12;

    public int Age
    {
        set { age = value; }
        get { return age; }
    }
    public string Name { get; set; }
}