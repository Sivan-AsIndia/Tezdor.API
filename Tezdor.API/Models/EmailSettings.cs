namespace Tezdor.API.Models;

public sealed class EmailSettings
{
    public required string SmtpHost { get; set; }
    public int SmtpPort { get; set; }
    public required string SmtpUsername { get; set; }
    public required string SmtpPassword { get; set; }
    public required string SenderEmail { get; set; }
    public required string SenderName { get; set; }
}
