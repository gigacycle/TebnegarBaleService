using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Threading;
using Bale.Bot;
using BaleService.Model;
using BaleService.Network;
using BaleService.Utility;

namespace BaleService.Core
{
    public class BaleBotHandler
    {
        public static BaleBotHandler Instance = new BaleBotHandler();

        private readonly BackgroundWorker _enrollServiceWorker = new BackgroundWorker();
        private readonly BackgroundWorker _sendMessageServiceWorker = new BackgroundWorker();
        private List<ChatStatus> _chatStatuses = new List<ChatStatus>();
        private string _botToken;
        public string BotToken { get { return _botToken; } set { _botToken = value; } }
        private BaleClient _botClient;
        private bool _isEnrollServiceRunning = false;
        public bool IsEnrollServiceRunning { get { return _isEnrollServiceRunning; } }
        private bool _isSendMessageServiceRunning = false;
        public bool IsSendMessageServiceRunning { get { return _isSendMessageServiceRunning; } }

        public BaleBotHandler()
        {
            _enrollServiceWorker.DoWork += EnrollWorker_DoWork;
            _enrollServiceWorker.RunWorkerCompleted += EnrollWorker_RunWorkerCompleted;
            _enrollServiceWorker.WorkerSupportsCancellation = true;

            _sendMessageServiceWorker.DoWork += SendMessageServiceWorker_DoWorkAsync;
            _sendMessageServiceWorker.RunWorkerCompleted += SendMessageServiceWorker_RunWorkerCompleted;
            _sendMessageServiceWorker.WorkerSupportsCancellation = true;
        }

        private void EnrollWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            _isEnrollServiceRunning = false;
        }

        private async void EnrollWorker_DoWork(object sender, DoWorkEventArgs e)
        {

            int offset = 0;
            while (!_enrollServiceWorker.CancellationPending)
            {
                if (!_isEnrollServiceRunning) _isEnrollServiceRunning = true;
                try
                {
                    for (int i = _chatStatuses.Count - 1; i >= 0; i--)
                    {
                        ChatStatus chatStatus = _chatStatuses[i];
                        if (chatStatus.IsEnrolTimeOutElapsed())
                            _chatStatuses.RemoveAt(i);
                    }
                    var updates = await _botClient.GetUpdatesAsync(offset, limit: 100);
                    foreach (var update in updates)
                    {
                        if (update.Type == UpdateType.Message)
                        {
                            string messageToShow = "";
                            ServerResult mobileResult = WebserviceAccess.GetMobileNumberByChatId(update.Message.Chat.Id);
                            if (mobileResult != null && !mobileResult.Success)
                            {
                                ChatStatus registerStatus = _chatStatuses.Find(x => x.ChatId == update.Message.Chat.Id);
                                if (registerStatus != null)
                                {
                                    switch (registerStatus.Status)
                                    {
                                        case RegisterStatus.WaitingForMobileNumber:
                                            if (registerStatus.IsTemproryBlocked())
                                            {
                                                messageToShow = "شما بیش از سه بار شماره اشتباه امتحان کردید و لطفا دقایقی دیگر دوباره امتحان کنید";
                                                break;
                                            }
                                            string strMobile = SecureText.ToEnglishNumber(update.Message.Text.Trim().Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", ""));
                                            if (TextUtility.ValidateMobileNumber(strMobile))
                                            {
                                                ServerResult result = WebserviceAccess.SendOTP(strMobile, update.Message.Chat.Id, update.Message.Chat.Username);
                                                if (result != null && result.Success)
                                                {
                                                    messageToShow = result.Message + "\n";
                                                    messageToShow += "لطفا پس از دریافت آن را اینجا وارد کنید";
                                                    registerStatus.Status = RegisterStatus.WaitingForOTP;
                                                    registerStatus.MobileNumber = strMobile;
                                                }
                                                else if (result != null)
                                                {
                                                    messageToShow = result.ErrorMessage;
                                                    registerStatus.TryFailed();
                                                }
                                                else
                                                {
                                                    messageToShow = "مشکلی در ارسال کد یکبار مصرف پیش آمده لطفا مرحله قبل را تکرار کنید";
                                                }
                                            }
                                            else
                                                messageToShow = "لطفا شماره موبایل را بصورت صحیح وارد کنید";
                                            break;
                                        case RegisterStatus.WaitingForOTP:
                                            if (registerStatus.IsTemproryBlocked())
                                            {
                                                messageToShow = "شما بیش از سه بار رمز اشتباه امتحان کردید لطفا مراحل را مجددا تکرار کنید";
                                                _chatStatuses.Remove(registerStatus);
                                                break;
                                            }
                                            ServerResult otpResult = WebserviceAccess.ValidateOTP(registerStatus.MobileNumber, update.Message.Chat.Id, update.Message.Chat.Username, SecureText.ToEnglishNumber(update.Message.Text.Trim()));
                                            if (otpResult != null && otpResult.Success)
                                            {
                                                messageToShow = otpResult.Message + "\n";
                                                messageToShow = "فعالسازی برای شما با موفقیت انجام شد";
                                                registerStatus.Status = RegisterStatus.Done;
                                                _chatStatuses.Remove(registerStatus);
                                            }
                                            else if (otpResult != null)
                                            {
                                                messageToShow = otpResult.ErrorMessage;
                                                registerStatus.TryFailed();
                                            }
                                            else
                                            {
                                                messageToShow = "مشکلی در ارتباط با سرور پیش آمده است.";
                                            }
                                            break;
                                        case RegisterStatus.Done:
                                            _chatStatuses.Remove(registerStatus);
                                            break;
                                    }
                                }
                                else
                                {
                                    _chatStatuses.Add(new ChatStatus { ChatId = update.Message.Chat.Id, Status = RegisterStatus.WaitingForMobileNumber });
                                    messageToShow = ".برای فعالسازی تلگرام لطفا شماره موبایل ثبت شده در طب نگار را وارد کنید";
                                }
                            }
                            else
                            {
                                messageToShow = "شما عضو می باشید و نیاز به فعالسازی نیست.";
                            }


                            if (update.Type == UpdateType.Message)
                            {
                                await _botClient.SendTextMessageAsync(update.Message.Chat.Id, messageToShow);
                            }
                        }
                        Thread.Sleep(1000);
                        offset = update.Id + 1;
                        if (_enrollServiceWorker.CancellationPending) break;
                    }
                }
                catch (Exception ex)
                {
                    if (!ex.Message.Contains("One or more errors occurred") && !ex.Message.Contains("message text is empty"))
                        Logger.LogHelper.Log(Logger.LogTarget.File, Logger.LogType.Error, "'EnrollWorker_DoWork' : " + ex.Message);
                }
                Thread.Sleep(2000);
            }
            _isEnrollServiceRunning = false;
        }

        private void SendMessageServiceWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            _isSendMessageServiceRunning = false;
        }

