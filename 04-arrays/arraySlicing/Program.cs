//int[] numbers = new int[4] {1,2,3,4};
//int[] slice= numbers[1..4];
//foreach(int i in slice)
//Console.Write(i);
int[,] numbers = { { 0, 0, 0 },{0, 0, 0} };
for (int satir = 0; satir < 2; satir++)
{
    for (int sutun = 0; sutun < 3; sutun++)
    {
        Console.Write($"Enter your [{satir},{sutun}]. number:");
        numbers[satir,sutun] = Convert.ToInt32(Console.ReadLine());
    }
}
for (int satir = 0; satir < 2; satir++)
{
    for (int sutun = 0; sutun < 3; sutun++)
    {
        Console.Write(numbers[satir, sutun] + " ");
 
    }
    Console.WriteLine();
}
