using System;

namespace SOLID_LSP.AccountExample
{
    // ❌ BAD: Violates LSP - FixedDepositAccount throws exceptions
    namespace BadExample
    {
        public class Account
        {
            public string AccountNumber { get; set; } = "";
            public decimal Balance { get; protected set; }

            public virtual void Deposit(decimal amount)
            {
                Balance += amount;
                Console.WriteLine($"  → Deposited ${amount:F2}. New balance: ${Balance:F2}");
            }

            public virtual void Withdraw(decimal amount)
            {
                if (amount <= Balance)
                {
                    Balance -= amount;
                    Console.WriteLine($"  → Withdrew ${amount:F2}. New balance: ${Balance:F2}");
                }
                else
                {
                    throw new InvalidOperationException("Insufficient funds");
                }
            }
        }

        // LSP VIOLATION: Can't withdraw but inherits Withdraw method
        public class FixedDepositAccount : Account
        {
            public DateTime MaturityDate { get; set; }

            public override void Withdraw(decimal amount)
            {
                throw new InvalidOperationException("Cannot withdraw from fixed deposit before maturity!");
            }
        }
    }

    // ✅ GOOD: Respects LSP - Proper abstraction and separation
    namespace GoodExample
    {
        public abstract class Account
        {
            public string AccountNumber { get; set; } = "";
            public decimal Balance { get; protected set; }
            public abstract bool CanWithdraw { get; }

            public void Deposit(decimal amount)
            {
                Balance += amount;
                Console.WriteLine($"  → Deposited ${amount:F2}. New balance: ${Balance:F2}");
            }
        }

        public class SavingsAccount : Account
        {
            public override bool CanWithdraw => true;

            public void Withdraw(decimal amount)
            {
                if (amount <= Balance)
                {
                    Balance -= amount;
                    Console.WriteLine($"  → Withdrew ${amount:F2}. New balance: ${Balance:F2}");
                }
                else
                {
                    throw new InvalidOperationException("Insufficient funds");
                }
            }
        }

        public class FixedDepositAccount : Account
        {
            public DateTime MaturityDate { get; set; }

            public override bool CanWithdraw => DateTime.Now >= MaturityDate;

            public void WithdrawIfMature(decimal amount)
            {
                if (!CanWithdraw)
                {
                    Console.WriteLine($"  ⚠️  Cannot withdraw until {MaturityDate:yyyy-MM-dd}");
                    return;
                }

                if (amount <= Balance)
                {
                    Balance -= amount;
                    Console.WriteLine($"  → Withdrew ${amount:F2}. New balance: ${Balance:F2}");
                }
                else
                {
                    Console.WriteLine("  ⚠️  Insufficient funds");
                }
            }
        }
    }

    public static class AccountDemo
    {
        public static void RunBadExample()
        {
            Console.WriteLine("\n❌ BAD Example - LSP Violation:");

            BadExample.Account account = new BadExample.FixedDepositAccount
            {
                AccountNumber = "FD001",
                MaturityDate = DateTime.Now.AddYears(1)
            };

            account.Deposit(10000);

            try
            {
                Console.WriteLine("\n  Attempting withdrawal...");
                account.Withdraw(1000); // Will throw exception!
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"  ❌ ERROR: {ex.Message}");
            }

            Console.WriteLine("\n⚠️  Problem: Code expecting Account crashes with FixedDepositAccount!");
        }

        public static void RunGoodExample()
        {
            Console.WriteLine("\n✅ GOOD Example - LSP Respected:");

            // Savings account
            Console.WriteLine("\nSavings Account:");
            var savings = new GoodExample.SavingsAccount
            {
                AccountNumber = "SAV001"
            };
            savings.Deposit(5000);
            Console.WriteLine($"  Can withdraw: {savings.CanWithdraw}");
            savings.Withdraw(1000);

            // Fixed deposit account (not yet mature)
            Console.WriteLine("\nFixed Deposit Account (immature):");
            var fixedDeposit = new GoodExample.FixedDepositAccount
            {
                AccountNumber = "FD001",
                MaturityDate = DateTime.Now.AddYears(1)
            };
            fixedDeposit.Deposit(10000);
            Console.WriteLine($"  Can withdraw: {fixedDeposit.CanWithdraw}");
            fixedDeposit.WithdrawIfMature(1000);

            // Fixed deposit account (mature)
            Console.WriteLine("\nFixed Deposit Account (mature):");
            var matureDeposit = new GoodExample.FixedDepositAccount
            {
                AccountNumber = "FD002",
                MaturityDate = DateTime.Now.AddDays(-1) // Already matured
            };
            matureDeposit.Deposit(10000);
            Console.WriteLine($"  Can withdraw: {matureDeposit.CanWithdraw}");
            matureDeposit.WithdrawIfMature(1000);

            Console.WriteLine("\n✓ No unexpected exceptions! Clients can check CanWithdraw before attempting.");
        }
    }
}
