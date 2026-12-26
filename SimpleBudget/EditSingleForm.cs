namespace SimpleBudget
{
    using System.Windows.Forms;
    using DataAccess;

    public partial class EditSingleForm : Form
    {
        public EditSingleForm(Transaction transaction)
        {
            this.InitializeComponent();
            this.transactionBindingSource.DataSource = transaction;
        }

        private void saveButton_Click(object sender, System.EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
