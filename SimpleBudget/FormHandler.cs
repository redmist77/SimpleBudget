namespace SimpleBudget
{
    using System;
    using System.ComponentModel;
    using System.Windows.Forms;
    using Properties;

    public class FormHandler
    {
        private Form form;

        private FormWindowState previousState;

        private NotifyIcon notifyIcon;

        public FormHandler(Form form, NotifyIcon notifyIcon)
        {
            this.form = form;
            this.notifyIcon = notifyIcon;
            this.form.Load += this.Form_Load;
            this.form.Closing += this.Form_Closing;
        }

        private void Form_Closing(object sender, CancelEventArgs e)
        {
            Settings.Default.Bounds = this.form.WindowState == FormWindowState.Normal ? this.form.Bounds : this.form.RestoreBounds;
            Settings.Default.WindowState = this.form.WindowState == FormWindowState.Minimized ? FormWindowState.Normal : this.form.WindowState;
            Settings.Default.Save();
            this.notifyIcon?.Dispose();
        }

        private void Form_Load(object sender, EventArgs e)
        {
            this.form.Bounds = Settings.Default.Bounds;
            this.form.WindowState = Settings.Default.WindowState;
        }
    }
}
