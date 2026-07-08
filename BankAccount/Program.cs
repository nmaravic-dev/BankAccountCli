class BankAccount
{
    private decimal balance = 0;
    private List<string> transactionHistory = new List<string>();
    public void Deposit(decimal log)
    {
        balance += log;
        transactionHistory.Add($"Deposited {log}");
    }
    public void Withdraw(decimal log)
    {
        if (log > balance)
        {
            Console.WriteLine("Insufficient funds");
            transactionHistory.Add($"Insufficient funds. You tried to withdraw:{log}");

        }
        else
        {

            balance -= log;
            transactionHistory.Add($"Withdrawn {log}");
        }
    }
    public decimal GetBalance()
    {
        return balance;
    }
    public void PrintHistory()
    {
        foreach (string history in transactionHistory)
        {
            Console.WriteLine(history);
        }
    }
    public void ClearHistory()
    {
        transactionHistory.Clear();
    }
}

class Program
{
    public static void Main(string[] args)
    {

        BankAccount account = new BankAccount();
        bool input = true;

        while (input)
        {

            Console.WriteLine("What do you want to do: 1.Deposit, 2.Withdraw, 3.See balance, 4.See history log or 5.Clear history");
            int choice = Convert.ToInt32(Console.ReadLine());
            switch (choice)
            {
                case 1:
                    Console.WriteLine("Enter amount: ");
                    account.Deposit(Convert.ToDecimal(Console.ReadLine()));
                    break;

                case 2:
                    Console.WriteLine("Enter amount: ");
                    account.Withdraw(Convert.ToDecimal(Console.ReadLine()));
                    break;

                case 3:
                    Console.WriteLine("You have: " + account.GetBalance());
                    break;

                case 4:
                    Console.WriteLine("History log");
                    account.PrintHistory();
                    break;

                case 5:
                    Console.WriteLine("Are you sure?");
                    string confirmation = Console.ReadLine().ToLower();
                    if (confirmation == "yes")
                    {
                        Console.WriteLine("History cleared");
                        account.ClearHistory();
                    }
                    else
                    {
                        Console.WriteLine("Canceled");
                    }
                    break;


                default:
                    Console.WriteLine("Invalid command");
                    break;
            }
            Console.WriteLine("Do you wanna continue");
            List<string> exit = new() { "no", "n", "exit" };
            string decision = Console.ReadLine().ToLower();
            if (exit.Contains(decision))
            {
                Console.WriteLine("Thank you, come again");
                input = false;

            }
            else
            {
                input = true;
            }

        }

    }
}


