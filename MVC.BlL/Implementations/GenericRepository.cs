using BlL.Interfaces;
using Microsoft.EntityFrameworkCore;
using MVC.DAL.Data;
using MVC.DAL.Entities;

namespace MVC.BlL.Implementations
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        private readonly ApplicationDbContext _context;
        protected readonly DbSet<TEntity> _dbSet;
        public GenericRepository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = context.Set<TEntity>();
        }
        public async Task CreateAsync(TEntity entity)
            => await _dbSet.AddAsync(entity); 

        public void Delete(TEntity entity)
            => _dbSet.Remove(entity);

        public async Task<IEnumerable<TEntity>> GetAllAsync()
            => await _dbSet.ToListAsync();

        public async Task<TEntity?> GetByIdAsync(int id)
            => await _dbSet.FindAsync(id);
        
        public void Update(TEntity entity)
            => _dbSet.Update(entity);
    }
}