using System.Data;

namespace PruebaTecnicaVO.Infrastructure.DbContext.Interface
{
    public interface IAppDbContext
    {
        IDbConnection GetConnection();
    }
}
