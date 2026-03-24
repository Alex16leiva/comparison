using DataComparacion.Domain.Entidad;

namespace DataComparacion.Domain.Contratos
{
    public interface IServerRepository
    {
        Task<List<Terminal>> GetAllAsync();
    }
}
