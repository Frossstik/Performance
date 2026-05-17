using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace task3
{
    public class Test
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; }

        [JsonPropertyName("value")]
        public string Value { get; set; }

        [JsonPropertyName("values")]
        public List<Test>? Values { get; set; }
    }
}
