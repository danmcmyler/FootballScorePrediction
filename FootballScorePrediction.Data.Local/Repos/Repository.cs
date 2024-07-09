using FootballScorePrediction.Data.Local.Context;
using FootballScorePrediction.Data.Local.IRepos;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace FootballScorePrediction.Data.Local.Repos
{
    public class Repository<TEntity> : IRepository<TEntity>
       where TEntity : class
    {
        private readonly FootballScorePredictionContext _dbContext;
        private DbSet<TEntity> entities;


        public Repository(FootballScorePredictionContext context)
        {
            _dbContext = context;
            entities = context.Set<TEntity>();

        }

        public IQueryable<TEntity> GetAll()
        {
            return entities.AsNoTracking();
        }

        public IQueryable<TEntity> Find()
        {
            return entities;
        }


        public async Task<TEntity> GetById(int id)
        {

            return await entities.FindAsync(id);
        }

        public async Task<TEntity> Create(TEntity entity)
        {
            await entities.AddAsync(entity);
            await _dbContext.SaveChangesAsync();


            return entity;

        }



        public async Task Update(TEntity entity)
        {
            entities.Update(entity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var entity = await GetById(id);
            entities.Remove(entity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task AddRange(IEnumerable<TEntity> entities)
        {
            _dbContext.AddRange(entities);
            await _dbContext.SaveChangesAsync();
        }

        public async Task RemoveRange(IEnumerable<TEntity> entities)
        {
            try
            {
                _dbContext.Set<TEntity>().RemoveRange(entities);
                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {

                var derp = ex;
            }
        }

        public async Task SaveAsync()
        {
            await _dbContext.SaveChangesAsync();
        }




        //public IEnumerable<TEntity> ExecStoreProcedure(string query, params object[] parameters)
        //{
        //    //return Context.Set<TEntity>().SqlQuery(query, parameters);
        //}
    }
}