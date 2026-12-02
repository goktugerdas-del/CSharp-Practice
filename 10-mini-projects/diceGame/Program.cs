Console.Write("Enter first player name:");
string player1 = Console.ReadLine();
Console.Write("Enter second player name:");
string player2 = Console.ReadLine();
Random numJen = new Random();
Console.Write("How many times do you want to play:");
int times =Convert.ToInt16(Console.ReadLine());
int num1,num2;
int point1=0, point2=0 ,draw=0;
for (int timer = 1; timer <= times; timer++)
{
    Console.WriteLine($"{player1}:{num1=numJen.Next(1,7)} v {player2}:{num2=numJen.Next(1,7)}");
    if (num1>num2)
    {
        point1++;
    }
    else if (num2>num1)
    {
        point2++;
    }
    else
    {
        draw++;
    }
}
Console.WriteLine($"{player1} win for {point1} times");
Console.WriteLine($"{player2} win for {point2} times");
Console.WriteLine($"Draw for {draw} times");
Console.ReadKey();
