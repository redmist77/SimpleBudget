namespace SimpleBudget
{
    using System;
    using System.Windows.Forms;
    using DataAccess;

    public partial class RecurringTransactionForm : Form, IRecurringTransaction
    {
        public RecurringTransactionForm()
        {
            this.InitializeComponent();
        }

        private void saveButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        public int IntervalDays
        {
            get
            {
                return int.Parse(this.dayIntervalTextBox.Text);
            }
        }

        public string Description
        {
            get
            {
                return this.descriptionTextBox.Text;
            }
        }

        public decimal Debit
        {
            get
            {
                return decimal.Parse(this.debitTextBox.Text);
            }
        }

        public decimal Credit
        {
            get
            {
                return decimal.Parse(this.creditTextBox.Text);
            }
        }

        public IntervalType IntervalType { get; private set; }

        private void weeklyRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (this.weeklyRadioButton.Checked)
            {
                this.IntervalType = IntervalType.Weekly;
            }
        }

        private void fortnightRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (this.fortnightRadioButton.Checked)
            {
                this.IntervalType = IntervalType.Fortnightly;
            }
        }

        private void monthlyRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (this.monthlyRadioButton.Checked)
            {
                this.IntervalType = IntervalType.Monthly;
            }
        }

        private void quarterlyRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (this.quarterlyRadioButton.Checked)
            {
                this.IntervalType = IntervalType.Quarterly;
            }
        }

        private void yearlyRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (this.yearlyRadioButton.Checked)
            {
                this.IntervalType = IntervalType.Yearly;
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (this.radioButton1.Checked)
            {
                this.IntervalType = IntervalType.DayInterval;
            }
        }

        public DateTime StartDateTime
        {
            get { return this.startDateTimePicker.Value; }
        }

        private void biannualRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            if (this.biannualRadioButton.Checked)
            {
                this.IntervalType = IntervalType.Biannual;
            }
        }
    }
}
