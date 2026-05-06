using System;
using System.Windows.Forms;

namespace TelegramService
{
    public partial class Form1 : Form
    {
        public static string _fileName = "";
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAttach_Click(object sender, EventArgs e)
        {
            if (ofd1.ShowDialog() == DialogResult.OK)
            {
                string fileName = ofd1.FileName;
                lblFileDetail.Text = fileName;
                btnDeletePath.Visible = true;
                _fileName = fileName;
            }
        }

        private void btnDeletePath_Click(object sender, EventArgs e)
        {
            lblFileDetail.Text = "";
            _fileName = "";
            btnDeletePath.Visible = false;
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            TelegramMessageSender tms = new TelegramMessageSender("6201178658:AAGcLRHyG0U29OTa-rcZzlHfxqBODhF3WAI");
            tms.ResponseRecieved += Tms_ResponseRecieved;
            _ = tms.SendMessageAsync(new Recipient(long.Parse(txtChatId.Text)), new Message(txtBody.Text, lblFileDetail.Text));
        }

        private void Tms_ResponseRecieved(object sender, EventArgs e)
        {
            
        }
    }
}



