// Copyright Information
// ==================================
// AutoLot - AutoLot.Blazor.Models - ApiServiceSettings.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/12/07
// ==================================

namespace AutoLot.Blazor.Models.ViewModels;

public class ApiServiceSettings
{
    [Required]
    public string BaseUri { get; set; }

    [Required]
    public string CarBaseUri { get; set; }

    [Required]
    public string MakeBaseUri { get; set; }

    public int MajorVersion { get; set; }
    public int MinorVersion { get; set; }
    public string Status { get; set; }

    public string ApiVersion =>
        string.IsNullOrWhiteSpace(Status)
        ? $"{MajorVersion}.{MinorVersion}"
        : $"{MajorVersion}.{MinorVersion}-{Status}";
}