Random rd =new Random();
int num=rd.Next(500);
bool exit = false;
while (exit == false)
{
    Console.Write("Enter your guess-->");
    int guess = Convert.ToInt32(Console.ReadLine());
    
    if (guess == num)
    {
        Console.WriteLine("Congratulations!");
        exit = true;
    }
    else if (guess > num)
        Console.WriteLine("You need to enter more little numbers!");
    else if (guess < num)
        Console.WriteLine("You need to enter bigger numbers!");
}
Console.ReadKey();