        private async void SendMessageServiceWorker_DoWorkAsync(object sender, DoWorkEventArgs e)
        {
            while (!_sendMessageServiceWorker.CancellationPending)
            {
                if (!_isSendMessageServiceRunning) _isSendMessageServiceRunning = true;
                try
                {
                    ServerResult response = WebserviceAccess.GetTelegramMessageQueue();
                    if (response != null && response.Success)
                    {
                        Request[] requests = JsonConvert.DeserializeObject<Request[]>(response.Message);
                        foreach (Request request in requests)
                        {
                            #region To ensure the telegram message status is Queued
                            response = WebserviceAccess.GetTelegramMessageStatus(request.RequestId); // Ensure the telegram message status
                            if (response.Success)
                            {
                                int.TryParse(response.Message, out int sts);
                                request.Status = sts >= 0 ? (RequestStatus)sts : request.Status;
                            }
                            if (request.Status > RequestStatus.Queued && request.Status != RequestStatus.Error)
                                continue;
                            #endregion

                            try
                            {
                                if (request.ContentType == ContentType.Image)
                                {
                                    #region Image Content

                                    response = WebserviceAccess.SetTelegramMessageStatus(request.RequestId, RequestStatus.Sending, "");

                                    if (request.Files != null && request.Files.Length > 0)
                                    {
                                        foreach (RequestFile file in request.Files)
                                        {
                                            if (FileManager.IsLocalFileExist(request.AdmitNumber, file.FileSize.ToString() + "_" + file.FileName))
                                                file.LocalFilePath = FileManager.GetPath(request.AdmitNumber, file.FileSize.ToString() + "_" + file.FileName);
                                            else
                                            {
                                                byte[] fileBytes = WebserviceAccess.GetFileFromServer(file.FileServerKey);
                                                if (fileBytes == null)
                                                    continue;
                                                file.LocalFilePath = FileManager.StoreTemprory(request.AdmitNumber, file.FileSize.ToString() + "_" + file.FileName, fileBytes, file.LastWriteTime);
                                            }
                                        }
                                    }

                                    await _botClient.SendTextMessageAsync(request.ChatId, request.TextMessage);

                                    int cnt = 0;
                                    string exceptionMessages = "";
                                    foreach (RequestFile file in request.Files)
                                    {
                                        try
                                        {
                                            if (string.IsNullOrEmpty(file.LocalFilePath))
                                                continue;

                                            using (FileStream fileStream = File.OpenRead(file.LocalFilePath))
                                            {
                                                var inputFile = new InputOnlineFile(fileStream, file.FileName);
                                                if (file.FileExtention.ToLower().Contains("jpg"))
                                                    await _botClient.SendPhotoAsync(
                                                            chatId: request.ChatId,
                                                            fileStream: inputFile.Content,
                                                            photo: inputFile.FileName,
                                                            caption: "#" + request.AdmitNumber.ToString() + ":" + file.FileName);
                                                else if (!file.FileExtention.ToLower().Contains("tna"))
                                                    await _botClient.SendDocumentAsync(
                                                            chatId: request.ChatId,
                                                            fileStream: inputFile.Content,
                                                            document: inputFile.FileName,
                                                            caption: "#" + request.AdmitNumber.ToString() + ":" + file.FileName);
                                            }
                                            cnt++;
                                        }
                                        catch (Exception e1)
                                        {
                                            exceptionMessages += e1.Message + "\n";
                                        }
                                    }

                                    if (cnt < request.Files.Length)
                                    {
                                        await _botClient.SendTextMessageAsync(request.ChatId, "مشکلی در ارسال تصاویر پیش آمده و ممکن است ارسال تصاویر تکرار شود");
                                        response = WebserviceAccess.SetTelegramMessageStatus(request.RequestId, RequestStatus.Error, "Error: " + exceptionMessages);
                                        if (_sendMessageServiceWorker.CancellationPending) break;
                                        continue;
                                    }

                                    response = WebserviceAccess.SetTelegramMessageStatus(request.RequestId, RequestStatus.Sent, "");
                                    #endregion
                                }
                                else if (request.ContentType == ContentType.Text)
                                {
                                    #region Text Content
                                    response = WebserviceAccess.SetTelegramMessageStatus(request.RequestId, RequestStatus.Sending, "");

                                    SpecialContent spcType = null;
                                    try { spcType = JsonConvert.DeserializeObject<SpecialContent>(request.TextMessage); } catch { }
                                    if (spcType == null)
                                    {
                                        await _botClient.SendTextMessageAsync(request.ChatId, request.TextMessage);
                                    }
                                    else
                                    {
                                        var inlineKeyboard = new InlineKeyboardMarkup(
                                        new[]
                                        {
                                            InlineKeyboardButton.WithUrl(spcType.LinkTitle,  spcType.InlineLink)
                                        });
                                        await _botClient.SendTextMessageAsync(request.ChatId, spcType.Content, replyMarkup: inlineKeyboard);
                                    }
                                    
                                    response = WebserviceAccess.SetTelegramMessageStatus(request.RequestId, RequestStatus.Sent, "");
                                    #endregion
                                }
                            }
                            catch (Exception ex)
                            {
                                response = WebserviceAccess.SetTelegramMessageStatus(request.RequestId, RequestStatus.Error, "Error: " + ex.Message);
                            }
                            if (_sendMessageServiceWorker.CancellationPending) break;
                        }
                        FileManager.CleanTempFolder();
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, Logger.LogType.Error, "'SendMessageServiceWorker_DoWork' : " + ex.Message);
                }
                Thread.Sleep(15000);
            }
            _isSendMessageServiceRunning = false;
        }

