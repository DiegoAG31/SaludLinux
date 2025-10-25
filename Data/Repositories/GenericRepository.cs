using Microsoft.EntityFrameworkCore;
 
namespace SaludLinux.web.Data.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly DataContext _context;
 
        public GenericRepository(DataContext context)
        {
            _context = context;
        }
 
        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await _context.Set<T>().ToListAsync();
        }
 
        public async Task<T> GetByIdAsync(int id)
        {
            return await _context.Set<T>().FindAsync(id);
        }
 
        public async Task CreateAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
        }
 
        public void Update(T entity)
        {
            _context.Set<T>().Update(entity);
        }
 
        public void Delete(T entity)
        {
            _context.Set<T>().Remove(entity);
        }
 
        public async Task<bool> SaveAllAsync()
        {
            return await _context.SaveChangesAsync() > 0;
        }
    }
}