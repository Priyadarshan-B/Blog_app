using Blog_App.Models;
using MongoDB.Driver;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace Blog_App.Services
{
    public class MongoUserService
    {
        private readonly IMongoCollection<MongoUser> _users;


        public MongoUserService()
        {
            try
            {
                var connectionString = "mongodb://10.0.2.2:27017";
                // var connectionString = "mongodb://priyan:Priyan%402004@ac-dtuyzyz-shard-00-00.eomizaj.mongodb.net:27017,ac-dtuyzyz-shard-00-01.eomizaj.mongodb.net:27017,ac-dtuyzyz-shard-00-02.eomizaj.mongodb.net:27017/blog_app?ssl=true&replicaSet=atlas-xyz-shard-0&authSource=admin&retryWrites=true&w=majority";
                // var connectionString = "mongodb://priyan:Priyan%402004@cluster0-shard-00-00.eomizaj.mongodb.net:27017,cluster0-shard-00-01.eomizaj.mongodb.net:27017,cluster0-shard-00-02.eomizaj.mongodb.net:27017/blog_app?ssl=true&replicaSet=atlas-abcde-shard-0&authSource=admin&retryWrites=true&w=majority";

                var settings = MongoClientSettings.FromConnectionString(connectionString);
                settings.ServerSelectionTimeout = TimeSpan.FromSeconds(5);
                var client = new MongoClient(settings);
                var database = client.GetDatabase("blog_app");
                _users = database.GetCollection<MongoUser>("users");

                Console.WriteLine("Successfully connected to MongoDB.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error connecting to MongoDB: {ex.Message}");

                _users = null;

            }
        }

        public async Task UpsertUserAsync(MongoUser user)
        {
            if (_users == null)
            {
                Console.WriteLine("MongoDB connection not established. Skipping user upsert.");
                return;
            }
            var filter = Builders<MongoUser>.Filter.Eq(u => u.Email, user.Email);
            var update = Builders<MongoUser>.Update
                .Set(u => u.Name, user.Name)
                .Set(u => u.LastSignInAt, user.LastSignInAt)
                .Set(u => u.Provider, user.Provider)
                .Set(u => u.AvatarUrl, user.AvatarUrl)
                .SetOnInsert(u => u.CreatedAt, user.CreatedAt);

            await _users.UpdateOneAsync(filter, update, new UpdateOptions { IsUpsert = true });
        }


    }
}