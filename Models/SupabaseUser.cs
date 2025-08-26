using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;
using System;

namespace Blog_App.Models
{
    [Table("users")]
    public class SupabaseUser : BaseModel
    {
        [PrimaryKey("email", false)]
        public string Email { get; set; }

        [Column("name")]
        public string Name { get; set; }

        [Column("last_sign_in_at")]
        public DateTime LastSignInAt { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("provider")]
        public string Provider { get; set; }

        [Column("avatar_url")]
        public string AvatarUrl { get; set; }
    }
}
