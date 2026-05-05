using CollectorApp.Api.Enums;

namespace CollectorApp.Api.Models;

public class Barcode
{
    public int Id { get; set; }

    public string Value { get; set; } = string.Empty;

    public BarcodeFormat Format { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}