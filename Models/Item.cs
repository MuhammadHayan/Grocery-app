using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

public class Item
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; } // Optional for creation, MongoDB generates this

    public required string Name { get; set; } // Mandatory

    public required string Description { get; set; } 

    [Range(1, 10000)] // Good practice to prevent 0 or negative prices
    public required int Price { get; set; } 
}
