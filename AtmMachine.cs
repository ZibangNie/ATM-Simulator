using System;

namespace ATM;

public enum LoginResult { Success, Invalid, Blocked, Busy }

// Each terminal owns its own session. Only Account is shared between UI threads.
public sealed class AtmMachine : IDisposable
{
    private readonly Account[] accounts;
    private readonly bool exclusive;
    private Account? active;
    private int pending;
    public int LocalBalance { get; private set; }

    public AtmMachine(Account[] accounts, bool exclusive)
    {
        this.accounts = accounts;
        this.exclusive = exclusive;
    }

    public LoginResult SignIn(string number, string pin)
    {
        if (active != null) return LoginResult.Busy;
        var account = Array.Find(accounts, a => a.getAccountNum().ToString() == number);
        if (account == null) return LoginResult.Invalid;
        var result = account.TryOpen(pin, exclusive, out int opening);
        if (result == LoginResult.Success)
        {
            active = account;
            LocalBalance = opening;
            pending = 0;
        }
        return result;
    }

    public bool TryWithdraw(int amount)
    {
        if (active == null || amount <= 0 || amount > LocalBalance) return false;
        pending += amount;
        LocalBalance -= amount;
        return true;
    }

    public bool ReturnCard()
    {
        if (active == null) return false;
        try
        {
            // A second terminal may have committed since this snapshot was taken.
            return pending == 0 || active.decrementBalance(pending);
        }
        finally { Cancel(); }
    }

    public void Cancel()
    {
        if (exclusive) active?.ReleaseReservation();
        active = null;
        pending = 0;
        LocalBalance = 0;
    }

    public void Dispose() => Cancel();
}
