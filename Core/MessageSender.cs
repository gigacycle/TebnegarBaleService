using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Bale.Bot;
using BaleService.Model;
using BaleService.Network;

namespace BaleService.Core
{

    public class TelegramMessageSender
    {
        private List<ChatStatus> chatStatuses = new List<ChatStatus>();

        private readonly string _botToken;

        private BaleClient _botClient;

        public bool IsActive { get; set; }

        public TelegramMessageSender(string botToken)
        {
            _botToken = botToken;
            if (_botClient == null)
                _botClient = new BaleClient(_botToken);
        }

        public void StartService()
        {
            IsActive = true;
            Task.Run(() =>
            {
                int offset = 0;
                //var a = new InlineKeyboardButton("🔺 A") { CallbackData = "B" };
                //var b = _botClient.GetMeAsync().Result;

                try
                {
                    while (true)
                    {
                        foreach (ChatStatus chatStatus in chatStatuses)
                            if (chatStatus.IsEnrolTimeOutElapsed())
                                chatStatuses.Remove(chatStatus);

                        var updates = _botClient.GetUpdatesAsync(offset, limit: 100).Result;
                        foreach (var update in updates)
                        {
                            if (update.Type == UpdateType.Message || update.Type == UpdateType.CallbackQuery)
                            {
                                string messageToShow = "";
                                ServerResult mobileResult = WebserviceAccess.GetMobileNumberByChatId(update.Message.Chat.Id);
                                if (mobileResult != null && !mobileResult.Success)
                                {
                                    ChatStatus registerStatus = chatStatuses.Find(x => x.ChatId == update.Message.Chat.Id);
                                    if (registerStatus != null)
                                    {
                                        switch (registerStatus.Status)
                                        {
                                            case RegisterStatus.WaitingForMobileNumber:
                                                string strMobile = update.Message.Text.Trim().Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");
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
                                                ServerResult otpResult = WebserviceAccess.ValidateOTP(registerStatus.MobileNumber, update.Message.Chat.Id, update.Message.Chat.Username, update.Message.Text.Trim());
                                                if (otpResult != null && otpResult.Success)
                                                {
                                                    messageToShow = otpResult.Message + "\n";
                                                    messageToShow = "فعالسازی برای شما با موفقیت انجام شد";
                                                    registerStatus.Status = RegisterStatus.Done;
                                                    chatStatuses.Remove(registerStatus);
                                                }
                                                else if (otpResult != null)
                                                {
                                                    messageToShow = otpResult.ErrorMessage;
                                                    chatStatuses.Remove(registerStatus);
                                                }
                                                else
                                                {
                                                    messageToShow = "مشکلی در ارتباط با سرور پیش آمده است.";
                                                }
                                                break;
                                            case RegisterStatus.Done:
                                                chatStatuses.Remove(registerStatus);
                                                break;
                                        }
                                    }
                                    else
                                    {
                                        chatStatuses.Add(new ChatStatus { ChatId = update.Message.Chat.Id, Status = RegisterStatus.WaitingForMobileNumber });
                                        messageToShow = ".برای فعالسازی بازوی بله لطفا شماره موبایل ثبت شده در طب نگار را وارد کنید";
                                    }
                                }


                                if (update.Type == UpdateType.Message)
                                {
                                    //var InlineKeyboard = new InlineKeyboardMarkup(new List<InlineKeyboardButton> {
                                    //    new InlineKeyboardButton("🔺 A"){ CallbackData = "B"},
                                    //     new InlineKeyboardButton("😏 C"){ CallbackData = "D"} ,
                                    //     new InlineKeyboardButton("🐶 E"){ CallbackData = "F"}
                                    //});


                                    _botClient.SendTextMessageAsync(update.Message.Chat.Id, messageToShow);
                                }
                                else
                                {
                                    _botClient.SendTextMessageAsync(update.CallbackQuery.Message.Chat.Id, update.CallbackQuery.Data);
                                    _botClient.AnswerCallbackQueryAsync(update.CallbackQuery.Id, "Yes");
                                }
                            }
                            else
                            {
                                _botClient.SendTextMessageAsync(update.Id, "Not Valid");
                            }
                            offset = update.Id + 1;
                        }
                    }
                }
                catch (Exception e)
                {
                    Logger.LogHelper.Log(Logger.LogTarget.File, Logger.LogType.Error, e.Message);
                }
                IsActive = false;
            });
        }

    }
}

