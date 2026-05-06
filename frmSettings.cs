using System;
using System.Windows.Forms;
using BaleService.Properties;
using BaleService.Utility;

namespace BaleService
{
    public partial class frmSettings : Form
    {
        public string BaseUrl = "";
        public string Username = "";
        public string Password = "";

        public frmSettings()
        {
            InitializeComponent();
            Settings.Default.Reload();
            txtBaseUrl.Text = Settings.Default.BaseUrl;
            txtUsername.Text = Settings.Default.Username;
            txtPasword.Text = SecureText.Decrypt(Settings.Default.Password);
        }

        public frmSettings(string url, string username, string password) : this()
        {
            txtBaseUrl.Text = url;
            txtUsername.Text = username;
            txtPasword.Text = password;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            BaseUrl = txtBaseUrl.Text;
            Username = txtUsername.Text;
            Password = txtPasword.Text;
            Settings.Default.BaseUrl = BaseUrl;
            Settings.Default.Username = Username;
            Settings.Default.Password = SecureText.Encrypt(Password);
            Settings.Default.Save();
            DialogResult = DialogResult.OK;
        }
    }
}



