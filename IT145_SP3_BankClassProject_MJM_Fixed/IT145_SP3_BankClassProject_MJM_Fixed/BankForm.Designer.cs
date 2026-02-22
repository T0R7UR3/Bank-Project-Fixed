namespace IT145_SP3_BankClassProject
{
    partial class BankForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            AccountCreateButton = new Button();
            ExitButton = new Button();
            AccountDeleteButton = new Button();
            AccountConfirmButton = new Button();
            LastNameBox = new TextBox();
            FirstNameBox = new TextBox();
            FirstNameLabel = new Label();
            LastNameLabel = new Label();
            AgeLabel = new Label();
            InitialDepoLabel = new Label();
            CancelCreationButton = new Button();
            SelectAccountButton = new Button();
            AccountSelectCombo = new ComboBox();
            AccountBox = new TextBox();
            AccountLabel = new Label();
            DisplayTextBox = new TextBox();
            WithdrawLabel = new Label();
            DepositLabel = new Label();
            ConfirmTransactionButton = new Button();
            TransactionButton = new Button();
            AccountSummaryButton = new Button();
            RecentTransactionBox = new TextBox();
            label1 = new Label();
            label2 = new Label();
            DepositNumeric = new NumericUpDown();
            WithdrawNumeric = new NumericUpDown();
            AgeNumeric = new NumericUpDown();
            InitialDepositNumeric = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)DepositNumeric).BeginInit();
            ((System.ComponentModel.ISupportInitialize)WithdrawNumeric).BeginInit();
            ((System.ComponentModel.ISupportInitialize)AgeNumeric).BeginInit();
            ((System.ComponentModel.ISupportInitialize)InitialDepositNumeric).BeginInit();
            SuspendLayout();
            // 
            // AccountCreateButton
            // 
            AccountCreateButton.Location = new Point(12, 54);
            AccountCreateButton.Name = "AccountCreateButton";
            AccountCreateButton.Size = new Size(150, 33);
            AccountCreateButton.TabIndex = 0;
            AccountCreateButton.Text = "&Create Account";
            AccountCreateButton.UseVisualStyleBackColor = true;
            AccountCreateButton.Click += AccountCreateButton_Click;
            // 
            // ExitButton
            // 
            ExitButton.Location = new Point(726, 512);
            ExitButton.Name = "ExitButton";
            ExitButton.Size = new Size(94, 29);
            ExitButton.TabIndex = 2;
            ExitButton.Text = "&Exit";
            ExitButton.UseVisualStyleBackColor = true;
            ExitButton.Click += ExitButton_Click;
            // 
            // AccountDeleteButton
            // 
            AccountDeleteButton.Location = new Point(201, 152);
            AccountDeleteButton.Name = "AccountDeleteButton";
            AccountDeleteButton.Size = new Size(150, 33);
            AccountDeleteButton.TabIndex = 4;
            AccountDeleteButton.Text = "&Delete Account";
            AccountDeleteButton.UseVisualStyleBackColor = true;
            AccountDeleteButton.Click += AccountDeleteButton_Click;
            // 
            // AccountConfirmButton
            // 
            AccountConfirmButton.Location = new Point(201, 508);
            AccountConfirmButton.Name = "AccountConfirmButton";
            AccountConfirmButton.Size = new Size(150, 33);
            AccountConfirmButton.TabIndex = 5;
            AccountConfirmButton.Text = "Confirm Creation";
            AccountConfirmButton.UseVisualStyleBackColor = true;
            AccountConfirmButton.Click += AccountConfirmButton_Click;
            // 
            // LastNameBox
            // 
            LastNameBox.Location = new Point(201, 409);
            LastNameBox.Name = "LastNameBox";
            LastNameBox.Size = new Size(150, 27);
            LastNameBox.TabIndex = 7;
            LastNameBox.KeyPress += LastNameBox_KeyPress;
            // 
            // FirstNameBox
            // 
            FirstNameBox.Location = new Point(201, 376);
            FirstNameBox.Name = "FirstNameBox";
            FirstNameBox.Size = new Size(150, 27);
            FirstNameBox.TabIndex = 8;
            FirstNameBox.KeyPress += FirstNameBox_KeyPress;
            // 
            // FirstNameLabel
            // 
            FirstNameLabel.AutoSize = true;
            FirstNameLabel.Font = new Font("Segoe UI", 11F);
            FirstNameLabel.Location = new Point(93, 378);
            FirstNameLabel.Name = "FirstNameLabel";
            FirstNameLabel.Size = new Size(102, 25);
            FirstNameLabel.TabIndex = 9;
            FirstNameLabel.Text = "First Name";
            // 
            // LastNameLabel
            // 
            LastNameLabel.AutoSize = true;
            LastNameLabel.Font = new Font("Segoe UI", 11F);
            LastNameLabel.Location = new Point(95, 411);
            LastNameLabel.Name = "LastNameLabel";
            LastNameLabel.Size = new Size(100, 25);
            LastNameLabel.TabIndex = 10;
            LastNameLabel.Text = "Last Name";
            // 
            // AgeLabel
            // 
            AgeLabel.AutoSize = true;
            AgeLabel.Font = new Font("Segoe UI", 11F);
            AgeLabel.Location = new Point(150, 444);
            AgeLabel.Name = "AgeLabel";
            AgeLabel.Size = new Size(45, 25);
            AgeLabel.TabIndex = 11;
            AgeLabel.Text = "Age";
            // 
            // InitialDepoLabel
            // 
            InitialDepoLabel.AutoSize = true;
            InitialDepoLabel.Font = new Font("Segoe UI", 11F);
            InitialDepoLabel.Location = new Point(67, 477);
            InitialDepoLabel.Name = "InitialDepoLabel";
            InitialDepoLabel.Size = new Size(128, 25);
            InitialDepoLabel.TabIndex = 12;
            InitialDepoLabel.Text = "Initial Deposit";
            // 
            // CancelCreationButton
            // 
            CancelCreationButton.Location = new Point(45, 508);
            CancelCreationButton.Name = "CancelCreationButton";
            CancelCreationButton.Size = new Size(150, 33);
            CancelCreationButton.TabIndex = 13;
            CancelCreationButton.Text = "Cancel Creation";
            CancelCreationButton.UseVisualStyleBackColor = true;
            CancelCreationButton.Click += CancelCreationButton_Click;
            // 
            // SelectAccountButton
            // 
            SelectAccountButton.Location = new Point(12, 12);
            SelectAccountButton.Name = "SelectAccountButton";
            SelectAccountButton.Size = new Size(150, 33);
            SelectAccountButton.TabIndex = 14;
            SelectAccountButton.Text = "&Select Account";
            SelectAccountButton.UseVisualStyleBackColor = true;
            SelectAccountButton.Click += SelectAccountButton_Click;
            // 
            // AccountSelectCombo
            // 
            AccountSelectCombo.FormattingEnabled = true;
            AccountSelectCombo.Location = new Point(201, 15);
            AccountSelectCombo.Name = "AccountSelectCombo";
            AccountSelectCombo.Size = new Size(150, 28);
            AccountSelectCombo.TabIndex = 16;
            // 
            // AccountBox
            // 
            AccountBox.Location = new Point(201, 343);
            AccountBox.Name = "AccountBox";
            AccountBox.Size = new Size(150, 27);
            AccountBox.TabIndex = 17;
            AccountBox.KeyPress += AccountBox_KeyPress;
            // 
            // AccountLabel
            // 
            AccountLabel.AutoSize = true;
            AccountLabel.Font = new Font("Segoe UI", 11F);
            AccountLabel.Location = new Point(59, 345);
            AccountLabel.Name = "AccountLabel";
            AccountLabel.Size = new Size(136, 25);
            AccountLabel.TabIndex = 18;
            AccountLabel.Text = "Account Name";
            // 
            // DisplayTextBox
            // 
            DisplayTextBox.BackColor = SystemColors.ControlDark;
            DisplayTextBox.Location = new Point(412, 32);
            DisplayTextBox.Multiline = true;
            DisplayTextBox.Name = "DisplayTextBox";
            DisplayTextBox.ScrollBars = ScrollBars.Vertical;
            DisplayTextBox.Size = new Size(201, 394);
            DisplayTextBox.TabIndex = 0;
            // 
            // WithdrawLabel
            // 
            WithdrawLabel.AutoSize = true;
            WithdrawLabel.Font = new Font("Segoe UI", 11F);
            WithdrawLabel.Location = new Point(12, 180);
            WithdrawLabel.Name = "WithdrawLabel";
            WithdrawLabel.Size = new Size(94, 25);
            WithdrawLabel.TabIndex = 19;
            WithdrawLabel.Text = "Withdraw";
            // 
            // DepositLabel
            // 
            DepositLabel.AutoSize = true;
            DepositLabel.Font = new Font("Segoe UI", 11F);
            DepositLabel.Location = new Point(12, 122);
            DepositLabel.Name = "DepositLabel";
            DepositLabel.Size = new Size(76, 25);
            DepositLabel.TabIndex = 20;
            DepositLabel.Text = "Deposit";
            // 
            // ConfirmTransactionButton
            // 
            ConfirmTransactionButton.Location = new Point(12, 240);
            ConfirmTransactionButton.Name = "ConfirmTransactionButton";
            ConfirmTransactionButton.Size = new Size(150, 33);
            ConfirmTransactionButton.TabIndex = 23;
            ConfirmTransactionButton.Text = "Confirm Transaction";
            ConfirmTransactionButton.UseVisualStyleBackColor = true;
            ConfirmTransactionButton.Click += ConfirmTransactionButton_Click;
            // 
            // TransactionButton
            // 
            TransactionButton.Location = new Point(201, 113);
            TransactionButton.Name = "TransactionButton";
            TransactionButton.Size = new Size(150, 33);
            TransactionButton.TabIndex = 24;
            TransactionButton.Text = "Start Transaction";
            TransactionButton.UseVisualStyleBackColor = true;
            TransactionButton.Click += TransactionButton_Click;
            // 
            // AccountSummaryButton
            // 
            AccountSummaryButton.Location = new Point(201, 74);
            AccountSummaryButton.Name = "AccountSummaryButton";
            AccountSummaryButton.Size = new Size(150, 33);
            AccountSummaryButton.TabIndex = 26;
            AccountSummaryButton.Text = "Account Summary";
            AccountSummaryButton.UseVisualStyleBackColor = true;
            AccountSummaryButton.Click += AccountSummaryButton_Click;
            // 
            // RecentTransactionBox
            // 
            RecentTransactionBox.BackColor = SystemColors.ControlDark;
            RecentTransactionBox.Location = new Point(619, 32);
            RecentTransactionBox.Multiline = true;
            RecentTransactionBox.Name = "RecentTransactionBox";
            RecentTransactionBox.ScrollBars = ScrollBars.Vertical;
            RecentTransactionBox.Size = new Size(201, 394);
            RecentTransactionBox.TabIndex = 27;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F);
            label1.Location = new Point(412, 4);
            label1.Name = "label1";
            label1.Size = new Size(151, 25);
            label1.TabIndex = 28;
            label1.Text = "Account Display:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11F);
            label2.Location = new Point(619, 4);
            label2.Name = "label2";
            label2.Size = new Size(72, 25);
            label2.TabIndex = 29;
            label2.Text = "Recent:";
            // 
            // DepositNumeric
            // 
            DepositNumeric.Location = new Point(12, 150);
            DepositNumeric.Name = "DepositNumeric";
            DepositNumeric.Size = new Size(150, 27);
            DepositNumeric.TabIndex = 30;
            // 
            // WithdrawNumeric
            // 
            WithdrawNumeric.Location = new Point(12, 211);
            WithdrawNumeric.Name = "WithdrawNumeric";
            WithdrawNumeric.Size = new Size(150, 27);
            WithdrawNumeric.TabIndex = 31;
            // 
            // AgeNumeric
            // 
            AgeNumeric.Location = new Point(201, 441);
            AgeNumeric.Name = "AgeNumeric";
            AgeNumeric.Size = new Size(150, 27);
            AgeNumeric.TabIndex = 32;
            // 
            // InitialDepositNumeric
            // 
            InitialDepositNumeric.Location = new Point(201, 474);
            InitialDepositNumeric.Name = "InitialDepositNumeric";
            InitialDepositNumeric.Size = new Size(150, 27);
            InitialDepositNumeric.TabIndex = 33;
            // 
            // BankForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(832, 553);
            Controls.Add(InitialDepositNumeric);
            Controls.Add(AgeNumeric);
            Controls.Add(WithdrawNumeric);
            Controls.Add(DepositNumeric);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(RecentTransactionBox);
            Controls.Add(AccountSummaryButton);
            Controls.Add(TransactionButton);
            Controls.Add(ConfirmTransactionButton);
            Controls.Add(DepositLabel);
            Controls.Add(WithdrawLabel);
            Controls.Add(DisplayTextBox);
            Controls.Add(AccountLabel);
            Controls.Add(AccountBox);
            Controls.Add(AccountSelectCombo);
            Controls.Add(SelectAccountButton);
            Controls.Add(CancelCreationButton);
            Controls.Add(InitialDepoLabel);
            Controls.Add(AgeLabel);
            Controls.Add(LastNameLabel);
            Controls.Add(FirstNameLabel);
            Controls.Add(FirstNameBox);
            Controls.Add(LastNameBox);
            Controls.Add(AccountConfirmButton);
            Controls.Add(AccountDeleteButton);
            Controls.Add(ExitButton);
            Controls.Add(AccountCreateButton);
            Name = "BankForm";
            Text = "Bank Form";
            Load += BankForm_Load;
            ((System.ComponentModel.ISupportInitialize)DepositNumeric).EndInit();
            ((System.ComponentModel.ISupportInitialize)WithdrawNumeric).EndInit();
            ((System.ComponentModel.ISupportInitialize)AgeNumeric).EndInit();
            ((System.ComponentModel.ISupportInitialize)InitialDepositNumeric).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button AccountCreateButton;
        private Button ExitButton;
        private Button AccountDeleteButton;
        private Button AccountConfirmButton;
        private TextBox LastNameBox;
        private TextBox FirstNameBox;
        private Label FirstNameLabel;
        private Label LastNameLabel;
        private Label AgeLabel;
        private Label InitialDepoLabel;
        private Button CancelCreationButton;
        private Button SelectAccountButton;
        private ComboBox AccountSelectCombo;
        private TextBox AccountBox;
        private Label AccountLabel;
        private TextBox DisplayTextBox;
        private Label WithdrawLabel;
        private Label DepositLabel;
        private Button ConfirmTransactionButton;
        private Button TransactionButton;
        private Button AccountSummaryButton;
        private TextBox RecentTransactionBox;
        private Label label1;
        private Label label2;
        private NumericUpDown DepositNumeric;
        private NumericUpDown WithdrawNumeric;
        private NumericUpDown AgeNumeric;
        private NumericUpDown InitialDepositNumeric;
    }
}