        /// <summary>
        /// Starts Bale Enroll Bot Service and Send Message Bale Service
        /// </summary>
        /// <param name="argument1">The Service Argument 1</param>
        /// <param name="argument2">The Service Argument 2</param>
        public void StartService(object argument1 = null, object argument2 = null)
        {
            if (string.IsNullOrEmpty(_botToken))
            {
                var serverResult = WebserviceAccess.GetBaleBotToken();
                if (serverResult == null || !serverResult.Success)
                {
                    string log = "The Bale service didn't start because the 'Bale Bot Token' is not available!";
                    if (serverResult != null)
                        log += " Error : " + serverResult.ErrorMessage;
                    Logger.LogHelper.Log(Logger.LogTarget.File, Logger.LogType.Error, log);
                    return;
                }
                _botToken = serverResult.Message;
            }

            if (_botClient == null)
                _botClient = new BaleClient(_botToken);

            if (!_enrollServiceWorker.IsBusy)
            {
                if (argument1 == null)
                    _enrollServiceWorker.RunWorkerAsync();
                else
                    _enrollServiceWorker.RunWorkerAsync(argument1);

                Logger.LogHelper.Log(Logger.LogTarget.File, Logger.LogType.Information, "The Tebnegar Bale Enrollment Bot started.");
            }

            if (!_sendMessageServiceWorker.IsBusy)
            {
                if (argument2 == null)
                    _sendMessageServiceWorker.RunWorkerAsync();
                else
                    _sendMessageServiceWorker.RunWorkerAsync(argument2);

                Logger.LogHelper.Log(Logger.LogTarget.File, Logger.LogType.Information, "The Tebnegar Bale Send Message Service Started.");
            }
        }

        /// <summary>
        /// Stops Bale Enroll Bot Service and Send Message Bale Service
        /// </summary>
        public void StopService()
        {
            _enrollServiceWorker.CancelAsync();
            Logger.LogHelper.Log(Logger.LogTarget.File, Logger.LogType.Information, "The Tebnegar Bale Enrollment Bot Stoped.");
            _sendMessageServiceWorker.CancelAsync();
            Logger.LogHelper.Log(Logger.LogTarget.File, Logger.LogType.Information, "The Tebnegar Bale Send Message Service Stoped.");
        }
    }
}
