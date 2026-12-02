Random num = new Random();
int guess; 
sbyte attempt=5;
int target = num.Next(1,51);

    while (attempt > 0)
    {
        Console.Write($"You have only {attempt} chance to guess number 1-50.\nEnter your attempt:");
        if (!int.TryParse(Console.ReadLine(), out guess))
        {
            Console.WriteLine("This is an invalid character.\n\a");
            continue;
        }
        if (guess > 50 || guess<1)
        {
            Console.WriteLine("Please enter valid number!!(1-50)\n\a");
            continue;
        }
        if (guess>target)
        {
            Console.WriteLine("You need to enter lower number.\n");
            attempt--;
        }
        else if (guess<target)
        {
            Console.WriteLine("You need to enter higher number.\n");
            attempt--;
        }
        else
        {
            Console.WriteLine("Congratulations\a\a\a");
            Console.WriteLine("You won!\U0001F973\a\a\a");
            return;
        }
    }
 Console.WriteLine($"You lose :( . The number was {target}");