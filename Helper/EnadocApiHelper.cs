using IndexSearchAPI.Models;
using System.Net;
using Newtonsoft.Json;
using IndexSearchAPI.Models;
using Microsoft.Extensions.Primitives;
using System.Text;
using System;
using Newtonsoft.Json.Linq;

namespace IndexSearchAPI.Helper
{
    public class EnadocApiHelper : IEnadocApiHelper
    {
        IConfiguration config = new ConfigurationBuilder().AddJsonFile("appsettings.json", optional: false, reloadOnChange: true).Build();

        public async Task<EnadocToken> GetAccessTokenAsyc(string clientId, string clientSecret, string authCode, string url)
        {
            string result = string.Empty;
            try
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri(url);
                    client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/x-www-form-urlencoded"));
                    var keyValues = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("client_id", clientId),
                        new KeyValuePair<string, string>("client_secret", clientSecret),
                        new KeyValuePair<string, string>("grant_type", "authorization_code"),
                        new KeyValuePair<string, string>("code", authCode)
                    };

                    var tokenResult = await client.PostAsync(url + "/api/v3/token", new FormUrlEncodedContent(keyValues));

                    var data = tokenResult.Content.ReadAsStringAsync().Result;

                    if (tokenResult.IsSuccessStatusCode)
                    {
                        return await Task.FromResult(JsonConvert.DeserializeObject<EnadocToken>(await tokenResult.Content.ReadAsStringAsync()));
                    }
                    else
                        return await Task.FromResult<EnadocToken>(null);
                }
            }
            catch (WebException ex)
            {
                string Statuscode = string.Empty;

                if (ex.Response is HttpWebResponse)
                {
                    HttpWebResponse response = (HttpWebResponse)ex.Response;
                    Statuscode = response.StatusCode.ToString();
                }

                var resp = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                string obj = JsonConvert.DeserializeObject(resp).ToString();
                return await Task.FromResult<EnadocToken>(null);
            }
        }

        public async Task<EnadocToken> GetRefreshTokenAsyc(string clientId, string clientSecret, string token, string url)
        {
            string result = string.Empty;
            try
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri(url);
                    client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/x-www-form-urlencoded"));
                    var keyValues = new List<KeyValuePair<string, string>>
                    {
                        new KeyValuePair<string, string>("client_id", clientId),
                        new KeyValuePair<string, string>("client_secret", clientSecret),
                        new KeyValuePair<string, string>("grant_type", "refresh_token"),
                        new KeyValuePair<string, string>("refresh_token", token)
                    };

                    var tokenResult = await client.PostAsync(url + "/api/v3/token", new FormUrlEncodedContent(keyValues));

                    var data = tokenResult.Content.ReadAsStringAsync().Result;

                    if (tokenResult.IsSuccessStatusCode)
                    {
                        return await Task.FromResult(JsonConvert.DeserializeObject<EnadocToken>(await tokenResult.Content.ReadAsStringAsync()));
                    }
                    else
                        return await Task.FromResult<EnadocToken>(null);
                }
            }
            catch (WebException ex)
            {
                string Statuscode = string.Empty;

                if (ex.Response is HttpWebResponse)
                {
                    HttpWebResponse response = (HttpWebResponse)ex.Response;
                    Statuscode = response.StatusCode.ToString();
                }

                var resp = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                string obj = JsonConvert.DeserializeObject(resp).ToString();
                return await Task.FromResult<EnadocToken>(null);
            }
        }

        public async Task<List<Library>> GetLibrariesAsync(string accessToken, string url)
        {
            string data = await Get(url, "/api/v3/libraries", accessToken);
            if (!String.IsNullOrEmpty(data))
            {
                List<Library> libraries = JsonConvert.DeserializeObject<List<Library>>(data);
                return await Task.FromResult(libraries);
            }
            else
                return await Task.FromResult<List<Library>>(null);
        }

        public async Task<List<IndexProperty>> GetIndexesAsync(string accessToken, long libraryId, string url)
        {
            string data = await Get(url, "/api/v3/libraries/" + libraryId + "/indexes?type=search", accessToken);
            if (!String.IsNullOrEmpty(data))
            {
                List<IndexProperty> indexProperty = JsonConvert.DeserializeObject<List<IndexProperty>>(data);
                return await Task.FromResult(indexProperty);
            }
            else
                return await Task.FromResult<List<IndexProperty>>(null);

        }

        private async Task<string> Get(string url, string rout, string accessToken)
        {
            string result = string.Empty;
            try
            {
                using (var client = new HttpClient())
                {
                    client.BaseAddress = new Uri(url);
                    client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("bearer", accessToken);
                    var userResult = client.GetAsync(url + rout).Result;

                    var data = await userResult.Content.ReadAsStringAsync();

                    if (userResult.IsSuccessStatusCode)
                    {
                        return await userResult.Content.ReadAsStringAsync();

                    }
                    else
                        return null;
                }

            }
            catch (WebException ex)
            {
                string Statuscode = string.Empty;

                if (ex.Response is HttpWebResponse)
                {
                    HttpWebResponse response = (HttpWebResponse)ex.Response;
                    Statuscode = response.StatusCode.ToString();
                }

                var resp = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();
                string obj = JsonConvert.DeserializeObject(resp).ToString();
                return null;
            }
        }

        public async Task<User> GetMe(string url, string accessToken)
        {
            try
            {
                var userData = await Get(url, "/api/v3/me", accessToken);

                if (userData != null)
                {
                    var user = JsonConvert.DeserializeObject<User>(userData);
                    return user;
                }
                else
                {
                    return null; 
                }
            }
            catch (JsonException ex)
            {
                return null;
            }
        }

        public async Task<string> GetAuthorizationUrl()
        {
            string url = config["ApiSettings:EnadocBaseUrl"]+"api/v3/authorization/url";

            using (HttpClient client = new HttpClient())
            {
                var parameters = new System.Collections.Generic.Dictionary<string, string>
                {
                    { "ClientId", config["AppAccess:clientId"]},
                    { "RedirectUri", config["ApiSettings:RedirectAPIAuthntication"]}
                };
                var content = new FormUrlEncodedContent(parameters);
                HttpResponseMessage response = await client.PostAsync(url, content);

                if (response.IsSuccessStatusCode)
                {
                    string responseBody = await response.Content.ReadAsStringAsync();
                    Console.WriteLine("Authorization URL: " + responseBody);
                    return await response.Content.ReadAsStringAsync();
                }
                else
                {
                    Console.WriteLine("Failed to get authorization URL. Status code: " + response.StatusCode);
                    return null;
                }
            }
        }

        public async Task<string> GetReport(string url, string requestBody, string accesstoken )
        {
            using (HttpClient httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", accesstoken);
                var content = new StringContent(requestBody, Encoding.UTF8, "application/json");

                try
                {
                    HttpResponseMessage response = await httpClient.PostAsync(url + "/api/v3/documents/search/multiple", content);
                    if (response.IsSuccessStatusCode)
                    {
                        string responseData = await response.Content.ReadAsStringAsync();
                        Console.WriteLine(responseData);

                        return responseData;
                    }
                    else
                    {
                        Console.WriteLine($"Failed to make request. Status code: {response.StatusCode}");
                        return response.StatusCode.ToString();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"An error occurred: {ex.Message}");
                    return ex.ToString();
                }

            }
        }


        public async Task<string> getDocumentUrl(string url, string requestBody, string accessToken)
        {
            dynamic requestBodyObject = JsonConvert.DeserializeObject(requestBody);
            string documentToken = requestBodyObject.ReferenceID;

            string data = await Get(url, "/api/v3/documents/" + documentToken + "/url", accessToken);
            if (!string.IsNullOrEmpty(data))
            {
                /*JObject jsonObject = JObject.Parse(data);
                string urlValue = jsonObject["url"].ToString();*/
                return await Task.FromResult(data);
            }
            else
            {
                return await Task.FromResult<string>(null);
            }
        }
    }
}
