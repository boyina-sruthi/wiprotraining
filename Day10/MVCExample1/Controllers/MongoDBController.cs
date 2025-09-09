using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

public class MongoDBController : Controller
{
    private readonly IMongoDatabase _database;

    public MongoDBController(IMongoDatabase database)
    {
        _database = database;
    }

    public IActionResult Index()
    {
        var collection = _database.GetCollection<dynamic>("MyCollection");
        var data = collection.Find(_ => true).ToList();
        return View(data);
    }
}
