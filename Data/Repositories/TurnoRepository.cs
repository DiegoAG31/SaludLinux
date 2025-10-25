using SaludLinux.web.Data.Entities;
 
namespace SaludLinux.web.Data.Repositories;
 
public class TurnoRepository : GenericRepository<Turno>, ITurnoRepository //, ITurnoRepository si existiera
{
    public TurnoRepository(DataContext context) : base(context)
    {
         
    }
}