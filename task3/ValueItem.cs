using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace task3
{
    public class ValueItem
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("value")]
        public string Value { get; set; }
    }
}
