namespace CosmosDB_DotNet.API.Models.Domain
{
    public class Order
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public List<Guid>? ProductIds { get; set; }
    }
}
