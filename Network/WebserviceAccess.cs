using Logger;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Net;
using System.Text;
using BaleService.Model;

namespace BaleService.Network
{
    public class WebserviceAccess
    {
        private static string _baseUrl;
        public static string BaseUrl
        {
            get { return _baseUrl; }
            set { _baseUrl = value; }
        }

        private static string _username;
        public static string UserName
        {
            get { return _username; }
            set { _username = value; }
        }

        private static string _password;
        public static string Password
        {
            get { return _password; }
            set { _password = value; }
        }

        private static AuthenticationData _authenticationData = null;

        public static string Login(string username, string password)
        {
            string result = null;
            _username = username;
            _password = password;
            try
            {
                using (var client = new WebClient())
                {
                    client.Headers.Add("Content-Type:application/json;charset=utf-8");
                    client.Headers.Add("Accept:*/*");
                    JObject body = new JObject();
                    body.Add("un", username);
                    body.Add("pwd", password);
                    var resultUrl = client.UploadData(getWsUrl(true) + "ServiceLogin3", "POST", Encoding.UTF8.GetBytes(body.ToString()));

                    try
                    {
                        BarsaAuthAjax barsaAjax = JsonConvert.DeserializeObject<BarsaAuthAjax>(Encoding.UTF8.GetString(resultUrl));
                        if (barsaAjax == null)
                        {
                            _authenticationData = null;
                            result = "Server not responding!";
                        }
                        else if (barsaAjax.succeed)
                        {
                            result = "Success";
                            _authenticationData = barsaAjax.data;
                        }
                        else
                        {
                            _authenticationData = null;
                            return barsaAjax.error.userMessage;
                        }
                    }
                    catch (Exception e)
                    {
                        _authenticationData = null;
                        return e.Message;
                    }
                }
            }
            catch (Exception e)
            {
                result = e.Message;
                LogHelper.Log(LogTarget.File, LogType.Error, string.Format("An error occurred during the use of ServiceLogin3 webservice. {0} | {1} | {2}", e.Message, e.StackTrace, e.InnerException));
            }

            return result;
        }

