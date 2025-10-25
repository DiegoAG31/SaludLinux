using SaludLinux.web.Data.Entities;
 
namespace SaludLinux.web.Data.Repositories;
 
public class FuncionarioRepository : GenericRepository<Funcionario>, IFuncionarioRepository //, IFuncionarioRepository si existiera
{
    public FuncionarioRepository(DataContext context) : base(context)
    {
         
    }
}