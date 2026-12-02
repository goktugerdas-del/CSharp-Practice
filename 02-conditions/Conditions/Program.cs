
int x=0;
Console.Write("Enter your num-->");
x=Convert.ToInt32(Console.ReadLine());
if (x > 0)
{
    Console.WriteLine($"Your number is{x} and this number is bigger than zero");
}
else
{
    Console.WriteLine($"Your number is {x} and this number is smaller than zero");    
}
