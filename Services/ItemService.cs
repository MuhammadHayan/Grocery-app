using Microsoft.Extensions.Options;
using MongoDB.Driver;

public class ItemsService
{
    private readonly IMongoCollection<Item> _itemsCollection;

    public ItemsService(IOptions<MongoDbSettings> settings, IMongoClient mongoClient)
    {
        var database = mongoClient.GetDatabase(settings.Value.DatabaseName);
        _itemsCollection = database.GetCollection<Item>(settings.Value.ItemsCollectionName);
    }

    public async Task<List<Item>> GetAsync() => 
        await _itemsCollection.Find(_ => true).ToListAsync();

    public async Task CreateAsync(Item newItem) => 
        await _itemsCollection.InsertOneAsync(newItem);
}
