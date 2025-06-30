using System.Text.Json.Serialization;
internal struct Secrets {
    [JsonPropertyName("token")]
    public string Token {get; set;}
}