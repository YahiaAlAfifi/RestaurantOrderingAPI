using System.ComponentModel.DataAnnotations;

namespace Orders.Core.Dtos
{
    public class SendSmsDto
    {
        [Required]
        public string Mobile { get; set; } = string.Empty;

        [Required]
        public string Message { get; set; } = string.Empty;
    }
}
