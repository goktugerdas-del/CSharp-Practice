Console.Write("What is your name?-->");
string name = Console.ReadLine();
//length 
Console.WriteLine($"Your name is {name.Length} letters");
//upper
Console.WriteLine($"Your name is {name.ToUpper()}");
//lower
Console.WriteLine($"Your name is {name.ToLower()}");
//trim methods 
Console.WriteLine($"Your name is {name.Trim()}");
Console .WriteLine($"Your name is {name.TrimStart()}");
Console.WriteLine($"Your name is {name.TrimEnd()}");
Console.WriteLine($"Your name is {name.Trim('!')}");
