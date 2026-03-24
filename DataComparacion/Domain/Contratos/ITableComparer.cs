namespace DataComparacion.Domain.Contratos
{
    public interface ITableComparer
    {
        Task<int> GetCountAsync(string serverName);
    }
}
