using Microsoft.Extensions.Options;
using Orders.Core.Options;
using Orders.Core.ViewModels;
using Orders.Infrastructure.HttpRequests;

namespace Orders.Infrastructure.Services.Sms
{
    public class SmsService : ISmsService
    {
        private readonly IHttpRequestService _httpRequestService;
        private readonly SmsOptions _smsOptions;

        public SmsService(
            IHttpRequestService httpRequestService,
            IOptions<SmsOptions> options)
        {
            _httpRequestService = httpRequestService;
            _smsOptions = options.Value;
        }

        public async Task<SmsSendResultViewModel> Send(
            string mobile,
            string message)
        {
            if (string.IsNullOrWhiteSpace(_smsOptions.BaseUrl))
            {
                throw new InvalidOperationException(
                    "SMS provider settings are not configured.");
            }

            _httpRequestService.AddOrSetQueryParams(
                "AppSid",
                _smsOptions.AppSid);
            _httpRequestService.AddOrSetQueryParams(
                "SenderID",
                _smsOptions.SenderId);
            _httpRequestService.AddOrSetQueryParams("Body", message);
            _httpRequestService.AddOrSetQueryParams(
                "Recipient",
                mobile);
            _httpRequestService.AddOrSetQueryParams(
                "ResponseType",
                _smsOptions.ResponseType);
            _httpRequestService.AddOrSetQueryParams(
                "CorrelationID",
                _smsOptions.CorrelationId);
            _httpRequestService.AddOrSetQueryParams(
                "BaseEncode",
                _smsOptions.BaseEncode);
            _httpRequestService.AddOrSetQueryParams(
                "StatusCallback",
                _smsOptions.StatusCallback);
            _httpRequestService.AddOrSetQueryParams(
                "Async",
                _smsOptions.Async);

            _httpRequestService.AddOrSetHeader(
                "Accept",
                "application/json");

            if (!string.IsNullOrWhiteSpace(
                _smsOptions.Authorization))
            {
                _httpRequestService.AddOrSetHeader(
                    "Authorization",
                    _smsOptions.Authorization);
            }

            var result = await _httpRequestService.SendRequest<
                object,
                object>(
                    _smsOptions.BaseUrl,
                    HttpMethod.Get);

            return new SmsSendResultViewModel
            {
                Success = result.Success,
                StatusCode = result.StatusCode,
                Response = result.Success
                    ? result.SuccessResult
                    : result.ErrorResult
            };
        }
    }
}
