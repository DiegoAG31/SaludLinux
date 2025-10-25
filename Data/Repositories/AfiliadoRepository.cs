using Microsoft.EntityFrameworkCore;
using SaludLinux.web.Data.Entities;

namespace SaludLinux.web.Data.Repositories
{
    public class AfiliadoRepository : GenericRepository<Afiliado>, IAfiliadoRepository
    {
        private readonly DataContext _context;

        public AfiliadoRepository(DataContext context) : base(context)
        {
            _context = context;
        }

        public async Task<Afiliado> GetByDniAsync(string dni)
        {
            return await _context.Afiliados.FirstOrDefaultAsync(a => a.Dni == dni);
        }
    }
}
