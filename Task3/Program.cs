
using System;
using System.Collections.Generic;

class BankSystemTask
{
    static void Main()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("Select one of the following banks:");
        Console.WriteLine("1 - Cairo");
        Console.WriteLine("2 - Alex");
        Console.WriteLine("3 - Fesal");
        Console.ResetColor();

        string bank = "";
        while (true)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Enter bank number (1-3): ");
            Console.ResetColor();

            string input = Console.ReadLine();
            switch (input)
            {
                case "1":
                    bank = "Cairo";
                    break;
                case "2":
                    bank = "Alex";
                    break;
                case "3":
                    bank = "Fesal";
                    break;
                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid selection. Please try again.");
                    Console.ResetColor();
                    continue;
            }
            break;
        }

        int customerCount = 0;
        while (true)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.Write("Enter number of customers: ");
            Console.ResetColor();

            if (int.TryParse(Console.ReadLine(), out customerCount) && customerCount > 0)
            {
                break;
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Invalid number. Please enter a positive integer.");
            Console.ResetColor();
        }

        List<Customer> customers = new List<Customer>();
        for (int i = 0; i < customerCount; i++)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nEnter data for customer {i + 1}:");
            Console.ResetColor();


            Console.Write("Name: ");
            string name = Console.ReadLine();

            Console.Write("Balance Code: ");
            string balanceCode = Console.ReadLine();

           

            decimal initialBalance = 0;
            while (true)
            {
                Console.Write("Initial Balance: ");
                if (decimal.TryParse(Console.ReadLine(), out initialBalance) && initialBalance >= 0)
                {
                    break;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid balance. Please enter a positive number.");
                Console.ResetColor();
            }

            customers.Add(new Customer(balanceCode, name, initialBalance));
        }

        decimal totalDeposits = 0;
        decimal totalWithdrawals = 0;

        foreach (var customer in customers)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"\nProcessing transactions for customer: {customer.Name}");
            Console.ResetColor();

            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Choose operation (deposit/withdraw/end): ");
                Console.ResetColor();

                string operation = Console.ReadLine().ToLower();

                if (operation == "end")
                {
                    break;
                }

                if (operation != "deposit" && operation != "withdraw")
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Unknown operation. Skipped.");
                    Console.ResetColor();
                    continue;
                }

                Console.Write("Amount: ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal amount) || amount <= 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Invalid amount. Operation skipped.");
                    Console.ResetColor();
                    continue;
                }

                if (operation == "deposit")
                {
                    customer.Balance += amount;
                    totalDeposits += amount;
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.WriteLine($"Deposited {amount}. New balance: {customer.Balance}");
                    Console.ResetColor();
                }
                else if (operation == "withdraw")
                {
                    if (customer.Balance < amount)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Insufficient balance. Operation skipped.");
                        Console.ResetColor();
                        continue;
                    }

                    customer.Balance -= amount;
                    totalWithdrawals += amount;
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"Withdrawn {amount}. New balance: {customer.Balance}");
                    Console.ResetColor();
                }
            }
        }

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n\nEnd of Day Report");
        Console.WriteLine($"Bank: {bank}");
        Console.WriteLine("====================================");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\nCustomer Data:");
        Console.WriteLine("----------------");
        decimal totalBalances = 0;

        foreach (var customer in customers)
        {
            Console.WriteLine($"Name: {customer.Name} | Balance Code: {customer.BalanceCode} | Final Balance: {customer.Balance}");
            totalBalances += customer.Balance;
        }

        Console.WriteLine("\nTransaction Totals:");
        Console.WriteLine("-------------------");
        Console.WriteLine($"Total Balances: {totalBalances}");
        Console.WriteLine($"Total Deposits: {totalDeposits}");
        Console.WriteLine($"Total Withdrawals: {totalWithdrawals}");
        Console.ResetColor();
    }
}

class Customer
{
    public string BalanceCode { get; set; }
    public string Name { get; set; }
    public decimal Balance { get; set; }

    public Customer(string balanceCode, string name, decimal initialBalance)
    {
        BalanceCode = balanceCode;
        Name = name;
        Balance = initialBalance;
    }
}