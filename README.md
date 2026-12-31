# ATM Simulator

Two ATM windows share three in-memory accounts. Start a session in each window, withdraw money in one and watch when the balance changes in the other. The C# Windows Forms app demonstrates how a local copy of shared data can go stale.

[Run on Windows](#run-on-windows) · [Try two sessions](#try-two-sessions) · [How a withdrawal works](#how-a-withdrawal-works) · [Regression tests](#regression-tests)

## Run on Windows

Install the **.NET 8 SDK** for Windows. Open a terminal in the directory containing [ComputerSystem2B.csproj](ComputerSystem2B.csproj).

```powershell
dotnet build .\ComputerSystem2B.csproj
dotnet run --project .\ComputerSystem2B.csproj --no-build
```

Alternatively, open `ComputerSystem2B.sln` in Visual Studio with the **.NET desktop development** workload. Run the project from source. The first window should say **ATM Simulator** and offer two modes and a **START** button.

### Built-in accounts

[BankSystem.cs](BankSystem.cs) initializes these fictional accounts every time the application starts. Enter the account number on the keypad, press **ENTER**, then do the same for the PIN.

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

For a second experiment, restart the app, choose **NON-DATA RACE** and sign in to the same account twice. The second terminal reports that the account is busy. Return the card in A, then retry the PIN in B to see the updated balance. Two different accounts can always be used in parallel. The default mode is **NON-DATA RACE**.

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
| [BankSystem.cs](BankSystem.cs) | Starts two threads with references to the same accounts. |
| [PinForm.cs](PinForm.cs) | Checks the account and PIN, then copies the shared balance into the terminal. |
| [WithdrawMoneyForm.cs](WithdrawMoneyForm.cs) | Deducts from the local copy and adds to the pending amount. |
| [OptionForm.cs](OptionForm.cs) and [Account.cs](Account.cs) | Attempt the shared debit at card return. |

[AtmMachine.cs](AtmMachine.cs) keeps one session per terminal. Returning a card checks the total pending amount against the current shared balance and applies it in one locked operation. Withdrawing the entire balance is allowed. If two pending withdrawals of 200 compete for 300 in **DATA RACE** mode, only the first return succeeds. The second displays a decline and the shared balance stays at 100.

Closing the options window discards pending withdrawals. Three consecutive incorrect PIN entries block that account until the demo restarts. Closing both terminals lets you choose a mode again. Restarting the app restores all opening balances.

## Regression tests

Run the account and session tests with the .NET 8 SDK on any supported OS. They use the same domain classes as the Windows app and do not open any windows.

```sh
dotnet run --project tests/AccountTests.csproj
```

The tests exercise sign-in, account reservation, cancellation, overdrafts, exact withdrawals and two terminals settling at the same time.
