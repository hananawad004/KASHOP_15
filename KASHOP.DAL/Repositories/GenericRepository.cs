using KASHOP.DAL.Data;
using KASHOP.DAL.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
namespace KASHOP.DAL.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
         private readonly ApplicationDbContext _context;
        private readonly DbSet<T> _dbSet;
        public GenericRepository(ApplicationDbContext context)
        {
            this._context = context;
            this._dbSet = context.Set<T>();
        }

        public async Task CreateAsync(T entity, CancellationToken cancellationToken = default)
        {
            await _dbSet.AddAsync(entity, cancellationToken);
          
        }

        public void Update(T entity)
        {
            _dbSet.Update(entity);
           
        }

        public  void Remove(T entity)
        {
            _dbSet.Remove(entity);
          
        }

        public async Task<List<T>> GetAsync(Expression<Func<T, bool>> filter=null,List<Expression<Func<T,Object>>>? includes=null
            ,bool tracked=false, CancellationToken cancellationToken = default)
        {
            IQueryable<T> query = _context.Set<T>();
            var queryWithIncludes = BuildQuery(includes, tracked);
            if (filter != null)
            {
                query = query.Where(filter);
            }
           
            return await query.ToListAsync(cancellationToken);
        }

        //public async Task<T?> GetOneAsync(Expression<Func<T, bool>> filter = null, List<Expression<Func<T, Object>>>? includes = null
        //    , bool tracked = false, CancellationToken cancellationToken = default)
        //{
        //    IQueryable<T> query = _context.Set<T>();
        //    var queryWithIncludes = BuildQuery(includes, tracked);


        //    return await query.FirstOrDefaultAsync(filter,cancellationToken);
        //}   
        public async Task<T?> GetOneAsync(
           Expression<Func<T, bool>> filter = null,
           List<Expression<Func<T, Object>>>? includes = null,
           bool tracked = false,
           CancellationToken cancellationToken = default)
        {
            IQueryable<T> query = _context.Set<T>();

            query = BuildQuery(includes, tracked);

            return await query.FirstOrDefaultAsync(filter, cancellationToken);
        }
        private IQueryable<T> BuildQuery(List<Expression<Func<T, Object>>> includes=null,bool tracked=true)
        {
            IQueryable<T> query = _dbSet;
            if (!tracked)
            {
                query = query.AsNoTracking();
            }
            if (includes != null)
            {
                foreach (var include in includes)
                {
                    query = query.Include(include);
                }
            }
            return query;
        }
    }
}
