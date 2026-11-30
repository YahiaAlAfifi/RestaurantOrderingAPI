using Newtonsoft.Json;

namespace Orders.Infrastructure.HttpRequests
{
    public class HttpRequestService : IHttpRequestService
    {
        private readonly HttpClient _httpClient;
        private readonly Dictionary<string, string> _headers =
            new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, string> _queryParams =
            new(StringComparer.OrdinalIgnoreCase);

        public HttpRequestService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public void AddOrSetHeader(string key, string value)
        {
            _headers[key] = value;
        }

        public void AddOrSetQueryParams(string key, string value)
        {
            _queryParams[key] = value;
        }

        public async Task<HttpRequestResult<TSuccess, TError>>
            SendRequest<TSuccess, TError>(
                string url,
                HttpMethod method,
                IBaseRequestBody? requestBody = null)
        {
            try
            {
                using var message = new HttpRequestMessage(
                    method,
                    BuildRequestUrl(url));

                foreach (var header in _headers)
                {
                    message.Headers.TryAddWithoutValidation(
                        header.Key,
                        header.Value);
                }

                if (requestBody is HttpContent content)
                {
                    message.Content = content;
                }

                using var response =
                    await _httpClient.SendAsync(message);
                var responseBody =
                    await response.Content.ReadAsStringAsync();

                var result = new HttpRequestResult<TSuccess, TError>
                {
                    Success = response.IsSuccessStatusCode,
                    StatusCode = (int)response.StatusCode
                };

                if (response.IsSuccessStatusCode)
                {
                    result.SuccessResult =
                        Deserialize<TSuccess>(responseBody);
                }
                else
                {
                    result.ErrorResult =
                        Deserialize<TError>(responseBody);
                }

                return result;
            }
            finally
            {
                _headers.Clear();
                _queryParams.Clear();
            }
        }

        private string BuildRequestUrl(string url)
        {
            if (_queryParams.Count == 0)
            {
                return url;
            }

            var query = string.Join(
                "&",
                _queryParams.Select(item =>
                    $"{Uri.EscapeDataString(item.Key)}=" +
                    $"{Uri.EscapeDataString(item.Value)}"));

            var separator = url.Contains('?') ? "&" : "?";
            return $"{url}{separator}{query}";
        }

        private static TResult? Deserialize<TResult>(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return default;
            }

            return JsonConvert.DeserializeObject<TResult>(value);
        }
    }
}
