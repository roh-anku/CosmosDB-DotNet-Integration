using Newtonsoft.Json;

namespace CosmosDB_DotNet.API.Models.Domain
{
    public class Product
    {
        [JsonProperty("id")]
        public string Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
    }
}
