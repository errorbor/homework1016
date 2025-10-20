using System;

class Program
{
    static void Main()
    {
        Console.Write("請輸入年收入：");
        decimal income = decimal.Parse(Console.ReadLine());
        decimal tax = 0m;

        if (income <= 540000) tax = income * 0.05m;
        else if (income <= 1210000) tax = (income - 540000) * 0.12m + 540000 * 0.05m;
        else if (income <= 2420000) tax = (income - 1210000) * 0.20m + 68160m;
        else if (income <= 4530000) tax = (income - 2420000) * 0.30m + 312160m;
        else if (income <= 10310000) tax = (income - 4530000) * 0.40m + 945160m;
        else tax = (income - 10310000) * 0.50m + 3665160m;

        Console.WriteLine($"本年年收入為{income}元，應繳稅收為{tax}元");
    }
}
