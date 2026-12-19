using System;
using System.Threading.Tasks;

namespace Repository.Abstractions
{
    public interface IRepository
    {
        Task<T> Get<T>(string key);
        Task Set<T>(string key, T value, TimeSpan? expiration = null);
        Task Remove(string key);
    }
}
