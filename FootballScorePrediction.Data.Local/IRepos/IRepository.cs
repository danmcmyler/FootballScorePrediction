using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FootballScorePrediction.Data.Local.IRepos
{
    public interface IRepository<TEntity> where TEntity : class
    {
        IQueryable<TEntity> GetAll();
        IQueryable<TEntity> Find();
        Task<TEntity> GetById(int id);
        Task<TEntity> Create(TEntity entity);
        Task Update(TEntity entity);
        Task Delete(int id);
        Task AddRange(IEnumerable<TEntity> entities);
        Task RemoveRange(IEnumerable<TEntity> entities);
        Task SaveAsync();
        // IEnumerable<TEntity> ExecStoreProcedure(string query, params object[] parameters);
    }
}
