using System.Text.Json.Serialization;

namespace QCmd.Models
{
    public class CmdItem
    {
        [JsonPropertyName("linux")]
        public string Linux { get; set; } = default!;
        [JsonPropertyName("powershell")]
        public string PowerShell { get; set; } = default!;
        [JsonPropertyName("description")]
        public string Description { get; set; } = default!;
        [JsonPropertyName("example")]
        public string Example { get; set; } = default!;
    }
}
