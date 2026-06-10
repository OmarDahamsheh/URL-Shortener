namespace UrlShortener.Domain.Entities;

public class ClickEvent
{
    public Guid Id { get; set; } 
    public Guid ShortenedUrlId { get; set; }
    public DateTime ClickedAt { get; set; }
    public string? Country { get; set; }
    public string? City { get; set; }
    public string? DeviceType { get; set; }
    public string? Browser { get; set; }
    public string? OperatingSystem { get; set; }
    public string? Referrer { get; set; }
    public string? IpAddress { get; set; }
    public ShortenedUrl ShortenedUrl { get; set; } = null!;
}