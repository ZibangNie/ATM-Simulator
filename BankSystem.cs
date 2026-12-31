using System;
using System.Threading;
using System.Windows.Forms;

namespace ATM;

public partial class BankSystem : Form
{
    private readonly Account[] accounts = {
        new Account(300, 1111, 111111),
        new Account(750, 2222, 222222),
        new Account(3000, 3333, 333333)
    };
    private readonly CancellationTokenSource shutdown = new();
    private bool exclusive = true;
    private int running;

    public BankSystem() => InitializeComponent();

    private void Form1_Load(object sender, EventArgs e) { }
    private void buttonRace_Click(object sender, EventArgs e) => exclusive = false;
    private void buttonNonRace_Click(object sender, EventArgs e) => exclusive = true;
    private void buttonExit_Click(object sender, EventArgs e) => Close();

    private void buttonLaunchATM_Click(object sender, EventArgs e)
    {
        if (running != 0) return;
        buttonRace.Enabled = buttonNonRace.Enabled = buttonLaunchATM.Enabled = false;
        running = 2;
        var context = SynchronizationContext.Current!;
        var token = shutdown.Token;
        var mode = exclusive;
        for (int i = 1; i <= 2; i++)
        {
            int id = i;
            var worker = new Thread(() =>
            {
                try
                {
                    using var machine = new AtmMachine(accounts, mode);
                    using var window = new AccountForm(machine) { Text = $"ATM {id}" };
                    window.Shown += (_, _) => {
                        if (token.IsCancellationRequested) window.Close();
                    };
                    using var registration = token.Register(() =>
                    {
                        if (!window.IsHandleCreated || window.IsDisposed) return;
                        try { window.BeginInvoke(new Action(Application.ExitThread)); }
                        catch (InvalidOperationException) { /* Window already closed. */ }
                    });
                    if (!token.IsCancellationRequested) Application.Run(window);
                }
                finally
                {
                    context.Post(_ => TerminalClosed(), null);
                }
            }) { IsBackground = true };
            worker.SetApartmentState(ApartmentState.STA);
            worker.Start();
        }
    }

    private void TerminalClosed()
    {
        if (--running != 0) return;
        if (shutdown.IsCancellationRequested) Close();
        else buttonRace.Enabled = buttonNonRace.Enabled = buttonLaunchATM.Enabled = true;
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        if (e.Cancel) return;
        if (running > 0)
        {
            e.Cancel = true;
            shutdown.Cancel();
        }
        else shutdown.Dispose();
    }
}
