using System;
using System.Windows.Forms;

namespace ATM
{
    public partial class PinForm : Form
    {
        private readonly AtmMachine atmMachine;
        private readonly String accountNumber;

        public PinForm(AtmMachine atmMachine, String accountNumber)
        {
            this.atmMachine = atmMachine;
            this.accountNumber = accountNumber;
            InitializeComponent();
            TextBoxPin.UseSystemPasswordChar = true;
        }

        private void NumberButton_Click(object sender, EventArgs e)
        {
            TextBoxPin.Text += ((Button)sender).Text;
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            TextBoxPin.Text = "";
        }

        private void buttonEnter_Click(object sender, EventArgs e)
        {
            var result = atmMachine.SignIn(accountNumber, TextBoxPin.Text);
            TextBoxPin.Clear();
            if (result == LoginResult.Success)
            {
                DialogResult = DialogResult.OK;
                return;
            }

            MessageBox.Show(this, result switch
            {
                LoginResult.Busy => "This account is in use. Return the card at the other ATM and retry.",
                LoginResult.Blocked => "Account blocked. Restart this demo to reset the accounts.",
                _ => "Invalid account or PIN."
            }, "Sign-in failed");
        }

        private void PinForm_Load(object sender, EventArgs e)
        {

        }
    }
}
