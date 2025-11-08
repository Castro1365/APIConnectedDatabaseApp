using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;
using APIConnectedDatabaseApp.Models;
using APIConnectedDatabaseApp.Data.Entities;

namespace APIConnectedDatabaseApp.Data;

public class SqlitePostRepository : IRepository<Post>
{
    private readonly string _dbPath;
    private SQLiteAsyncConnection? _conn;

    public SqlitePostRepository(string databasePath) => _dbPath = databasePath;

    private SQLiteAsyncConnection GetConnection()
        => _conn ??= new SQLiteAsyncConnection(_dbPath);

    public async Task InitializeAsync()
    {
        var conn = GetConnection();
        await conn.CreateTableAsync<PostEntity>();
    }

    public async Task InsertAllAsync(IEnumerable<Post> items)
    {
        var conn = GetConnection();
        await conn.DeleteAllAsync<PostEntity>();               // simplest: replace-all
        var entities = items.Select(PostEntity.FromModel).ToList();
        if (entities.Count > 0)
            await conn.InsertAllAsync(entities);
    }

    public async Task<List<Post>> GetAllAsync()
    {
        var conn = GetConnection();
        var entities = await conn.Table<PostEntity>().OrderBy(p => p.ApiId).ToListAsync();
        return entities.Select(e => e.ToModel()).ToList();
    }

    public async Task ClearAsync()
    {
        var conn = GetConnection();
        await conn.DeleteAllAsync<PostEntity>();
    }
}