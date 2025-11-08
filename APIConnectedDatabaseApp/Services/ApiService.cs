using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http.Json;
using APIConnectedDatabaseApp.Models;

namespace APIConnectedDatabaseApp.Services;

public class ApiService : IApiService
{
    private readonly HttpClient _http;
    public ApiService(HttpClient httpClient) => _http = httpClient;

    public async Task<List<Post>> GetPostsAsync(CancellationToken ct = default)
    {
        var posts = await _http.GetFromJsonAsync<List<Post>>("posts", cancellationToken: ct);
        return posts ?? new List<Post>();
    }
}