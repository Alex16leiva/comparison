namespace DataComparacion.Domain.Contratos
{
    public interface IEmailService
    {
        Task SendAlertAsync(string server, string table, int source, int target, int diff);
    }
}
