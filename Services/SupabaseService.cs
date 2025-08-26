// using Supabase;
// using Supabase.Gotrue;
// using Supabase.Postgrest;
// using Blog_App.Models;
// using Blog_App.Services;

// namespace Blog_App.Services
// {
//     public class SupabaseService
//     {
//         private readonly Client _client;

//         public SupabaseService()
//         {
//             _client = new Client(SupabaseConfig.SupabaseUrl, SupabaseConfig.SupabaseAnonKey);
//         }

//         public async Task InitAsync()
//         {
//             await _client.InitializeAsync();
//         }

//         public async Task AddPostAsync(BlogPost post)
//         {
//             var postRow = new SupabasePost
//             {
//                 Id = post.Id,
//                 Title = post.Title,
//                 Content = post.Content,
//                 Author = post.Author,
//                 DatePosted = post.DatePosted
//             };

//             await _client.From<SupabasePost>().Insert(postRow);
//         }

//         public async Task AddUserAsync(MongoUser user)
//         {
//             var userRow = new SupabaseUser
//             {
//                 Email = user.Email,
//                 Name = user.Name
//             };

//             await _client.From<SupabaseUser>().Insert(userRow);
//         }
//     }
// }