        public static ServerResult SendOTP(string mobileNumber, long chatId, string telegramId)
        {
            ServerResult result = null;

            if (_authenticationData == null)
                Login(_username, _password);

            if (_authenticationData == null)
                return result;

            try
            {
                using (var client = new WebClient())
                {
                    client.Headers.Add("Content-Type", "application/json;charset=utf-8");
                    client.Headers.Add("Accept", "application/json");
                    client.Headers.Add("Authorization", _authenticationData.token);
                    client.Headers.Add("sth", _authenticationData.sth);
                    client.QueryString.Add("mobileNumber", mobileNumber);
                    client.QueryString.Add("chatId", chatId.ToString());
                    client.QueryString.Add("telId", telegramId);

                    var resultUrl = client.DownloadString(getWsUrl(false) + "SendOTP");
                    BarsaAjax barsaAjax = JsonConvert.DeserializeObject<BarsaAjax>(resultUrl);

                    if (barsaAjax.succeed)
                    {
                        try
                        {
                            result = JsonConvert.DeserializeObject<ServerResult>(barsaAjax.data);
                        }
                        catch (Exception e)
                        {
                            LogHelper.Log(LogTarget.File, LogType.Error, string.Format("There was an error when calling SendOTP webservice. {0} | {1} | {2}", e.Message, e.StackTrace, e.InnerException));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Unauthorized"))
                    Login(_username, _password);
                LogHelper.Log(LogTarget.File, LogType.Error, string.Format("There was an error when calling SendOTP webservice. {0} | {1} | {2}", ex.Message, ex.StackTrace, ex.InnerException));
            }

            return result;
        }

        public static ServerResult ValidateOTP(string mobileNumber, long chatId, string telegramId, string otp)
        {
            ServerResult result = null;

            if (_authenticationData == null)
                Login(_username, _password);

            if (_authenticationData == null)
                return result;

            try
            {
                using (var client = new WebClient())
                {
                    client.Headers.Add("Content-Type", "application/json;charset=utf-8");
                    client.Headers.Add("Accept", "application/json");
                    client.Headers.Add("Authorization", _authenticationData.token);
                    client.Headers.Add("sth", _authenticationData.sth);
                    client.QueryString.Add("mobileNumber", mobileNumber);
                    client.QueryString.Add("chatId", chatId.ToString());
                    client.QueryString.Add("telId", telegramId);
                    client.QueryString.Add("otp", otp);

                    var resultUrl = client.DownloadString(getWsUrl(false) + "ValidateOTP");
                    BarsaAjax barsaAjax = JsonConvert.DeserializeObject<BarsaAjax>(resultUrl);

                    if (barsaAjax.succeed)
                    {
                        try
                        {
                            result = JsonConvert.DeserializeObject<ServerResult>(barsaAjax.data);
                        }
                        catch (Exception e)
                        {
                            LogHelper.Log(LogTarget.File, LogType.Error, string.Format("There was an error when calling ValidateOTP webservice. {0} | {1} | {2}", e.Message, e.StackTrace, e.InnerException));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Unauthorized"))
                    Login(_username, _password);
                LogHelper.Log(LogTarget.File, LogType.Error, string.Format("There was an error when calling ValidateOTP webservice. {0} | {1} | {2}", ex.Message, ex.StackTrace, ex.InnerException));
            }

            return result;
        }

        public static ServerResult GetMobileNumberByChatId(long chatId)
        {
            ServerResult result = null;

            if (_authenticationData == null)
                Login(_username, _password);

            if (_authenticationData == null)
                return result;

            try
            {
                using (var client = new WebClient())
                {
                    client.Headers.Add("Content-Type", "application/json;charset=utf-8");
                    client.Headers.Add("Accept", "application/json");
                    client.Headers.Add("Authorization", _authenticationData.token);
                    client.Headers.Add("sth", _authenticationData.sth);
                    client.QueryString.Add("chatId", chatId.ToString());

                    var resultUrl = client.DownloadString(getWsUrl(false) + "GetMobileNumberByChatId");
                    BarsaAjax barsaAjax = JsonConvert.DeserializeObject<BarsaAjax>(resultUrl);

                    if (barsaAjax.succeed)
                    {
                        try
                        {
                            result = JsonConvert.DeserializeObject<ServerResult>(barsaAjax.data);
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(string.Format("Error in calling GetMobileNumberByChatId. {0} | {1} | {2}", e.Message, e.StackTrace, e.InnerException));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Unauthorized"))
                    Login(_username, _password);
                Console.WriteLine(string.Format("Error in calling GetMobileNumberByChatId. {0} | {1} | {2}", ex.Message, ex.StackTrace, ex.InnerException));
            }

            return result;
        }

        public static ServerResult GetBaleBotToken()
        {
            ServerResult result = null;

            if (_authenticationData == null)
                Login(_username, _password);

            if (_authenticationData == null)
                return result;

            try
            {
                using (var client = new WebClient())
                {
                    client.Headers.Add("Content-Type", "application/json;charset=utf-8");
                    client.Headers.Add("Accept", "application/json");
                    client.Headers.Add("Authorization", _authenticationData.token);
                    client.Headers.Add("sth", _authenticationData.sth);

                    var resultUrl = client.DownloadString(getWsUrl(false) + "GetBaleBotToken");
                    BarsaAjax barsaAjax = JsonConvert.DeserializeObject<BarsaAjax>(resultUrl);

                    if (barsaAjax.succeed)
                    {
                        try
                        {
                            result = JsonConvert.DeserializeObject<ServerResult>(barsaAjax.data);
                        }
                        catch (Exception e)
                        {
                            LogHelper.Log(LogTarget.File, LogType.Error, string.Format("There was an error when calling GetBaleBotToken webservice. {0} | {1} | {2}", e.Message, e.StackTrace, e.InnerException));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Unauthorized"))
                    Login(_username, _password);
                LogHelper.Log(LogTarget.File, LogType.Error, string.Format("There was an error when calling GetBaleBotToken webservice. {0} | {1} | {2}", ex.Message, ex.StackTrace, ex.InnerException));
            }

            return result;
        }

        public static ServerResult GetTelegramMessageQueue()
        {
            ServerResult result = null;

            if (_authenticationData == null)
                Login(_username, _password);

            if (_authenticationData == null)
                return result;

            try
            {
                using (var client = new WebClient())
                {
                    client.Headers.Add("Content-Type", "application/json;charset=utf-8");
                    client.Headers.Add("Accept", "application/json");
                    client.Headers.Add("Authorization", _authenticationData.token);
                    client.Headers.Add("sth", _authenticationData.sth);

                    var resultUrl = client.DownloadString(getWsUrl(false) + "GetTelegramMessageQueue");
                    BarsaAjax barsaAjax = JsonConvert.DeserializeObject<BarsaAjax>(resultUrl);

                    if (barsaAjax.succeed)
                    {
                        try
                        {
                            result = JsonConvert.DeserializeObject<ServerResult>(barsaAjax.data);
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(string.Format("Error in calling GetMobileNumberByChatId. {0} | {1} | {2}", e.Message, e.StackTrace, e.InnerException));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Unauthorized"))
                    Login(_username, _password);
                Console.WriteLine(string.Format("Error in calling GetMobileNumberByChatId. {0} | {1} | {2}", ex.Message, ex.StackTrace, ex.InnerException));
            }

            return result;
        }

        public static ServerResult SetTelegramMessageStatus(long requestId, RequestStatus status, string comment)
        {
            ServerResult result = null;

            if (_authenticationData == null)
                Login(_username, _password);

            if (_authenticationData == null)
                return result;

            try
            {
                using (var client = new WebClient())
                {
                    client.Headers.Add("Content-Type", "application/json;charset=utf-8");
                    client.Headers.Add("Accept", "application/json");
                    client.Headers.Add("Authorization", _authenticationData.token);
                    client.Headers.Add("sth", _authenticationData.sth);
                    client.QueryString.Add("requestId", requestId.ToString());
                    client.QueryString.Add("status", ((int)status).ToString());
                    client.QueryString.Add("comment", comment);

                    var resultUrl = client.DownloadString(getWsUrl(false) + "SetTelegramMessageStatus");
                    BarsaAjax barsaAjax = JsonConvert.DeserializeObject<BarsaAjax>(resultUrl);

                    if (barsaAjax.succeed)
                    {
                        try
                        {
                            result = JsonConvert.DeserializeObject<ServerResult>(barsaAjax.data);
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(string.Format("Error in calling GetMobileNumberByChatId. {0} | {1} | {2}", e.Message, e.StackTrace, e.InnerException));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Unauthorized"))
                    Login(_username, _password);
                Console.WriteLine(string.Format("Error in calling GetMobileNumberByChatId. {0} | {1} | {2}", ex.Message, ex.StackTrace, ex.InnerException));
            }

            return result;
        }

        public static ServerResult GetTelegramMessageStatus(long requestId)
        {
            ServerResult result = null;

            if (_authenticationData == null)
                Login(_username, _password);

            if (_authenticationData == null)
                return result;

            try
            {
                using (var client = new WebClient())
                {
                    client.Headers.Add("Content-Type", "application/json;charset=utf-8");
                    client.Headers.Add("Accept", "application/json");
                    client.Headers.Add("Authorization", _authenticationData.token);
                    client.Headers.Add("sth", _authenticationData.sth);
                    client.QueryString.Add("requestId", requestId.ToString());

                    var resultUrl = client.DownloadString(getWsUrl(false) + "GetTelegramMessageStatus");
                    BarsaAjax barsaAjax = JsonConvert.DeserializeObject<BarsaAjax>(resultUrl);

                    if (barsaAjax.succeed)
                    {
                        try
                        {
                            result = JsonConvert.DeserializeObject<ServerResult>(barsaAjax.data);
                        }
                        catch (Exception e)
                        {
                            Console.WriteLine(string.Format("Error in calling GetMobileNumberByChatId. {0} | {1} | {2}", e.Message, e.StackTrace, e.InnerException));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("Unauthorized"))
                    Login(_username, _password);
                Console.WriteLine(string.Format("Error in calling GetMobileNumberByChatId. {0} | {1} | {2}", ex.Message, ex.StackTrace, ex.InnerException));
            }

            return result;
        }

        public static byte[] GetFileFromServer(string key)
        {
            if (_authenticationData == null)
                Login(_username, _password);

            if (_authenticationData == null)
                return null;

            try
            {
                using (var client = new WebClient())
                {
                    client.Headers.Add("Content-Type", "application/json;charset=utf-8");
                    client.Headers.Add("Accept", "application/json");
                    client.Headers.Add("Authorization", _authenticationData.token);
                    client.Headers.Add("sth", _authenticationData.sth);
                    client.QueryString.Add("fileKey", key);
                    var result = client.DownloadData(getWsUrl(false) + "GetFile");
                    return result;
                }
            }
            catch (Exception e)
            {
                LogHelper.Log(LogTarget.File, LogType.Error, e.Message);
                return null;
            }
        }

        private static string getWsUrl(bool authenticationUrl)
        {
            var baseUrl = _baseUrl;
            if (string.IsNullOrEmpty(baseUrl))
                return baseUrl;

            if (!baseUrl.EndsWith("/"))
                baseUrl += "/";
            if (!authenticationUrl)
                baseUrl += "api/custom/";
            else
                baseUrl += "api/auth/";

            return baseUrl;
        }

    }
}
