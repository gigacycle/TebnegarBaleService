using Microsoft.Win32;
using System.Diagnostics;
using System;
using System.Windows.Forms;
using System.IO;
using BaleService.Core;
using System.Reflection.Emit;

namespace BaleService
{
    public partial class frmControl : Form
    {
        public frmControl()
        {
            InitializeComponent();
        }

        private void UpdateUi()
        {
            if (BaleBotHandler.Instance.IsSendMessageServiceRunning && BaleBotHandler.Instance.IsEnrollServiceRunning)
            {
                label1.Text = "Tebnegar bale service is running!";
                btnStart.Visible = false;
                btnStop.Visible = true;
            }
            else
            {
                if (BaleBotHandler.Instance.IsSendMessageServiceRunning && !BaleBotHandler.Instance.IsEnrollServiceRunning)
                    label1.Text = "Tebnegar bale enroll service has stopped!";
                else if (!BaleBotHandler.Instance.IsSendMessageServiceRunning && BaleBotHandler.Instance.IsEnrollServiceRunning)
                    label1.Text = "Tebnegar bale send message service has stopped!";
                else
                    label1.Text = "Tebnegar bale service has stopped!";
                btnStart.Visible = true;
                btnStop.Enabled = true;
                btnStop.Visible = false;
            }
        }

        private void lnkLogFile_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                string logFilePath = AppDomain.CurrentDomain.BaseDirectory + "Log.txt";
                if (!File.Exists(logFilePath))
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, Logger.LogType.Information, "");
                }

                RegistryKey regKey = Registry.LocalMachine.OpenSubKey(@"Software");
                string notepadPlusPlusPath = FindByDisplayName(regKey, "Notepad++");
                Process process = new Process();
                process.StartInfo.FileName = string.IsNullOrEmpty(notepadPlusPlusPath) ? "notepad.exe" : notepadPlusPlusPath + "\\notepad++.exe";
                process.StartInfo.Arguments = "\"" + logFilePath + "\"";
                process.Start();
            }
            catch (Exception ex)
            {
                Logger.LogHelper.Log(Logger.LogTarget.File, Logger.LogType.Error, string.Format("Openning log file {0}. {1} | {2}", ex.Message, ex.StackTrace, ex.InnerException));
            }
        }

        private string FindByDisplayName(RegistryKey parentKey, string name)
        {
            string[] nameList = parentKey.GetSubKeyNames();
            for (int i = 0; i < nameList.Length; i++)
            {
                RegistryKey regKey = parentKey.OpenSubKey(nameList[i]);
                try
                {
                    if (nameList[i] == name)
                    {
                        return regKey.GetValue("")?.ToString();
                    }
                }
                catch { }
            }
            return "";
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            UpdateUi();
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            BaleBotHandler.Instance.StartService();
            UpdateUi();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            BaleBotHandler.Instance.StopService();
            btnStop.Enabled = false;
            UpdateUi();
        }
    }
}
