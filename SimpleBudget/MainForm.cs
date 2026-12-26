namespace SimpleBudget
{
    using System;
    using System.Drawing;
    using System.IO;
    using System.Linq;
    using System.Windows.Forms;
    using DataAccess;
    using System.Collections.Generic;

    public partial class MainForm : Form
    {
        private FormHandler formHandler;

        public MainForm()
        {
            this.formHandler = new FormHandler(this, null);
            this.InitializeComponent();
            base.Font = SystemFonts.MessageBoxFont;
            this.dataGridView1.Font = new Font("Consolas", 10);
            this.startDateTimePicker.Value = DateTime.Now.AddDays(-100);
            this.endDateTimePicker.Value = DateTime.Now.AddDays(100);
            this.UpdateLedger();
        }

        private void UpdateLedger()
        {
            using (DataClassesDataContext db = new DataClassesDataContext())
            {
                this.dataGridView1.DataSource = db.Transactions.Where(
                    f => f.DateOfTrans > this.startDateTimePicker.Value &&
                    f.DateOfTrans < this.endDateTimePicker.Value
                    ).OrderBy(
                    f => f.DateOfTrans
                    ).ThenBy(
                    f => f.TransID
                    ).ToList();
            }

            this.dataGridView1.ClearSelection();
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            Transaction transaction = new Transaction { IsActual = true, DateOfTrans = DateTime.Now, Credit =  0, Debit = 0 };
            EditSingleForm form = new EditSingleForm(transaction);

            if (form.ShowDialog() == DialogResult.Cancel)
            {
                return;
            }

            try
            {
                using (DataClassesDataContext db = new DataClassesDataContext())
                {
                    db.Transactions.InsertOnSubmit(transaction);
                    db.Log = Console.Out;
                    db.SubmitChanges();
                    MessageBox.Show(@"Tranaction Added", @"Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                Query.RecalculateBalances();
                this.UpdateLedger();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message,@"Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void editButton_Click(object sender, EventArgs e)
        {
            DataGridViewRow trans = this.dataGridView1.CurrentRow;
            if (trans == null) return;

            Transaction row = trans.DataBoundItem as Transaction;
            if (row == null) return;

            try
            {
                using (DataClassesDataContext db = new DataClassesDataContext())
                {
                    Transaction transaction = db.Transactions.FirstOrDefault(f => f.TransID == row.TransID);
                    if (transaction != null)
                    {
                        transaction.IsActual = true;
                        EditSingleForm form = new EditSingleForm(transaction);
                        if (form.ShowDialog() != DialogResult.Cancel)
                        {
                            db.SubmitChanges();
                            MessageBox.Show(@"Transaction Updated", @"Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Query.RecalculateBalances();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, @"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            this.UpdateLedger();
        }

        private void recurringButton_Click(object sender, EventArgs e)
        {
            RecurringTransactionForm form = new RecurringTransactionForm();
            if (form.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            if (Query.RecurringTransactionExists(form.Description))
            {
                MessageBox.Show(@"A recurring transaction with that name already exists.  Please choose another name.", @"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                Query.InsertRecurringTransaction(form);
                MessageBox.Show(@"Recurring Transaction Succesfully Created", @"Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Query.RecalculateBalances();
                this.UpdateLedger();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, @"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            this.dataGridView1.ClearSelection();
            this.dataGridView1.SelectionChanged += DataGridView1_SelectionChanged;
        }

        private void DataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            this.deleteButton.Visible = !(this.dataGridView1.SelectedRows.Count < 1);
            this.editButton.Visible = this.deleteButton.Visible;
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            Transaction transaction = this.dataGridView1.SelectedRows[0].DataBoundItem as Transaction;
            if (transaction == null) return;
            int selectedID = transaction.TransID;
            if (Query.IsRecurringTransaction(selectedID))
            {
                switch (MessageBox.Show(@"This transaction is part of a recurring series. Delete the entire series? (Choose No to delete just this individual transaction", @"Warning", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question))
                {
                    case DialogResult.Yes:
                        Query.DeleteByDescription(transaction.Description);
                        break;
                    case DialogResult.No:
                        try
                        {
                            Query.DeleteByID(transaction.TransID);
                            MessageBox.Show(@"Successfully Deleted Transaction " + transaction.TransID, @"Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.Message, @"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        break;
                }
            }
            else
            {
                try
                {
                    Query.DeleteByID(transaction.TransID);
                    MessageBox.Show(@"Successfully Deleted Transaction " + transaction.TransID, @"Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, @"Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            Query.RecalculateBalances();
            this.UpdateLedger();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Query.DetachDatabase(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "SimpleBudget.MDF"));

        }

        private void GoToTodayButton_Click(object sender, EventArgs e)
        {
            var x = this.dataGridView1.DataSource as IList<Transaction>;
            var t = x.OrderBy(f => Math.Abs(DateTime.Now.Date.Ticks - f.DateOfTrans.Value.Ticks)).Take(1).FirstOrDefault();

            foreach (DataGridViewRow row in this.dataGridView1.Rows)
            {
                if (row.Cells[1].Value.Equals(t.DateOfTrans))
                {
                    row.Selected = true;
                    this.dataGridView1.CurrentCell = this.dataGridView1.SelectedRows[0].Cells[0];
                    this.dataGridView1.FirstDisplayedScrollingRowIndex = row.Index - 5;
                    break;
                }
            }
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            this.UpdateLedger();
        }
    }
}
