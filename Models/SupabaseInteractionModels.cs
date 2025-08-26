// using Supabase.Postgrest.Attributes;
// using Supabase.Postgrest.Models;
// using System;

// namespace Blog_App.Models
// {
//     [Table("Likes")]
//     public class SupabaseLike : BaseModel
//     {
//         [PrimaryKey("id", false)]
//         public string Id { get; set; } = Guid.NewGuid().ToString();

//         [Column("post_id")]
//         public string PostId { get; set; }

//         [Column("user_email")]
//         public string UserEmail { get; set; }

//         [Column("date_liked")]
//         public DateTime DateLiked { get; set; } = DateTime.UtcNow;
//     }

//     [Table("Dislikes")]
//     public class SupabaseDislike : BaseModel
//     {
//         [PrimaryKey("id", false)]
//         public string Id { get; set; } = Guid.NewGuid().ToString();

//         [Column("post_id")]
//         public string PostId { get; set; }

//         [Column("user_email")]
//         public string UserEmail { get; set; }

//         [Column("reason")]
//         public string Reason { get; set; }

//         [Column("date_disliked")]
//         public DateTime DateDisliked { get; set; } = DateTime.UtcNow;
//     }

//     [Table("Comments")]
//     public class SupabaseComment : BaseModel
//     {
//         [PrimaryKey("id", false)]
//         public string Id { get; set; } = Guid.NewGuid().ToString();

//         [Column("post_id")]
//         public string PostId { get; set; }

//         [Column("author")]
//         public string Author { get; set; }

//         [Column("content")]
//         public string Content { get; set; }

//         [Column("date_posted")]
//         public DateTime DatePosted { get; set; } = DateTime.UtcNow;
//     }
// }
