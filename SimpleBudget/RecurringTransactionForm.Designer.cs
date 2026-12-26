namespace SimpleBudget
{
    partial class RecurringTransactionForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.weeklyRadioButton = new System.Windows.Forms.RadioButton();
            this.fortnightRadioButton = new System.Windows.Forms.RadioButton();
            this.monthlyRadioButton = new System.Windows.Forms.RadioButton();
            this.yearlyRadioButton = new System.Windows.Forms.RadioButton();
            this.startDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.startingDateLabel = new System.Windows.Forms.Label();
            this.quarterlyRadioButton = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.dayIntervalTextBox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.descriptionTextBox = new System.Windows.Forms.TextBox();
            this.descriptionLabel = new System.Windows.Forms.Label();
            this.debitAmountLabel = new System.Windows.Forms.Label();
            this.debitTextBox = new System.Windows.Forms.TextBox();
            this.creditLabel = new System.Windows.Forms.Label();
            this.creditTextBox = new System.Windows.Forms.TextBox();
            this.saveButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            this.biannualRadioButton = new System.Windows.Forms.RadioButton();
            this.SuspendLayout();
            // 
            // weeklyRadioButton
            // 
            this.weeklyRadioButton.AutoSize = true;
            this.weeklyRadioButton.Location = new System.Drawing.Point(127, 42);
            this.weeklyRadioButton.Name = "weeklyRadioButton";
            this.weeklyRadioButton.Size = new System.Drawing.Size(61, 17);
            this.weeklyRadioButton.TabIndex = 0;
            this.weeklyRadioButton.TabStop = true;
            this.weeklyRadioButton.Text = "Weekly";
            this.weeklyRadioButton.UseVisualStyleBackColor = true;
            this.weeklyRadioButton.CheckedChanged += new System.EventHandler(this.weeklyRadioButton_CheckedChanged);
            // 
            // fortnightRadioButton
            // 
            this.fortnightRadioButton.AutoSize = true;
            this.fortnightRadioButton.Location = new System.Drawing.Point(127, 80);
            this.fortnightRadioButton.Name = "fortnightRadioButton";
            this.fortnightRadioButton.Size = new System.Drawing.Size(73, 17);
            this.fortnightRadioButton.TabIndex = 1;
            this.fortnightRadioButton.TabStop = true;
            this.fortnightRadioButton.Text = "Fortnightly";
            this.fortnightRadioButton.UseVisualStyleBackColor = true;
            this.fortnightRadioButton.CheckedChanged += new System.EventHandler(this.fortnightRadioButton_CheckedChanged);
            // 
            // monthlyRadioButton
            // 
            this.monthlyRadioButton.AutoSize = true;
            this.monthlyRadioButton.Location = new System.Drawing.Point(127, 122);
            this.monthlyRadioButton.Name = "monthlyRadioButton";
            this.monthlyRadioButton.Size = new System.Drawing.Size(62, 17);
            this.monthlyRadioButton.TabIndex = 2;
            this.monthlyRadioButton.TabStop = true;
            this.monthlyRadioButton.Text = "Monthly";
            this.monthlyRadioButton.UseVisualStyleBackColor = true;
            this.monthlyRadioButton.CheckedChanged += new System.EventHandler(this.monthlyRadioButton_CheckedChanged);
            // 
            // yearlyRadioButton
            // 
            this.yearlyRadioButton.AutoSize = true;
            this.yearlyRadioButton.Location = new System.Drawing.Point(127, 226);
            this.yearlyRadioButton.Name = "yearlyRadioButton";
            this.yearlyRadioButton.Size = new System.Drawing.Size(54, 17);
            this.yearlyRadioButton.TabIndex = 3;
            this.yearlyRadioButton.TabStop = true;
            this.yearlyRadioButton.Text = "Yearly";
            this.yearlyRadioButton.UseVisualStyleBackColor = true;
            this.yearlyRadioButton.CheckedChanged += new System.EventHandler(this.yearlyRadioButton_CheckedChanged);
            // 
            // startDateTimePicker
            // 
            this.startDateTimePicker.Location = new System.Drawing.Point(127, 329);
            this.startDateTimePicker.Name = "startDateTimePicker";
            this.startDateTimePicker.Size = new System.Drawing.Size(200, 20);
            this.startDateTimePicker.TabIndex = 4;
            // 
            // startingDateLabel
            // 
            this.startingDateLabel.AutoSize = true;
            this.startingDateLabel.Location = new System.Drawing.Point(49, 335);
            this.startingDateLabel.Name = "startingDateLabel";
            this.startingDateLabel.Size = new System.Drawing.Size(72, 13);
            this.startingDateLabel.TabIndex = 5;
            this.startingDateLabel.Text = "Starting Date:";
            // 
            // quarterlyRadioButton
            // 
            this.quarterlyRadioButton.AutoSize = true;
            this.quarterlyRadioButton.Location = new System.Drawing.Point(127, 161);
            this.quarterlyRadioButton.Name = "quarterlyRadioButton";
            this.quarterlyRadioButton.Size = new System.Drawing.Size(67, 17);
            this.quarterlyRadioButton.TabIndex = 6;
            this.quarterlyRadioButton.TabStop = true;
            this.quarterlyRadioButton.Text = "Quarterly";
            this.quarterlyRadioButton.UseVisualStyleBackColor = true;
            this.quarterlyRadioButton.CheckedChanged += new System.EventHandler(this.quarterlyRadioButton_CheckedChanged);
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Location = new System.Drawing.Point(127, 261);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(52, 17);
            this.radioButton1.TabIndex = 7;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "Every";
            this.radioButton1.UseVisualStyleBackColor = true;
            this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // dayIntervalTextBox
            // 
            this.dayIntervalTextBox.Location = new System.Drawing.Point(185, 260);
            this.dayIntervalTextBox.Name = "dayIntervalTextBox";
            this.dayIntervalTextBox.Size = new System.Drawing.Size(100, 20);
            this.dayIntervalTextBox.TabIndex = 8;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(292, 263);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 13);
            this.label1.TabIndex = 9;
            this.label1.Text = "days";
            // 
            // descriptionTextBox
            // 
            this.descriptionTextBox.Location = new System.Drawing.Point(127, 379);
            this.descriptionTextBox.Name = "descriptionTextBox";
            this.descriptionTextBox.Size = new System.Drawing.Size(410, 20);
            this.descriptionTextBox.TabIndex = 10;
            // 
            // descriptionLabel
            // 
            this.descriptionLabel.AutoSize = true;
            this.descriptionLabel.Location = new System.Drawing.Point(61, 382);
            this.descriptionLabel.Name = "descriptionLabel";
            this.descriptionLabel.Size = new System.Drawing.Size(60, 13);
            this.descriptionLabel.TabIndex = 11;
            this.descriptionLabel.Text = "Description";
            // 
            // debitAmountLabel
            // 
            this.debitAmountLabel.AutoSize = true;
            this.debitAmountLabel.Location = new System.Drawing.Point(89, 425);
            this.debitAmountLabel.Name = "debitAmountLabel";
            this.debitAmountLabel.Size = new System.Drawing.Size(32, 13);
            this.debitAmountLabel.TabIndex = 13;
            this.debitAmountLabel.Text = "Debit";
            // 
            // debitTextBox
            // 
            this.debitTextBox.Location = new System.Drawing.Point(127, 422);
            this.debitTextBox.Name = "debitTextBox";
            this.debitTextBox.Size = new System.Drawing.Size(114, 20);
            this.debitTextBox.TabIndex = 12;
            this.debitTextBox.Text = "0";
            // 
            // creditLabel
            // 
            this.creditLabel.AutoSize = true;
            this.creditLabel.Location = new System.Drawing.Point(89, 463);
            this.creditLabel.Name = "creditLabel";
            this.creditLabel.Size = new System.Drawing.Size(34, 13);
            this.creditLabel.TabIndex = 15;
            this.creditLabel.Text = "Credit";
            // 
            // creditTextBox
            // 
            this.creditTextBox.Location = new System.Drawing.Point(127, 460);
            this.creditTextBox.Name = "creditTextBox";
            this.creditTextBox.Size = new System.Drawing.Size(114, 20);
            this.creditTextBox.TabIndex = 14;
            this.creditTextBox.Text = "0";
            // 
            // saveButton
            // 
            this.saveButton.Location = new System.Drawing.Point(498, 545);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(75, 23);
            this.saveButton.TabIndex = 16;
            this.saveButton.Text = "&Save";
            this.saveButton.UseVisualStyleBackColor = true;
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            // 
            // cancelButton
            // 
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Location = new System.Drawing.Point(606, 545);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(75, 23);
            this.cancelButton.TabIndex = 17;
            this.cancelButton.Text = "&Cancel";
            this.cancelButton.UseVisualStyleBackColor = true;
            // 
            // biannualRadioButton
            // 
            this.biannualRadioButton.AutoSize = true;
            this.biannualRadioButton.Location = new System.Drawing.Point(127, 194);
            this.biannualRadioButton.Name = "biannualRadioButton";
            this.biannualRadioButton.Size = new System.Drawing.Size(66, 17);
            this.biannualRadioButton.TabIndex = 18;
            this.biannualRadioButton.TabStop = true;
            this.biannualRadioButton.Text = "Biannual";
            this.biannualRadioButton.UseVisualStyleBackColor = true;
            this.biannualRadioButton.CheckedChanged += new System.EventHandler(this.biannualRadioButton_CheckedChanged);
            // 
            // RecurringTransactionForm
            // 
            this.AcceptButton = this.saveButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.cancelButton;
            this.ClientSize = new System.Drawing.Size(693, 580);
            this.ControlBox = false;
            this.Controls.Add(this.biannualRadioButton);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.saveButton);
            this.Controls.Add(this.creditLabel);
            this.Controls.Add(this.creditTextBox);
            this.Controls.Add(this.debitAmountLabel);
            this.Controls.Add(this.debitTextBox);
            this.Controls.Add(this.descriptionLabel);
            this.Controls.Add(this.descriptionTextBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dayIntervalTextBox);
            this.Controls.Add(this.radioButton1);
            this.Controls.Add(this.quarterlyRadioButton);
            this.Controls.Add(this.startingDateLabel);
            this.Controls.Add(this.startDateTimePicker);
            this.Controls.Add(this.yearlyRadioButton);
            this.Controls.Add(this.monthlyRadioButton);
            this.Controls.Add(this.fortnightRadioButton);
            this.Controls.Add(this.weeklyRadioButton);
            this.Name = "RecurringTransactionForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "RecurringTransactionForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton weeklyRadioButton;
        private System.Windows.Forms.RadioButton fortnightRadioButton;
        private System.Windows.Forms.RadioButton monthlyRadioButton;
        private System.Windows.Forms.RadioButton yearlyRadioButton;
        private System.Windows.Forms.DateTimePicker startDateTimePicker;
        private System.Windows.Forms.Label startingDateLabel;
        private System.Windows.Forms.RadioButton quarterlyRadioButton;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.TextBox dayIntervalTextBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox descriptionTextBox;
        private System.Windows.Forms.Label descriptionLabel;
        private System.Windows.Forms.Label debitAmountLabel;
        private System.Windows.Forms.TextBox debitTextBox;
        private System.Windows.Forms.Label creditLabel;
        private System.Windows.Forms.TextBox creditTextBox;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.RadioButton biannualRadioButton;
    }
}