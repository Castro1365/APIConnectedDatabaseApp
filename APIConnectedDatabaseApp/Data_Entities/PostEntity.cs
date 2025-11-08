using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;
using APIConnectedDatabaseApp.Models;

namespace APIConnectedDatabaseApp.Data.Entities;

[Table("Posts")]
public class PostEntity
{
    [PrimaryKey, AutoIncrement]
    public int LocalId { get; set; }  // local PK

    public int ApiId { get; set; }    // API id
    public int UserId { get; set; }
    public string Title { get; set; } = "";
    public string Body { get; set; } = "";

    public static PostEntity FromModel(Post p) => new()
    {
        ApiId = p.id,
        UserId = p.userId,
        Title = p.title,
        Body = p.body
    };

    public Post ToModel() => new()
    {
        id = ApiId,
        userId = UserId,
        title = Title,
        body = Body
    };
}