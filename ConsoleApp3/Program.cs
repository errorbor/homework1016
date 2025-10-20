using System;
using System.Collections.Generic;

class TaxBracket
{
    public decimal Lower { get; set; } 
    public decimal Upper { get; set; }  
    public decimal Rate { get; set; }   
    public decimal BaseTax { get; set; } 
}

class Program
{
    static void Main()
    {
        
        List<TaxBracket> brackets = new List<TaxBracket>
        {
            new TaxBracket { Lower = 0m,        Upper = 540000m,    Rate = 0.05m, BaseTax = 0m },
            new TaxBracket { Lower = 540000m,   Upper = 1210000m,   Rate = 0.12m, BaseTax = 0m },
            new TaxBracket { Lower = 1210000m,  Upper = 2420000m,   Rate = 0.20m, BaseTax = 68160m },
            new TaxBracket { Lower = 2420000m,  Upper = 4530000m,   Rate = 0.30m, BaseTax = 312160m },
            new TaxBracket { Lower = 4530000m,  Upper = 10310000m,  Rate = 0.40m, BaseTax = 945160m },
            new TaxBracket { Lower = 10310000m, Upper = decimal.MaxValue, Rate = 0.50m, BaseTax = 3665160m }
        };

        Console.Write("請輸入年收入：");
        decimal income = decimal.Parse(Console.ReadLine());
        decimal tax = 0m;

        foreach (var bracket in brackets)
        {
            if (income > bracket.Lower && income <= bracket.Upper)
            {
                tax = (income - bracket.Lower) * bracket.Rate + bracket.BaseTax;
                break;
            }
        }

        Console.WriteLine($"\n應繳稅額：{tax:C}");
    }
}
