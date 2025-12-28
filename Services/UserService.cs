using Microsoft.Extensions.Options;
using MongoDB.Driver;

public class UsersService
{
    private readonly IMongoCollection<User> _usersCollection;

    public UsersService(IOptions<MongoDbSettings> settings, IMongoClient mongoClient)
    {
        var database = mongoClient.GetDatabase(settings.Value.DatabaseName);
        _usersCollection = database.GetCollection<User>(settings.Value.UsersCollectionName);
    }

    public async Task<List<User>> GetAsync() => 
        await _usersCollection.Find(_ => true).ToListAsync();

    public async Task CreateAsync(User newUser) => 
        await _usersCollection.InsertOneAsync(newUser);

    // Add more methods for GetById, Update, and Delete as needed
}
