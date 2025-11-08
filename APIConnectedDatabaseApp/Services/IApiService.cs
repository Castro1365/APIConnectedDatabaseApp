using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using APIConnectedDatabaseApp.Models;

namespace APIConnectedDatabaseApp.Services;

public interface IApiService
{
    Task<List<Post>> GetPostsAsync(CancellationToken ct = default);
}
