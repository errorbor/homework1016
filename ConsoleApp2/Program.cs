using System;

namespace BuildSchoolDann
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int max;

            while (true)
            {
                Console.Write("請輸入一個整數 (至少大於等於 90): ");
                string input = Console.ReadLine();

                if (int.TryParse(input, out max))
                {
                    if (max >= 90)
                    {
                        break; 
                    }
                    else
                    {
                        Console.WriteLine("數值太小，請輸入至少 90。");
                    }
                }
                else
                {
                    Console.WriteLine("輸入錯誤，請輸入整數。");
                }
            }

            // 輸出結果
            for (int i = 1; i <= max; i++)
            {
                if (i % 3 == 0 && i % 5 == 0)
                {
                    Console.WriteLine("Dann");
                }
                else if (i % 3 == 0)
                {
                    Console.WriteLine("Build");
                }
                else if (i % 5 == 0)
                {
                    Console.WriteLine("School");
                }
                else
                {
                    Console.WriteLine(i);
                }
            }

            Console.WriteLine("程式執行完畢，按任意鍵結束...");
            Console.ReadKey();
        }
    }
}
