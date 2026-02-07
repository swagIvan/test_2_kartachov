using System;
namespace SimpleProject
{
    public class BankAccount
    {
        public double Balance { get; private set; }

        public BankAccount(double initialBalance)
        {
            if (initialBalance < 0)
            {
                throw new ArgumentException("Начальный баланс не может быть отрицательным", nameof(initialBalance));
            }
            Balance = initialBalance;
        }

        public void Deposit(double amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Сумма пополнения должна быть положительной", nameof(amount));
            }
            Balance += amount;
        }

        public void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Сумма снятия должна быть положительной", nameof(amount));
            }
            if (Balance < amount)
            {
                throw new InvalidOperationException("Недостаточно средств на счете");
            }
            Balance -= amount;
        }
    }
}