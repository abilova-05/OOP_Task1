using ConsoleApp8;

// 1. İcra olunan kodlar HƏMİŞƏ ən yuxarıda olmalıdır:
BankAccount account = new BankAccount("Əli", 1001, 500);
account.Deposit(200);
account.Withdraw(100);

Console.WriteLine($"Balans: {account.Balance} AZN");

// 2. Sinif və namespace isə həmişə aşağıda qalmalıdır:
namespace ConsoleApp8
{
    internal class BankAccount
    {
        private string accountHolder;
        private readonly int accountNumber;
        private decimal balance;

        public string AccountHolder
        {
            get { return accountHolder; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    accountHolder = value;
                }
            }
        }

        public int AccountNumber
        {
            get { return accountNumber; }
        }

        public decimal Balance
        {
            get => balance;
        }

        public BankAccount(string accountHolder, int accountNumber, decimal balance)
        {
            this.accountNumber = accountNumber;
            this.balance = balance < 0 ? 0 : balance;
            AccountHolder = accountHolder;
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Mədaxil edilən məbləğ 0-dan böyük olmalıdır.");
            }
            balance += amount;
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Məxaric edilən məbləğ 0-dan böyük olmalıdır.");
            }

            if (amount > balance)
            {
                throw new InvalidOperationException("Balansda kifayət qədər vəsait yoxdur.");
            }

            balance -= amount;
        }
    }
}