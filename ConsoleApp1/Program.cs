using System;
using System.Linq;
using System.Collections.Generic;

namespace WordSplitSample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("請輸入一串英文句子：");
            string input = Console.ReadLine() ?? "";

            char[] separators = { ' ', ',', '.', '!', '?', ';', ':', '-', '_', '\"', '\'', '(', ')', '\t' };
            var words = input
                .ToLower()
                .Split(separators, StringSplitOptions.RemoveEmptyEntries)
                .Distinct();

            Console.WriteLine("\n--- 結果 ---");
            foreach (var word in words)
            {
                Console.WriteLine($"{word}：{word.Length} 個字母");
            }

            Console.WriteLine("\n按任意鍵結束...");
            Console.ReadKey();
        }
    }
}
