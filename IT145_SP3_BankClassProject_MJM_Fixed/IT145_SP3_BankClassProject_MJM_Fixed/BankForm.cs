/*
 * Program: Bank Form
 * Purpose: To create an interface that allows the creation and manipulation of a bank account
 * Author: Thomas, Murdock
 * Date: 02/22/2026
 */

/*
 * Gen Comments From Thomas: 
 * 
 * ToDo:
 * clear display before new action
 * 
 * Control Property Changes:
 * -DisplayTextBox>Multiline>True
 * 
 * should be fixed - mjm
 * 
 */

using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace IT145_SP3_BankClassProject
{
    public partial class BankForm : Form
    {
        // Thomas: List to store references to bank accounts for easier sorting and access
        private List<BankAccount> accountsList = new List<BankAccount>();

        public BankForm()
        {
            InitializeComponent();
        }

        private void BankForm_Load(object sender, EventArgs e)
        {
            // Thomas: Hides account creation, transaction, and profile options on startup
            HideAccountCreation();
            HideTransaction();
            HideProfileOptions();

            AccountSelectCombo.Enabled = false;
            AccountSelectCombo.Visible = false;
        }

        #region Account Creation

        private void AccountCreateButton_Click(object sender, EventArgs e)
        {
            // Thomas: Shows or hides account creation menu
            if (!AccountBox.Visible)
                ShowAccountCreation();
            else
                HideAccountCreation();
        }

        private void AccountConfirmButton_Click(object sender, EventArgs e)
        {
            // Thomas: Validate input before creating account
            if (string.IsNullOrWhiteSpace(AccountBox.Text))
            {
                MessageBox.Show("Account name required.");
                return;
            }

            if (string.IsNullOrWhiteSpace(FirstNameBox.Text) || string.IsNullOrWhiteSpace(LastNameBox.Text))
            {
                MessageBox.Show("Owner name required.");
                return;
            }

            if (AgeNumeric.Value <= 0)
            {
                MessageBox.Show("Age must be greater than 0.");
                return;
            }

            string accountName = AccountBox.Text.Trim(); // Trim once and reuse for clean validation and storage. MJM

            if (AccountNameExists(accountName)) // Prevent duplicate account names (case-insensitive). MJM
            {
                MessageBox.Show("An account with that name already exists.");
                return;
            }

            // Thomas: Create Person and BankAccount objects
            var owner = new Person(FirstNameBox.Text.Trim(), LastNameBox.Text.Trim(), (int)AgeNumeric.Value); // Trim owner names before storing. MJM
            var newAccount = new BankAccount(accountName, owner); 

            // Thomas: Make initial deposit if > 0
            if (InitialDepositNumeric.Value > 0)
                newAccount.Deposit(InitialDepositNumeric.Value); // Pass decimal directly for money values. MJM

            // Thomas: Add account to list and ComboBox
            accountsList.Add(newAccount);
            AccountSelectCombo.Items.Add(newAccount);
            AccountSelectCombo.SelectedItem = newAccount;

            ClearAccountCreation();
            HideAccountCreation();

            RecentTransactionBox.AppendText("Account created.\r\n");
        }

        private void CancelCreationButton_Click(object sender, EventArgs e)
        {
            // Thomas: Clears and hides account creation controls
            ClearAccountCreation();
            HideAccountCreation();
            RecentTransactionBox.AppendText("Account creation cancelled.\r\n");
        }

        private void ClearAccountCreation()
        {
            // Thomas: Resets account creation controls
            AccountBox.Text = "";
            FirstNameBox.Text = "";
            LastNameBox.Text = "";
            AgeNumeric.Value = 0;
            InitialDepositNumeric.Value = 0;
        }

        private void ShowAccountCreation()
        {
            // Thomas: Shows and enables account creation controls
            AccountBox.Visible = AccountLabel.Visible = true;
            FirstNameBox.Visible = FirstNameLabel.Visible = true;
            LastNameBox.Visible = LastNameLabel.Visible = true;
            AgeNumeric.Visible = AgeLabel.Visible = true;
            InitialDepositNumeric.Visible = InitialDepoLabel.Visible = true;
            CancelCreationButton.Visible = AccountConfirmButton.Visible = true;

            AccountBox.Enabled = AccountLabel.Enabled = true;
            FirstNameBox.Enabled = FirstNameLabel.Enabled = true;
            LastNameBox.Enabled = LastNameLabel.Enabled = true;
            AgeNumeric.Enabled = AgeLabel.Enabled = true;
            InitialDepositNumeric.Enabled = InitialDepoLabel.Enabled = true;
            CancelCreationButton.Enabled = AccountConfirmButton.Enabled = true;
        }

        private void HideAccountCreation()
        {
            // Thomas: Hides and disables account creation controls
            AccountBox.Visible = AccountLabel.Visible = false;
            FirstNameBox.Visible = FirstNameLabel.Visible = false;
            LastNameBox.Visible = LastNameLabel.Visible = false;
            AgeNumeric.Visible = AgeLabel.Visible = false;
            InitialDepositNumeric.Visible = InitialDepoLabel.Visible = false;
            CancelCreationButton.Visible = AccountConfirmButton.Visible = false;

            AccountBox.Enabled = AccountLabel.Enabled = false;
            FirstNameBox.Enabled = FirstNameLabel.Enabled = false;
            LastNameBox.Enabled = LastNameLabel.Enabled = false;
            AgeNumeric.Enabled = AgeLabel.Enabled = false;
            InitialDepositNumeric.Enabled = InitialDepoLabel.Enabled = false;
            CancelCreationButton.Enabled = AccountConfirmButton.Enabled = false;
        }

        #endregion

        #region Account Selection & Profile

        private void SelectAccountButton_Click(object sender, EventArgs e)
        {
            // Thomas: Clears display and shows all accounts
            DisplayTextBox.Clear();

            if (accountsList.Count == 0)
            {
                DisplayTextBox.AppendText("No accounts created yet.\r\n"); // Helpful message when list is empty. MJM
                AccountSelectCombo.Enabled = false; // Keep selection disabled if there are no accounts. MJM
                AccountSelectCombo.Visible = false; 
                HideProfileOptions(); 
                return;
            }

            foreach (var account in accountsList)
            {
                DisplayTextBox.AppendText($"{account.AccountName} - {account.Owner.FullName}\r\n");
            }

            AccountSelectCombo.Enabled = true;
            AccountSelectCombo.Visible = true;

            // Thomas: Shows profile options (Transaction, Delete, Summary)
            ShowProfileOptions();
        }

        private void AccountDeleteButton_Click(object sender, EventArgs e)
        {
            // Thomas: Delete selected account after confirmation
            if (AccountSelectCombo.SelectedItem is not BankAccount selected)
            {
                MessageBox.Show("No account selected.");
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to delete {selected.AccountName}?",
                "Confirm Delete",
                MessageBoxButtons.YesNo
            );

            if (result == DialogResult.Yes)
            {
                accountsList.Remove(selected);
                AccountSelectCombo.Items.Remove(selected);
                AccountSelectCombo.SelectedIndex = -1;
                RecentTransactionBox.AppendText("Account deleted.\r\n");

                DisplayTextBox.Clear(); // Clear display so removed account summary/list does not linger. MJM

                if (accountsList.Count == 0)
                {
                    AccountSelectCombo.Enabled = false; // Disable controls when no accounts remain. MJM
                    AccountSelectCombo.Visible = false; 
                    HideProfileOptions(); 
                    HideTransaction(); 
                }
            }
        }

        private void AccountSummaryButton_Click(object sender, EventArgs e)
        {
            // Thomas: Displays summary of selected account
            if (AccountSelectCombo.SelectedItem is not BankAccount selected)
            {
                MessageBox.Show("No account selected.");
                return;
            }

            DisplayTextBox.Clear(); // Clear before writing summary so text does not stack. MJM
            DisplayTextBox.AppendText(
                $"Account: {selected.AccountName}\r\n" +
                $"Owner: {selected.Owner.FullName}\r\n" +
                $"Age: {selected.Owner.Age}\r\n" +
                $"Balance: {selected.Balance:C}\r\n"
            );
        }

        private void ShowProfileOptions()
        {
            // Thomas: Show buttons for account controls
            TransactionButton.Enabled = TransactionButton.Visible = true;
            AccountDeleteButton.Enabled = AccountDeleteButton.Visible = true;
            AccountSummaryButton.Enabled = AccountSummaryButton.Visible = true;
        }

        private void HideProfileOptions()
        {
            // Thomas: Hide account controls
            TransactionButton.Enabled = TransactionButton.Visible = false;
            AccountDeleteButton.Enabled = AccountDeleteButton.Visible = false;
            AccountSummaryButton.Enabled = AccountSummaryButton.Visible = false;
        }

        #endregion

        #region Transactions

        private void TransactionButton_Click(object sender, EventArgs e)
        {
            // Thomas: Show transaction controls
            ShowTransaction();
        }

        private void ShowTransaction()
        {
            // Thomas: Enables transaction controls
            DepositNumeric.Visible = DepositLabel.Visible = true;
            WithdrawNumeric.Visible = WithdrawLabel.Visible = true;
            ConfirmTransactionButton.Visible = true;

            DepositNumeric.Enabled = DepositLabel.Enabled = true;
            WithdrawNumeric.Enabled = WithdrawLabel.Enabled = true;
            ConfirmTransactionButton.Enabled = true;
        }

        private void HideTransaction()
        {
            // Thomas: Hides transaction controls
            DepositNumeric.Visible = DepositLabel.Visible = false;
            WithdrawNumeric.Visible = WithdrawLabel.Visible = false;
            ConfirmTransactionButton.Visible = false;

            DepositNumeric.Enabled = DepositLabel.Enabled = false;
            WithdrawNumeric.Enabled = WithdrawLabel.Enabled = false;
            ConfirmTransactionButton.Enabled = false;
        }

        private void ConfirmTransactionButton_Click(object sender, EventArgs e)
        {
            // Thomas: Performs deposit and withdrawal on selected account
            if (AccountSelectCombo.SelectedItem is not BankAccount selected)
            {
                MessageBox.Show("No account selected.");
                return;
            }

            decimal depositAmount = DepositNumeric.Value; // Store values once for clearer transaction messaging. MJM
            decimal withdrawAmount = WithdrawNumeric.Value; 
            bool depositSuccess = false;
            bool withdrawSuccess = false;

            if (depositAmount > 0)
                depositSuccess = selected.Deposit(depositAmount); // Pass decimal directly for money values. MJM

            if (withdrawAmount > 0)
                withdrawSuccess = selected.Withdraw(withdrawAmount); 

            if (depositAmount == 0 && withdrawAmount == 0)
            {
                RecentTransactionBox.AppendText("No transaction entered.\r\n"); // Avoid showing Failed when nothing was attempted. MJM
                return;
            }

            string depositText = depositAmount > 0
                ? (depositSuccess ? depositAmount.ToString("C") : "Failed")
                : "None"; // Show None when no deposit was attempted. MJM

            string withdrawText = withdrawAmount > 0
                ? (withdrawSuccess ? withdrawAmount.ToString("C") : "Failed")
                : "None"; // Show None when no withdrawal was attempted. MJM

            RecentTransactionBox.AppendText(
                $"Deposit: {depositText}, " +
                $"Withdraw: {withdrawText}\r\n"
            );

            DepositNumeric.Value = 0;
            WithdrawNumeric.Value = 0;
        }

        #endregion

        #region Exit Button

        private void ExitButton_Click(object sender, EventArgs e) // Thomas: Exits Application
        {
            Application.Exit();
        }

        #endregion

        #region KeyPress Validation

        private void AccountBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar)) // Allow spaces and numbers in account names. MJM
                e.Handled = true;
        }

        private void FirstNameBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar))
                e.Handled = true;
        }

        private void LastNameBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar))
                e.Handled = true;
        }

        private void AgeNumeric_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void InitialDepositNumeric_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void WithdrawNumeric_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void DepositNumeric_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        #endregion

        #region Helper Methods

        private bool AccountNameExists(string accountName)
        {
            foreach (var account in accountsList)
            {
                if (string.Equals(account.AccountName, accountName, StringComparison.OrdinalIgnoreCase))
                    return true;
            }

            return false;
        }

        #endregion

    }
}
