using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;
using System;
using System.Collections.Generic;

namespace Blog_App.Models
{
    [Table("posts")]
    public class SupabasePost : BaseModel
    {
        [PrimaryKey("id", false)]
        [Column("id")]
        public string Id { get; set; }

        [Column("title")]
        public string Title { get; set; }

        [Column("content")]
        public string Content { get; set; }

        [Column("author")]
        public string Author { get; set; }

        [Column("image_url")]
        public List<string> ImageUrl { get; set; } = new();

        [Column("liked_by")]
        public List<string> LikedBy { get; set; } = new();

        [Column("disliked_by")]
        public List<SupabaseDislikeInfo> DislikedBy { get; set; } = new();

        [Column("comments")]
        public List<SupabaseComment> Comments { get; set; } = new();

        [Column("date_posted")]
        public DateTime DatePosted { get; set; }
    }

    public class SupabaseDislikeInfo
    {
        public string User { get; set; }
        public string Reason { get; set; }
    }

    public class SupabaseComment
    {
        public string User { get; set; }
        public string Message { get; set; }
        public DateTime Date { get; set; }
    }
}
