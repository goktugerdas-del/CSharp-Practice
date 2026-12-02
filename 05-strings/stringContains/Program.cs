Console.Write("Enter a paragraph-->");
string paragraph = Console.ReadLine().Trim();
Console.WriteLine("Which word are you looking for? ");
string search = Console.ReadLine().Trim();
bool result = paragraph.Contains(search, StringComparison.OrdinalIgnoreCase);
if (result)
Console.WriteLine($"Founded {search} in your paragraph");
else
Console.WriteLine($"Not Founded {search} in your paragraph");
Console.WriteLine("Enter a word or letter:");
bool result2 = paragraph.StartsWith(Console.ReadLine(), StringComparison.CurrentCultureIgnoreCase);
if (result2)
Console.WriteLine("Yes");
else
    Console.WriteLine("No");
Console.ReadKey();
