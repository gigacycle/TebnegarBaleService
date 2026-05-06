using System;
using System.Windows.Forms;
using BaleService.Network;
using BaleService.Utility;

namespace BaleService
{
    public class BaleSysTrayContext : ApplicationContext
    {
        NotifyIcon notifyIcon = new NotifyIcon();
        frmSettings settingWindow = new frmSettings();
        frmControl controlWindow = new frmControl();

        public BaleSysTrayContext()
        {
            MenuItem serviceControlMenuItem = new MenuItem("Service Control", new EventHandler(ShowServiceControl));
            MenuItem seperatorMenuItem = new MenuItem("-");
            MenuItem configMenuItem = new MenuItem("Settings", new EventHandler(ShowConfig));
            MenuItem exitMenuItem = new MenuItem("Exit", new EventHandler(Exit));

            serviceControlMenuItem.DefaultItem = true;

            notifyIcon.Icon = Properties.Resources.BaleIcon1;
            notifyIcon.DoubleClick += new EventHandler(ShowServiceControl);
            notifyIcon.ContextMenu = new ContextMenu(new MenuItem[] { serviceControlMenuItem, seperatorMenuItem, configMenuItem, exitMenuItem });
            notifyIcon.Visible = true;
            notifyIcon.Text = "Tebnegar Bale Service";

            Properties.Settings.Default.Reload();
            WebserviceAccess.BaseUrl = Properties.Settings.Default.BaseUrl;
            WebserviceAccess.Login(Properties.Settings.Default.Username, SecureText.Decrypt(Properties.Settings.Default.Password));

            Core.BaleBotHandler.Instance.StartService();
        }

        void ShowServiceControl(object sender, EventArgs e)
        {
            if (controlWindow.Visible)
                controlWindow.Focus();
            else
            {
                controlWindow.ShowDialog();
            }
        }

        void ShowConfig(object sender, EventArgs e)
        {
            // If we are already showing the window meerly focus it.
            if (settingWindow.Visible)
                settingWindow.Focus();
            else if (settingWindow.ShowDialog() == DialogResult.OK)
            {
                WebserviceAccess.BaseUrl = settingWindow.BaseUrl;
                string result = WebserviceAccess.Login(settingWindow.Username, settingWindow.Password);
                if (result == "Success")
                    MessageBox.Show("You have successfully logged in!");
                else
                    MessageBox.Show("Login error : \n" + result);
            }
        }

        void Exit(object sender, EventArgs e)
        {
            // We must manually tidy up and remove the icon before we exit.
            // Otherwise it will be left behind until the user mouses over.
            notifyIcon.Visible = false;

            Application.Exit();
        }
    }
}
