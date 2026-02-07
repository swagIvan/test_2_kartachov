using NUnit.Framework;
using SimpleProject;
using System;

namespace SimpleProject.Tests
{
    [TestFixture]
    public class BankAccountTests
    {
        private BankAccount _account;

        [SetUp]
        public void Setup()
        {
            _account = new BankAccount(100);
        }

        [Test]
        public void Deposit_WithPositiveAmount_ShouldIncreaseBalance()
        {
            _account.Deposit(50);
            Assert.That(_account.Balance, Is.EqualTo(150));
        }

        [Test]
        public void Withdraw_WithValidAmount_ShouldDecreaseBalance()
        {
            _account.Withdraw(30);
            Assert.That(_account.Balance, Is.EqualTo(70));
        }

        [Test]
        public void Withdraw_MoreThanBalance_ShouldThrowInvalidOperationException()
        {
            Assert.Throws<InvalidOperationException>(() => _account.Withdraw(200));
        }

        [Test]
        public void Deposit_WithZeroAmount_ShouldThrowArgumentException()
        {
            var ex = Assert.Throws<ArgumentException>(() => _account.Deposit(0));
            Assert.That(ex.Message, Does.Contain("Сумма пополнения должна быть положительной"));
        }

        [Test]
        public void Deposit_WithNegativeAmount_ShouldThrowArgumentException()
        {
            var ex = Assert.Throws<ArgumentException>(() => _account.Deposit(-10));
            Assert.That(ex.Message, Does.Contain("Сумма пополнения должна быть положительной"));
        }

        [Test]
        public void Withdraw_WithZeroAmount_ShouldThrowArgumentException()
        {
            var ex = Assert.Throws<ArgumentException>(() => _account.Withdraw(0));
            Assert.That(ex.Message, Does.Contain("Сумма снятия должна быть положительной"));
        }

        [Test]
        public void Withdraw_WithNegativeAmount_ShouldThrowArgumentException()
        {
            var ex = Assert.Throws<ArgumentException>(() => _account.Withdraw(-5));
            Assert.That(ex.Message, Does.Contain("Сумма снятия должна быть положительной"));
        }
    }
}