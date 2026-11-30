using Newtonsoft.Json;
using System.Text;

namespace Orders.Infrastructure.HttpRequests
{
    public interface IBaseRequestBody
    {
    }

    public class JsonRequestBody : StringContent, IBaseRequestBody
    {
        public JsonRequestBody(object body)
            : base(
                JsonConvert.SerializeObject(body),
                Encoding.UTF8,
                "application/json")
        {
        }
    }

    public class FormDataRequestBody
        : FormUrlEncodedContent, IBaseRequestBody
    {
        public FormDataRequestBody(
            IEnumerable<KeyValuePair<string, string>> values)
            : base(values)
        {
        }
    }

    public class HttpRequestResult<TSuccess, TError>
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public TSuccess? SuccessResult { get; set; }
        public TError? ErrorResult { get; set; }
    }

    public interface IHttpRequestService
    {
        void AddOrSetHeader(string key, string value);
        void AddOrSetQueryParams(string key, string value);

        Task<HttpRequestResult<TSuccess, TError>> SendRequest<
            TSuccess,
            TError>(
                string url,
                HttpMethod method,
                IBaseRequestBody? requestBody = null);
    }
}
