
// Maps MongoDbSettings section from appsettings.json
public class MongoDbSettings
{
    public string ConnectionString { get; set; } = null!;
    public string DatabaseName { get; set; } = null!;
    public string UsersCollectionName { get; set; } = null!;
    public string ItemsCollectionName { get; set; } = null!;
}