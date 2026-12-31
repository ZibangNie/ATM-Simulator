using System;
using System.Windows.Forms;

namespace ATM;

public partial class OptionForm : Form
{
    private readonly AtmMachine machine;
    public OptionForm(AtmMachine atmMachine)
    {
        machine = atmMachine;
        InitializeComponent();
        textBox1.ReadOnly = true;
        textBox1.Clear();
    }

    private void button1_Click(object sender, EventArgs e)
    {
        int before = machine.LocalBalance;
        using var withdrawal = new WithdrawMoneyForm(machine);
        if (withdrawal.ShowDialog(this) == DialogResult.OK)
            textBox1.AppendText($"{before} -> {machine.LocalBalance}{Environment.NewLine}");
    }

    private void button2_Click(object sender, EventArgs e)
    {
        using var balance = new BalanceForm(machine);
        balance.ShowDialog(this);
    }

    private void button3_Click(object sender, EventArgs e)
    {
        bool accepted = machine.ReturnCard();
        MessageBox.Show(this, accepted ? "Card returned. Goodbye!"
            : "Balance changed. The pending withdrawal was declined. No debit was made.",
            accepted ? "Session complete" : "Withdrawal declined");
        Close();
    }

    private void InvalidOption_Click(object sender, EventArgs e) =>
        MessageBox.Show(this, "Choose option 1, 2 or 3.", "Invalid option");
    private void OptionForm_Load(object sender, EventArgs e) { }
    private void labelOptions_Click(object sender, EventArgs e) { }
    private void labelChooseOption_Click(object sender, EventArgs e) { }
    private void textBox1_TextChanged_1(object sender, EventArgs e) { }
}
