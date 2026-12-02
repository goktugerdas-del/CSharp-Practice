const int memberShipFee=2450;

Console.Write("Enter your first name:");
string firstName=Console.ReadLine();
Console.Write("Enter your second name:");
string secondName=Console.ReadLine();
Console.Write("Enter your last name:");
string lastName=Console.ReadLine();
Console.Write("Enter your birth year:");
int? birthYear=int.Parse(Console.ReadLine());
Console.Write("Enter your gender(F/M):");
string gender=Console.ReadLine();
Console.Write("Enter your weight(kg):");
double weight=Convert.ToDouble(Console.ReadLine());
Console.Write("Enter your height(m):");
double height=Convert.ToDouble(Console.ReadLine());
Console.Write("How many month would you like to be a member(1-12):");
byte month=Convert.ToByte(Console.ReadLine());

Console.WriteLine("==================Membership==================");
Console.WriteLine("Your First name is:"+firstName);
Console.WriteLine("Your second name is:"+secondName);
Console.WriteLine("Your last name is:"+lastName);
Console.WriteLine("Your age is:"+(2026-birthYear));
Console.WriteLine("Your BMI is:"+(weight/(height*height)));
Console.WriteLine("You have to pay:"+(memberShipFee*month));