using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ATM
{
    public partial class AccountForm : Form
    {

        private readonly AtmMachine atmMachine;

        public AccountForm(AtmMachine atmMachine)
        {
            this.atmMachine = atmMachine;
            InitializeComponent();
        }

        private void AccountForm_Load(object sender, EventArgs e)
        {

        }

        private void NumberButton_Click(object sender, EventArgs e)
        {
            TextBoxAcc.Text += ((Button)sender).Text;
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            TextBoxAcc.Text = "";
        }

        private void buttonEnter_Click(object sender, EventArgs e)
        {
            using var pin = new PinForm(atmMachine, TextBoxAcc.Text.Trim());
            TextBoxAcc.Clear();
            try
            {
                if (pin.ShowDialog(this) != DialogResult.OK) return;
                using var options = new OptionForm(atmMachine);
                options.ShowDialog(this);
            }
            finally
            {
                // Closing the options window also ends the session.
                atmMachine.Cancel();
            }
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void TextBoxAcc_TextChanged(object sender, EventArgs e)
        {

        }

        /*public string getAccountNumber()
        {
            return TextBoxAcc.Text;
        }*/
    }
}
