bool x=false;
bool isPrime = true;
while (x == false)
{
    Console.Write("Enter a number:");
    if (!int.TryParse(Console.ReadLine(), out int num))
    {
        Console.WriteLine("This is an invalid character.");
        continue;
    }
    if (num<=1)
    {
        isPrime = false;
    }
    else if (num==2)
    {
        isPrime = true; 
    }
    else 
    {
        for(int i=2;i<num;i++)
        {
            if (num % i == 0)
            {
                isPrime = false;
                break;
            }
            
        }
    }

    if (isPrime == false)
    {
        Console.WriteLine("This is not a prime number");
    }
    else
    {
        Console.WriteLine("This is a prime number");
    }
    x = true;
}