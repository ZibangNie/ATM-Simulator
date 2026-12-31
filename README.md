# ATM Simulator

Two ATM windows share three in-memory accounts. Start a session in each window, withdraw money in one and watch when the balance changes in the other. The C# Windows Forms app demonstrates how a local copy of shared data can go stale.

[Run on Windows](#run-on-windows) · [Try two sessions](#try-two-sessions) · [How a withdrawal works](#how-a-withdrawal-works) · [Known issues](#known-issues)

## Run on Windows

Install the **.NET 8 SDK** for Windows. Open a terminal in the directory containing [ComputerSystem2B.csproj](https://github.com/ZibangNie/ATM-Simulator/blob/main/ComputerSystem2B.csproj).

```powershell
dotnet build .\ComputerSystem2B.csproj
dotnet run --project .\ComputerSystem2B.csproj --no-build
```

Alternatively, open `ComputerSystem2B.sln` in Visual Studio with the **.NET desktop development** workload. Run the project from source. The first window should say **ATM Simulator** and offer two modes and a **START** button.

### Built-in accounts

[BankSystem.cs](https://github.com/ZibangNie/ATM-Simulator/blob/main/BankSystem.cs#L20-L27) initializes these fictional accounts every time the application starts. Enter the account number on the keypad, press **ENTER**, then do the same for the PIN.

| Account | PIN | Opening balance |
| --- | --- | ---: |
| `111111` | `1111` | 300 |
| `222222` | `2222` | 750 |
| `333333` | `3333` | 3,000 |

## Try two sessions

Select **DATA RACE**, then click **START** once. Sign in to account `111111` in both windows **before** withdrawing money. Call the first window A and the second B.

| Step | Action | What to look for |
| --- | --- | --- |
| 1 | In A, select **1 · Withdraw money**, then **2 · 20**. | A accumulates a pending withdrawal of 20. |
| 2 | Select **2 · Check balance** in both windows. | A should show 280. B still has its original copy of 300. |
| 3 | Go back to the options in A and choose **3 · Return card**. | A applies the pending withdrawal to the shared account. |
| 4 | Check B again. | B reads the balance it copied at sign-in. It can still show 300. |

For a second experiment, restart the app, choose **NON-DATA RACE** and sign in to the same account twice. The second PIN submission can pause until the first card is returned. This is the intended demonstration of waiting on a semaphore. The implementation has limitations described below.

## How a withdrawal works

```text
BankSystem                   ATM window A                  ATM window B
Shared balance 300  ───────► Local balance 300
                    └────────────────────────────────────► Local balance 300
                             Withdraw 20 → 280             Still reads 300
Shared balance 280  ◄─────── Return card
```

| Source | Responsibility |
| --- | --- |
| [BankSystem.cs](https://github.com/ZibangNie/ATM-Simulator/blob/main/BankSystem.cs) | Starts two threads with references to the same accounts. |
| [PinForm.cs](https://github.com/ZibangNie/ATM-Simulator/blob/main/PinForm.cs#L34-L54) | Checks the account and PIN, then copies the shared balance into the terminal. |
| [WithdrawMoneyForm.cs](https://github.com/ZibangNie/ATM-Simulator/blob/main/WithdrawMoneyForm.cs) | Deducts from the local copy and adds to the pending amount. |
| [OptionForm.cs](https://github.com/ZibangNie/ATM-Simulator/blob/main/OptionForm.cs#L40-L47) and [Account.cs](https://github.com/ZibangNie/ATM-Simulator/blob/main/Account.cs#L64-L75) | Attempt the shared debit at card return. |

## Known issues

> [!WARNING]
> Use the sample accounts only. A successful return value can accompany an unchanged balance. For example, starting from 300, `decrementBalance(300)` returns `true` and leaves 300 in the account.

- **Synchronization.** The second mode uses a single account marker and one semaphore for all accounts. Waiting happens on the terminal's UI thread. A paused window does not establish that concurrent access is correct.
- **Sign-in.** A rejected sign-in can still try to read a missing active account. Restart the demo if this occurs.
- **Exit.** The **EXIT** handler calls `Thread.Abort()`, which is unsupported on .NET 8. If the app stays open, stop the debugging session or terminate the demo process.

The account state lasts for the current process. Restarting restores the opening balances.
