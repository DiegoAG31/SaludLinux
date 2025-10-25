
using SaludLinux.web.Data.Entities;

namespace SaludLinux.web.Data.Repositories
{
    public interface IAfiliadoRepository : IGenericRepository<Afiliado>
    {
        Task<Afiliado> GetByDniAsync(string dni);
    }
}
