using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace Farsight
{
    public static class ApiClient
    {
        public static string BaseUrl { get; set; } = "http://localhost:5172";
        public static CurrentUser CurrentUser { get; set; }
        public static int? SessionCompanyId { get; set; }
        public static string AuthToken { get; set; }

        private static readonly HttpClient _httpClient = new HttpClient();
        private static readonly JavaScriptSerializer _serializer = new JavaScriptSerializer();

        static ApiClient()
        {
            _serializer.MaxJsonLength = int.MaxValue;
        }

        public static void SetAuthHeaders(string role, int? companyId, string token = null)
        {
            SessionCompanyId = companyId;
            if (!string.IsNullOrWhiteSpace(token))
            {
                AuthToken = token;
            }

            _httpClient.DefaultRequestHeaders.Remove("X-Role");
            _httpClient.DefaultRequestHeaders.Remove("X-CompanyId");
            _httpClient.DefaultRequestHeaders.Authorization = null;

            if (!string.IsNullOrWhiteSpace(AuthToken))
            {
                _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AuthToken);
            }

            if (!string.IsNullOrEmpty(role))
            {
                _httpClient.DefaultRequestHeaders.Add("X-Role", role);
            }

            if (SessionCompanyId.HasValue && SessionCompanyId.Value > 0)
            {
                _httpClient.DefaultRequestHeaders.Add("X-CompanyId", SessionCompanyId.Value.ToString());
            }
        }

        private static void HandleErrorResponse(HttpResponseMessage response, string content)
        {
            string errorMessage = null;
            if (!string.IsNullOrWhiteSpace(content))
            {
                try
                {
                    var dict = _serializer.Deserialize<Dictionary<string, object>>(content);
                    if (dict != null && dict.ContainsKey("message") && dict["message"] != null)
                    {
                        errorMessage = dict["message"].ToString();
                    }
                    else if (dict != null && dict.ContainsKey("errors") && dict["errors"] is Dictionary<string, object> errDict)
                    {
                        var msgs = new List<string>();
                        foreach (var kv in errDict)
                        {
                            if (kv.Value is object[] arr)
                            {
                                foreach (var item in arr)
                                {
                                    if (item != null) msgs.Add(item.ToString());
                                }
                            }
                            else if (kv.Value != null)
                            {
                                msgs.Add(kv.Value.ToString());
                            }
                        }
                        if (msgs.Count > 0)
                        {
                            errorMessage = string.Join(" ", msgs);
                        }
                    }
                    else if (dict != null && dict.ContainsKey("title") && dict["title"] != null)
                    {
                        errorMessage = dict["title"].ToString();
                    }
                }
                catch
                {
                    // Fallback to raw content if not JSON dictionary
                }
            }

            if (string.IsNullOrWhiteSpace(errorMessage))
            {
                errorMessage = string.IsNullOrWhiteSpace(content)
                    ? $"Request failed with status {(int)response.StatusCode} ({response.StatusCode})."
                    : content;
            }

            throw new ApplicationException(errorMessage);
        }

        public static async Task<T> GetAsync<T>(string endpoint)
        {
            var url = BaseUrl.TrimEnd('/') + "/" + endpoint.TrimStart('/');
            var response = await _httpClient.GetAsync(url).ConfigureAwait(false);
            var content = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                HandleErrorResponse(response, content);
            }

            return _serializer.Deserialize<T>(content);
        }

        public static async Task<T> PostAsync<T>(string endpoint, object payload)
        {
            var url = BaseUrl.TrimEnd('/') + "/" + endpoint.TrimStart('/');
            var json = _serializer.Serialize(payload);
            var httpContent = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, httpContent).ConfigureAwait(false);
            var content = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                HandleErrorResponse(response, content);
            }

            return _serializer.Deserialize<T>(content);
        }

        public static async Task<T> PutAsync<T>(string endpoint, object payload)
        {
            var url = BaseUrl.TrimEnd('/') + "/" + endpoint.TrimStart('/');
            var json = _serializer.Serialize(payload);
            var httpContent = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync(url, httpContent).ConfigureAwait(false);
            var content = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                HandleErrorResponse(response, content);
            }

            return _serializer.Deserialize<T>(content);
        }

        public static async Task DeleteAsync(string endpoint)
        {
            var url = BaseUrl.TrimEnd('/') + "/" + endpoint.TrimStart('/');
            var response = await _httpClient.DeleteAsync(url).ConfigureAwait(false);
            var content = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                HandleErrorResponse(response, content);
            }
        }
    }
}
