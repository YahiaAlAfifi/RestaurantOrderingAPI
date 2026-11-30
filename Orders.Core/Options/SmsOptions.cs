namespace Orders.Core.Options
{
    public class SmsOptions
    {
        public string BaseUrl { get; set; } = string.Empty;
        public string AppSid { get; set; } = string.Empty;
        public string SenderId { get; set; } = string.Empty;
        public string ResponseType { get; set; } = "json";
        public string CorrelationId { get; set; } = string.Empty;
        public string BaseEncode { get; set; } = "true";
        public string StatusCallback { get; set; } = string.Empty;
        public string Async { get; set; } = "false";
        public string Authorization { get; set; } = string.Empty;
    }
}
