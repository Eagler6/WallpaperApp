using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace WallpaperApp.Contracts.Dtos;

public class UnsplashResponse
{
    [JsonPropertyName("results")]
    public List<UnsplashPhoto> Results { get; set; } = new();
}

public class UnsplashPhoto
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("width")]
    public int Width { get; set; }

    [JsonPropertyName("height")]
    public int Height { get; set; }

    [JsonPropertyName("likes")]
    public int Likes { get; set; }

    [JsonPropertyName("urls")]
    public UnsplashUrls Urls { get; set; } = new();
}

public class UnsplashUrls
{
    [JsonPropertyName("regular")]
    public string Regular { get; set; } = string.Empty;
    
    [JsonPropertyName("full")]
    public string Full { get; set; } = string.Empty;
}