using ATM;

static void Check(bool ok, string scenario)
{
    if (!ok) throw new Exception(scenario);
}

var accounts = new[] { new Account(300, 1111, 111111), new Account(750, 2222, 222222) };
using var a = new AtmMachine(accounts, true);
using var b = new AtmMachine(accounts, true);
Check(a.SignIn("0", "1111") == LoginResult.Invalid, "unknown account");
Check(a.SignIn("111111", "x") == LoginResult.Invalid && !a.TryWithdraw(1), "failed login");
Check(a.SignIn("111111", "1111") == LoginResult.Success, "first terminal");
Check(b.SignIn("111111", "1111") == LoginResult.Busy, "same account");
Check(b.SignIn("222222", "2222") == LoginResult.Success, "different account");
Check(b.ReturnCard() && !b.ReturnCard(), "return once");
Check(a.TryWithdraw(20) && !a.TryWithdraw(300) && !a.TryWithdraw(-20), "pending balance");
a.Cancel();
Check(b.SignIn("111111", "1111") == LoginResult.Success && b.LocalBalance == 300, "cancel");
Check(b.TryWithdraw(100) && b.TryWithdraw(100) && b.TryWithdraw(100), "withdraw all");
Check(!b.TryWithdraw(10) && b.ReturnCard() && accounts[0].getBalance() == 0, "exact debit");

var shared = new[] {new Account(300, 1111, 111111)};
using var x = new AtmMachine(shared, false);
using var y = new AtmMachine(shared, false);
Check(x.SignIn("111111","1111") == LoginResult.Success &&
      y.SignIn("111111","1111") == LoginResult.Success, "concurrent snapshots");
Check(x.TryWithdraw(200) && y.TryWithdraw(200), "independent pending amounts");
bool first = false, second = false;
Parallel.Invoke(() => first = x.ReturnCard(), () => second = y.ReturnCard());
Check(first != second && shared[0].getBalance() == 100, "atomic settlement");
Check(!shared[0].decrementBalance(400) && shared[0].getBalance() == 100, "overdraw");
foreach (var (amount, accepted, remaining) in new[] {
    (20, true, 280), (300, true, 0), (400, false, 300), (0, false, 300), (-20, false, 300)
})
{
    var account = new Account(300, 1111, 111111);
    Check(account.decrementBalance(amount) == accepted && account.getBalance() == remaining,
          $"direct debit {amount}");
}
using var blocked = new AtmMachine(shared, true);
Check(blocked.SignIn("111111", "0000") == LoginResult.Invalid, "invalid once");
Check(blocked.SignIn("111111", "0000") == LoginResult.Invalid, "invalid twice");
Check(blocked.SignIn("111111", "0000") == LoginResult.Blocked &&
      blocked.SignIn("111111", "1111") == LoginResult.Blocked, "lock after three failures");
using (var terminal = new AtmMachine(accounts, true))
{
    Check(terminal.SignIn("222222", "2222") == LoginResult.Success &&
          terminal.TryWithdraw(500), "pending debit at shutdown");
}
Check(a.SignIn("222222", "2222") == LoginResult.Success &&
      a.LocalBalance == 750, "release without debit on disposal");
Console.WriteLine("Account and terminal regression checks passed.");
