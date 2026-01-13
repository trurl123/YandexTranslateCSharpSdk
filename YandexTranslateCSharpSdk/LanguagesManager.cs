using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Xml;

namespace YandexTranslateCSharpSdk
{
    /// <summary>
    /// Wrapper for Get the list of supported languages methods
    /// https://tech.yandex.com/translate/doc/dg/reference/getLangs-docpage/
    /// </summary>
    internal class LanguagesManager(string apiKey)
    {
        internal async Task<List<string>> GetLanguagesXmlAsync()
        {
            var languages = new List<string>();
            var response = await PostDataAsync("https://translate.yandex.net/api/v1.5/tr/getLangs?", "application/xml");
            var xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(response);            
            var list = xmlDoc.GetElementsByTagName("Item");
            foreach(XmlNode node in list)
            {
                var value = node.Attributes?["key"]?.Value;
                if (value != null)
                    languages.Add(value);
            }
            return languages;
        }

        internal async Task<List<string>> GetLanguagesJsonAsync()
        {            
            var response = await PostDataAsync("https://translate.yandex.net/api/v1.5/tr.json/getLangs?", "application/json");
            var dict = JsonConvert.DeserializeObject<Dictionary<string, object>>(response);
            var lang = JsonConvert.DeserializeObject<Dictionary<string, object>>(dict?["langs"].ToString() ?? throw new InvalidOperationException());
            return new List<string>(lang!.Keys);           
        }

        private async Task<string> PostDataAsync(string url, string mediaType)
        {
            try
            {
                using (var httpClient = new HttpClient())
                {
                    httpClient.BaseAddress = new Uri(url);

                    httpClient.DefaultRequestHeaders
                      .Accept
                      .Add(new MediaTypeWithQualityHeaderValue(mediaType));

                    var request = new HttpRequestMessage(HttpMethod.Post,
                        "");

                    var postData = new List<KeyValuePair<string, string>>();
                    postData.Add(new KeyValuePair<string, string>("key", apiKey));
                    postData.Add(new KeyValuePair<string, string>("ui", "en"));

                    HttpContent content = new FormUrlEncodedContent(postData);
                    request.Content = content;
                    var response = await httpClient.SendAsync(request)
                           .ContinueWith((postTask) => postTask.Result.EnsureSuccessStatusCode());
                    return await response.Content.ReadAsStringAsync();
                }
            }
            catch(HttpRequestException)
            {
                throw new YandexTranslateException(
                    "Bad parameters or other problem communicating Yandex.Translate API");
            }
        }
    }
}
