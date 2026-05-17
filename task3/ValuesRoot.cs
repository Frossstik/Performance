using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace task3
{
    public class ValuesRoot
    {
        [JsonPropertyName("values")]
        public List<ValueItem> Values { get; set; }
    }
}
