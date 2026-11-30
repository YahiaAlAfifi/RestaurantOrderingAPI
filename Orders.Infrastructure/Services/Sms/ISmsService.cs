using Orders.Core.ViewModels;

namespace Orders.Infrastructure.Services.Sms
{
    public interface ISmsService
    {
        Task<SmsSendResultViewModel> Send(
            string mobile,
            string message);
    }
}
