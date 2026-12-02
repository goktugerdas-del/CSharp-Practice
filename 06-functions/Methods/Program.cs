using System.Globalization;

namespace methods;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("What is your weight(kg)? ");
        double weight = Convert.ToDouble(Console.ReadLine());
        Console.Write("What is your height(m)? ");
        double height = Convert.ToDouble(Console.ReadLine());
        result(bmi(weight,height));
    }

    static double bmi(double weight, double height)
    {
        return (weight /(height*height));
    }
    static void result (double bmi)
    {
        if (bmi<=18.5)
        {
            Console.WriteLine("You are thin");
        }
        else if (bmi>=18.5 && bmi<20.5)
        {
            Console.WriteLine("You are normal");
        }
        
        else if (bmi>=20.5 && bmi<30)
        {
            Console.WriteLine("You are over weight");
        }
        else if (bmi>=30 && bmi<34.9)
        {
            Console.WriteLine("You are 1.degree obesity");
        }
        else if (bmi>=34.9 && bmi<39.9)
        {
            Console.WriteLine("You are 2. degree obesity");
        }
        else if (bmi>=39.9)
        {
            Console.WriteLine("You are 3. degree obesity");
        }

    }
}

