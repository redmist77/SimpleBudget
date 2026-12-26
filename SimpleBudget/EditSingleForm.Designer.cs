namespace SimpleBudget
{
    partial class EditSingleForm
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label dateOfTransLabel;
            System.Windows.Forms.Label creditLabel;
            System.Windows.Forms.Label debitLabel;
            System.Windows.Forms.Label descriptionLabel;
            this.transactionBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.dateOfTransDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.descriptionTextBox = new System.Windows.Forms.TextBox();
            this.saveButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            this.debitTextBox = new System.Windows.Forms.TextBox();
            this.creditTextBox = new System.Windows.Forms.TextBox();
            dateOfTransLabel = new System.Windows.Forms.Label();
            creditLabel = new System.Windows.Forms.Label();
            debitLabel = new System.Windows.Forms.Label();
            descriptionLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.transactionBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // dateOfTransLabel
            // 
            dateOfTransLabel.AutoSize = true;
            dateOfTransLabel.Location = new System.Drawing.Point(40, 54);
            dateOfTransLabel.Name = "dateOfTransLabel";
            dateOfTransLabel.Size = new System.Drawing.Size(77, 13);
            dateOfTransLabel.TabIndex = 0;
            dateOfTransLabel.Text = "Date Of Trans:";
            // 
            // creditLabel
            // 
            creditLabel.AutoSize = true;
            creditLabel.Location = new System.Drawing.Point(80, 79);
            creditLabel.Name = "creditLabel";
            creditLabel.Size = new System.Drawing.Size(37, 13);
            creditLabel.TabIndex = 2;
            creditLabel.Text = "Credit:";
            // 
            // debitLabel
            // 
            debitLabel.AutoSize = true;
            debitLabel.Location = new System.Drawing.Point(82, 105);
            debitLabel.Name = "debitLabel";
            debitLabel.Size = new System.Drawing.Size(35, 13);
            debitLabel.TabIndex = 4;
            debitLabel.Text = "Debit:";
            // 
            // descriptionLabel
            // 
            descriptionLabel.AutoSize = true;
            descriptionLabel.Location = new System.Drawing.Point(54, 131);
            descriptionLabel.Name = "descriptionLabel";
            descriptionLabel.Size = new System.Drawing.Size(63, 13);
            descriptionLabel.TabIndex = 6;
            descriptionLabel.Text = "Description:";
            // 
            // transactionBindingSource
            // 
            this.transactionBindingSource.DataSource = typeof(DataAccess.Transaction);
            // 
            // dateOfTransDateTimePicker
            // 
            this.dateOfTransDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.transactionBindingSource, "DateOfTrans", true));
            this.dateOfTransDateTimePicker.Location = new System.Drawing.Point(123, 50);
            this.dateOfTransDateTimePicker.Name = "dateOfTransDateTimePicker";
            this.dateOfTransDateTimePicker.Size = new System.Drawing.Size(200, 20);
            this.dateOfTransDateTimePicker.TabIndex = 1;
            // 
            // descriptionTextBox
            // 
            this.descriptionTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.transactionBindingSource, "Description", true));
            this.descriptionTextBox.Location = new System.Drawing.Point(123, 128);
            this.descriptionTextBox.Name = "descriptionTextBox";
            this.descriptionTextBox.Size = new System.Drawing.Size(380, 20);
            this.descriptionTextBox.TabIndex = 7;
            // 
            // saveButton
            // 
            this.saveButton.Location = new System.Drawing.Point(369, 210);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(75, 23);
            this.saveButton.TabIndex = 10;
            this.saveButton.Text = "&Save";
            this.saveButton.UseVisualStyleBackColor = true;
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            // 
            // cancelButton
            // 
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Location = new System.Drawing.Point(472, 210);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(75, 23);
            this.cancelButton.TabIndex = 11;
            this.cancelButton.Text = "&Cancel";
            this.cancelButton.UseVisualStyleBackColor = true;
            // 
            // debitTextBox
            // 
            this.debitTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.transactionBindingSource, "Debit", true, System.Windows.Forms.DataSourceUpdateMode.OnValidation, null, "C2"));
            this.debitTextBox.Location = new System.Drawing.Point(123, 102);
            this.debitTextBox.Name = "debitTextBox";
            this.debitTextBox.Size = new System.Drawing.Size(140, 20);
            this.debitTextBox.TabIndex = 5;
            this.debitTextBox.Text = "System.Object";
            // 
            // creditTextBox
            // 
            this.creditTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.transactionBindingSource, "Credit", true, System.Windows.Forms.DataSourceUpdateMode.OnValidation, null, "C2"));
            this.creditTextBox.Location = new System.Drawing.Point(123, 76);
            this.creditTextBox.Name = "creditTextBox";
            this.creditTextBox.Size = new System.Drawing.Size(140, 20);
            this.creditTextBox.TabIndex = 3;
            this.creditTextBox.Text = "System.Object";
            // 
            // EditSingleForm
            // 
            this.AcceptButton = this.saveButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.cancelButton;
            this.ClientSize = new System.Drawing.Size(559, 245);
            this.ControlBox = false;
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.saveButton);
            this.Controls.Add(descriptionLabel);
            this.Controls.Add(this.descriptionTextBox);
            this.Controls.Add(debitLabel);
            this.Controls.Add(this.debitTextBox);
            this.Controls.Add(creditLabel);
            this.Controls.Add(this.creditTextBox);
            this.Controls.Add(dateOfTransLabel);
            this.Controls.Add(this.dateOfTransDateTimePicker);
            this.Name = "EditSingleForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Edit Transaction";
            ((System.ComponentModel.ISupportInitialize)(this.transactionBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.BindingSource transactionBindingSource;
        private System.Windows.Forms.DateTimePicker dateOfTransDateTimePicker;
        private System.Windows.Forms.TextBox debitTextBox;
        private System.Windows.Forms.TextBox descriptionTextBox;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.Button cancelButton;
        private System.Windows.Forms.TextBox creditTextBox;
    }
}