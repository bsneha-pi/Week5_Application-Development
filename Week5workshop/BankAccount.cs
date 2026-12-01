namespace Week5workshop;

using System;

public class BankAccount
{
    private string accountNumber;
    private double balance;

    public string AccountNumber
    {
        get { return accountNumber; }
    }

    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value > 0)
            {
                balance = value;
            }
        }
    }

    public BankAccount(string accountNumber, double balance)
    {
        this.accountNumber = accountNumber;

        if (balance > 0)
        {
            this.balance = balance;
        }
        else
        {
            throw new ArgumentException("Balance must be positive.");
        }
    }

    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            balance += amount;
            Console.WriteLine("Deposit successful.");
        }
        else
        {
            Console.WriteLine("Invalid deposit amount.");
        }
    }

    public void Withdraw(double amount)
    {
        if (amount > 0 && amount <= balance)
        {
            balance -= amount;
            Console.WriteLine("Withdrawal successful.");
        }
        else
        {
            Console.WriteLine("Invalid withdrawal amount.");
        }
    }
}

