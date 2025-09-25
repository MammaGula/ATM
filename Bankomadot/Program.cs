using System;

class Bankomaten
{
    static void Main()
    {
        const int CORRECTPIN = 1234;
        int balance = 100000; 
        int attempts = 0;
        bool loggedIn = false;

        Console.WriteLine("Welcome to Bank Account!");

        while (attempts < 3 && !loggedIn)
        {
            Console.Write("Enter your PIN-code: ");
            int inputPin = int.Parse (Console.ReadLine());

            if (inputPin == CORRECTPIN)
            {
                loggedIn = true;
                Console.WriteLine("Login successful!\n");
            }
            else
            {
                attempts++;
                Console.WriteLine($"Wrong PIN-code, Try again!. Attempts left: {3 - attempts}");
            }
        }

        if (!loggedIn)
        {
            Console.WriteLine("Too many incorrect attempts, End program");
            return;
        }

        bool running = true;
        while (running)
        {
            Console.WriteLine("\nSelect one alternative:");
            Console.WriteLine("1. Deposit");
            Console.WriteLine("2. Withdraw");
            Console.WriteLine("3. Check Balance");
            Console.WriteLine("4. Log out");

            Console.Write("Choice: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Amount to deposit: ");
                    if (int.TryParse(Console.ReadLine(), out int deposit) && deposit  >0)
                    {
                        balance += deposit;
                        Console.WriteLine($"You have deposited {deposit} kr. New balance: {balance} kr");
                    }
                    else
                    {
                        Console.WriteLine("Invalid amount");
                    }
                    break;

                case "2":
                    Console.Write("Amount to withdraw: ");
                    if (int.TryParse(Console.ReadLine(), out int withdraw) && balance >= withdraw && withdraw >0)
                    {
                        if (withdraw <= balance)
                        {
                            balance -= withdraw;
                            Console.WriteLine($"You have withdrawn {withdraw} kr. New balance: {balance} kr");
                        }
                        else
                        {
                            Console.WriteLine("Invalid amount");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid amount");
                    }
                    break;

                case "3":
                    Console.WriteLine($"Current balance: {balance} kr");
                    break;

                case "4":
                    Console.WriteLine("You have logged out. Thank you for using the service");
                    running = false;
                    break;

                default:
                    Console.WriteLine("Invalid choice, Try again!");
                    break;
            }
        }

        Console.ReadKey();
    }
}
