string name = "Göktuğ/Hüseyin/Erdaş";
string name1 =name.Replace("Göktuğ","Hüseyin");
Console.WriteLine(name1);
string[] done =name1.Split('/');
Console.WriteLine(done[0]);
Console.WriteLine(done[1]);
Console.WriteLine(done[2]);
string finito = String.Join(' ', done);
Console.WriteLine(finito);