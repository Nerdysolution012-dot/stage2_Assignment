using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace stage2_Assignment.Classess;

public class BankAccount
{
    private double _balance;
    public double Balance { get { return _balance; } }
    public string AccountHolder { get; private set; }

    public BankAccount(string owner, double openingBalance)
    {

        AccountHolder = owner;
        _balance = openingBalance;
    }

    public void Deposit(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Deposit amount must be greater than zero.");

        }

        _balance += amount;
    }

    public bool Withdraw(double amount)
    {
        if (amount <= 0)
        {
            return false;
        }

        if (amount > _balance)
        {
            return false;
        }

        _balance -= amount;

        return true;
    }

    public void PrintStatement()
    {
        Console.WriteLine($"Owner: {AccountHolder}");
        Console.WriteLine($"Current balance: {Balance:N2}");
    }
}



