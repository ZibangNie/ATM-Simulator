namespace ATM;

public sealed class Account
{
    private readonly object sync = new();
    private readonly int pin;
    private readonly int accountNumber;
    private int balance;
    private int failedAttempts;
    private bool reserved;

    public Account(int balance, int pin, int accountNum)
    {
        this.balance = balance;
        this.pin = pin;
        accountNumber = accountNum;
    }

    public int getAccountNum() => accountNumber;

    public int getBalance()
    {
        lock (sync) return balance;
    }

    public bool decrementBalance(int amount)
    {
        lock (sync)
        {
            if (amount <= 0 || amount > balance) return false;
            balance -= amount;
            return true;
        }
    }

    internal LoginResult TryOpen(string enteredPin, bool exclusive, out int openingBalance)
    {
        lock (sync)
        {
            openingBalance = 0;
            if (failedAttempts >= 3) return LoginResult.Blocked;
            if (enteredPin != pin.ToString())
            {
                failedAttempts++;
                return failedAttempts >= 3 ? LoginResult.Blocked : LoginResult.Invalid;
            }

            failedAttempts = 0;
            if (reserved) return LoginResult.Busy;
            reserved = exclusive;
            openingBalance = balance;
            return LoginResult.Success;
        }
    }

    internal void ReleaseReservation()
    {
        lock (sync) reserved = false;
    }
}
