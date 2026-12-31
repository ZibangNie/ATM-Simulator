using System;
using System.Windows.Forms;

namespace ATM;

public partial class WithdrawMoneyForm : Form
{
    private readonly AtmMachine machine;

    public WithdrawMoneyForm(AtmMachine atmMachine)
    {
        machine = atmMachine;
        InitializeComponent();
    }

    private void Withdraw(int amount)
    {
        if (machine.TryWithdraw(amount)) DialogResult = DialogResult.OK;
        else MessageBox.Show(this, "Not enough funds in this session.", "Withdrawal declined");
    }

    private void buttonCancel_Click(object sender, EventArgs e) => Close();
    private void button1_Click(object sender, EventArgs e) => Withdraw(10);
    private void button2_Click(object sender, EventArgs e) => Withdraw(20);
    private void button3_Click(object sender, EventArgs e) => Withdraw(40);
    private void button4_Click(object sender, EventArgs e) => Withdraw(100);
    private void button5_Click(object sender, EventArgs e) => Withdraw(500);
    private void labelAmountOptions_Click(object sender, EventArgs e) { }
}
