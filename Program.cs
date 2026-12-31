using System;
using System.Windows.Forms;
using ATM;

public static class Bank
{
    [STAThread]
    public static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new BankSystem());
    }
}
