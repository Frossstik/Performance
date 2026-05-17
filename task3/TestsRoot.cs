using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace task3
{
    public class TestsRoot
    {
        [JsonPropertyName("tests")]
        public List<Test> Tests { get; set; }
    }
}
