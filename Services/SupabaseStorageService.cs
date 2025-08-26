using Supabase;
using MimeTypes;
using Blog_App.Models;
using static Supabase.Postgrest.Constants;


namespace Blog_App.Services
{
    public class SupabaseStorageService
    {
        private readonly Client _supabase;


        public SupabaseStorageService(Client supabaseClient)
        {
            _supabase = supabaseClient;
        }

        public async Task<string> UploadImageAsync(Stream fileStream, string fileName)
        {
            try
            {
                var bucket = _supabase.Storage.From("blog-app");

                var tempFilePath = Path.Combine(FileSystem.CacheDirectory, fileName);
                using (var fs = new FileStream(tempFilePath, FileMode.Create, FileAccess.Write))
                {
                    await fileStream.CopyToAsync(fs);
                }

                await bucket.Upload(tempFilePath, fileName, new Supabase.Storage.FileOptions
                {
                    CacheControl = "3600",
                    Upsert = true,
                    ContentType = MimeTypeMap.GetMimeType(fileName)
                });

                if (File.Exists(tempFilePath))
                {
                    File.Delete(tempFilePath);
                }

                return bucket.GetPublicUrl(fileName);
            }
            catch (Exception ex)
            {
                Console.WriteLine("UPLOAD ERROR: " + ex);
                throw;
            }
        }
        public async Task<List<SupabasePost>> GetPostsAsync()
        {
            var response = await _supabase
                .From<SupabasePost>()
                .Order(p => p.DatePosted, Ordering.Descending)
                .Get();

            return response.Models;
        }

        public async Task AddPostAsync(SupabasePost post)
        {
            post.Id = Guid.NewGuid().ToString();
            post.DatePosted = DateTime.UtcNow;
            await _supabase.From<SupabasePost>().Insert(post);
        }

        public async Task LikePostAsync(string postId, string userEmail)
        {
            var post = await GetPostByIdAsync(postId);
            if (post == null) return;

            if (!post.LikedBy.Contains(userEmail))
            {
                post.LikedBy.Add(userEmail);
                await _supabase.From<SupabasePost>().Update(post);
            }
        }

        public async Task DislikePostAsync(string postId, string userEmail, string reason)
        {
            var post = await GetPostByIdAsync(postId);
            if (post == null) return;

            if (!post.DislikedBy.Any(d => d.User == userEmail))
            {
                post.DislikedBy.Add(new SupabaseDislikeInfo
                {
                    User = userEmail,
                    Reason = reason
                });

                await _supabase.From<SupabasePost>().Update(post);
            }
        }

        public async Task AddCommentAsync(string postId, string userName, string content)
        {
            var post = await GetPostByIdAsync(postId);
            if (post == null) return;

            post.Comments.Add(new SupabaseComment
            {
                User = userName,
                Message = content,
                Date = DateTime.UtcNow
            });

            await _supabase.From<SupabasePost>().Update(post);
        }

        public async Task<SupabasePost> GetPostByIdAsync(string postId)
        {
            var response = await _supabase
                .From<SupabasePost>()
                .Filter("id", Supabase.Postgrest.Constants.Operator.Equals, postId)
                .Single();

            return response;
        }

        public async Task AddUserAsync(SupabaseUser user)
        {
            var existing = await _supabase
                .From<SupabaseUser>()
                .Filter("email", Supabase.Postgrest.Constants.Operator.Equals, user.Email)
                .Get();

            if (!existing.Models.Any())
            {
                user.CreatedAt = DateTime.UtcNow;
                user.LastSignInAt = DateTime.UtcNow;
                await _supabase.From<SupabaseUser>().Insert(user);
            }
        }

        public async Task<bool> HasUserLikedAsync(string postId, string userEmail)
        {
            var post = await GetPostByIdAsync(postId);
            return post?.LikedBy?.Contains(userEmail) ?? false;
        }

        public async Task<bool> HasUserDislikedAsync(string postId, string userEmail)
        {
            var post = await GetPostByIdAsync(postId);
            return post?.DislikedBy?.Any(d => d.User == userEmail) ?? false;
        }


    }
}