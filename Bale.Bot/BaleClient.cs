using System;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using static System.Net.Mime.MediaTypeNames;

namespace Bale.Bot
{
    public class BaleClient
    {
        private readonly string _token;
        private readonly HttpClient _http;

        public BaleClient(string token)
        {
            _token = token;
            _http = new HttpClient();
        }

        private string BaseUrl => $"https://tapi.bale.ai/bot{_token}/";

        public async Task<string> SendTextMessageAsync(long chatId, string text, IReplyMarkup replyMarkup = null)
        {
            var payload = new
            {
                chat_id = chatId,
                text = text,
                replyMarkup = replyMarkup
            };

            var json = JsonConvert.SerializeObject(payload);

            var res = await _http.PostAsync(
                BaseUrl + "sendMessage",
                new StringContent(json, Encoding.UTF8, "application/json"));

            return await res.Content.ReadAsStringAsync();
        }

        public async Task<string> SendDocumentAsync(long chatId, Stream fileStream, string document, string caption = "")
        {
            var content = new MultipartFormDataContent();
            content.Add(new StringContent(chatId.ToString()), "chat_id");
            content.Add(new StreamContent(fileStream), "document", document);
            content.Add(new StringContent(caption), "caption");

            var res = await _http.PostAsync(BaseUrl + "sendDocument", content);
            return await res.Content.ReadAsStringAsync();
        }

        public async Task<string> SendPhotoAsync(long chatId, Stream fileStream, string photo, string caption = "")
        {
            var content = new MultipartFormDataContent();
            content.Add(new StringContent(chatId.ToString()), "chat_id");
            content.Add(new StreamContent(fileStream), "photo", photo);
            content.Add(new StringContent(caption), "caption");

            var res = await _http.PostAsync(BaseUrl + "sendPhoto", content);
            return await res.Content.ReadAsStringAsync();
        }

        public async Task<Update[]> GetUpdatesAsync(long offset, long limit = 100)
        {
            var url = BaseUrl + $"getUpdates?offset={offset}&limit={limit}";
            var serverResposne = await _http.GetStringAsync(url);
            BaleUpdateResponse baleUpdateResponse = JsonConvert.DeserializeObject<BaleUpdateResponse>(serverResposne);
            return baleUpdateResponse.Result;
        }


        public async Task<string> AnswerCallbackQueryAsync(string id, string v)
        {
            var payload = new
            {
                callback_query_id = id,
                text = v,
            };

            var json = JsonConvert.SerializeObject(payload);

            var res = await _http.PostAsync(BaseUrl + "answerCallbackQuery", new StringContent(json, Encoding.UTF8, "application/json"));

            return await res.Content.ReadAsStringAsync();
        }

        public class BaleUpdateResponse
        {
            [JsonProperty("ok", Required = Required.Always)]
            public bool Success { get; set; }

            [JsonProperty("result", Required = Required.Default)]
            public Update[] Result { set; get; }
        }
    }
}
