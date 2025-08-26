using Blog_App.Models;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using Supabase;
using System.Threading.Tasks;

namespace Blog_App.Services
{
    public class MongoService
    {
        private readonly IMongoCollection<BlogPost> _posts;
        private readonly IMongoCollection<MongoUser> _users;
        private readonly SupabaseStorageService _supabaseStorage;

        public MongoService(
            IConfiguration config,
            Supabase.Client supabaseClient,
            SupabaseStorageService supabaseStorageService)
        {
            var connectionString = "mongodb://10.0.2.2:27017";
            var dbName = "blog_app";

            var client = new MongoClient(connectionString);
            var db = client.GetDatabase(dbName);

            _posts = db.GetCollection<BlogPost>("Posts");
            _users = db.GetCollection<MongoUser>("users");
            _supabaseStorage = supabaseStorageService;
        }

        public async Task<List<BlogPost>> GetPostsAsync()
        {
            var posts = await _posts
                .Find(_ => true)
                .SortByDescending(p => p.DatePosted)
                .ToListAsync();

            var emails = posts.Select(p => p.Author).Distinct().ToList();

            var users = await _users
                .Find(u => emails.Contains(u.Email))
                .ToListAsync();

            foreach (var post in posts)
            {
                var user = users.FirstOrDefault(u => u.Email == post.Author);
                if (user != null)
                    post.Author = user.Name;
            }

            return posts;
        }

        public async Task AddPostAsync(BlogPost post)
        {
            await _posts.InsertOneAsync(post);

            // await _supabaseStorage.AddPostAsync(post);
        }

        public async Task LikePostAsync(string postId, string userEmail)
        {
            var post = await _posts.Find(p => p.Id == postId).FirstOrDefaultAsync();
            if (post == null) return;

            if (!post.LikedBy.Contains(userEmail))
            {
                post.LikedBy.Add(userEmail);
                await _posts.ReplaceOneAsync(p => p.Id == postId, post);
            }
        }

        public async Task DislikePostAsync(string postId, string userEmail, string reason)
        {
            var post = await _posts.Find(p => p.Id == postId).FirstOrDefaultAsync();
            if (post == null) return;

            if (!post.DislikedBy.Any(d => d.UserEmail == userEmail))
            {
                post.DislikedBy.Add(new DislikeInfo
                {
                    UserEmail = userEmail,
                    Reason = reason
                });

                await _posts.ReplaceOneAsync(p => p.Id == postId, post);
            }
        }

        public async Task AddCommentAsync(string postId, string userName, string content)
        {
            var post = await _posts.Find(p => p.Id == postId).FirstOrDefaultAsync();
            if (post == null) return;

            post.Comments.Add(new Comment
            {
                Author = userName,
                Content = content,
                DatePosted = DateTime.UtcNow
            });

            await _posts.ReplaceOneAsync(p => p.Id == postId, post);
        }

        public async Task<BlogPost> GetPostByIdAsync(string postId)
        {
            return await _posts.Find(p => p.Id == postId).FirstOrDefaultAsync();
        }

        public async Task AddUserAsync(MongoUser user)
        {
            await _users.InsertOneAsync(user);

            // await _supabaseStorage.AddUserAsync(user);
        }
    }
}
