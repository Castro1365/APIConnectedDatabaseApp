using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APIConnectedDatabaseApp.Data;

public interface IRepository<T>
{
    Task InitializeAsync();
    Task InsertAllAsync(IEnumerable<T> items);
    Task<List<T>> GetAllAsync();
    Task ClearAsync();
}