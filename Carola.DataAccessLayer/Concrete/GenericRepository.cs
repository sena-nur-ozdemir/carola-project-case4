using Carola.DataAccessLayer.Abstract;
using Carola.DataAccessLayer.Context;
using Microsoft.EntityFrameworkCore;

namespace Carola.DataAccessLayer.Concrete
{
    public class GenericRepository<T> : IGenericDal<T>
        where T : class
    {
        protected readonly CarolaContext _context;

        public GenericRepository(CarolaContext context)
        {
            _context = context;
        }

        public async Task InsertAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(T entity)
        {
            _context.Set<T>().Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Set<T>().FindAsync(id);

            if (entity == null)
                throw new InvalidOperationException("Kayıt bulunamadı.");

            _context.Set<T>().Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await _context.Set<T>()
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            return await _context.Set<T>().FindAsync(id);
        }
    }
}