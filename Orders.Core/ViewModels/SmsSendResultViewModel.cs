namespace Orders.Core.ViewModels
{
    public class SmsSendResultViewModel
    {
        public bool Success { get; set; }
        public int StatusCode { get; set; }
        public object? Response { get; set; }
    }
}
