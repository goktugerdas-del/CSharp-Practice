namespace classes;

class Computer
{ 
    public int Choose()
     {
Console.WriteLine("1.MSI");
Console.WriteLine("2.MAC");
Console.WriteLine("3.MONSTER");
Console.WriteLine("4.EXCALIBUR");
Console.WriteLine("Choose one of them for learn information about them");
int choice = Convert.ToInt16(Console.ReadLine());
return choice; 
     }
     public void GiveInfo()
     {
         switch (Choose())
         {
             case 1:
                 Console.WriteLine("MSI\nCPU:Intel Core i7-13620H\nRAM:16 GB DDR5 5200 MHz\nMotherboard:Intel B760-based mobile chipset\nStorage: 1 TB NVMe PCIe Gen4 SSD.");
                 break;  
             case 2:
                 Console.WriteLine("MAC\nCPU:Apple M3 Pro chip\nRAM:18 GB Unified Memory\nMotherboard:Apple-designed SoC\nStorage:512 GB or 1 TB high-speed SSD.");
                  break;
             case 3:Console.WriteLine("MONSTER\nCPU:Intel Core i9-14900HX\nRAM:32 GB (2x16GB) DDR5 5600 MHz.\nMotherboard:Intel HM770 Chipset.\nStorage:1 TB Samsung PM9A1 M.2 SSD.");
                  break;
             case 4: Console.WriteLine("EXCALIBUR\nCPU:Intel Core i7-12650H\nRAM:16 GB (2x8GB) DDR4 3200 MHz.\nMotherboard:Proprietary laptop motherboard for Intel Alder Lake-H architecture.\nStorage:500 GB NVMe SSD.");
                 break;
             default:
                 Console.WriteLine("You did not enter valid data");
                 break;
         }
     }
}
 

 
