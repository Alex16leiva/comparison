using DataComparacion.Domain.Contratos;

namespace DataComparacion.Domain
{
    public class ComparisonOrchestrator
    {
        private readonly IServerRepository _serverRepo;
        private readonly ITableComparer _comparer;
        private readonly IEmailService _emailService;
        private readonly IConfiguration _config;

        public ComparisonOrchestrator(
            IServerRepository serverRepo,
            ITableComparer comparer,
            IEmailService emailService,
            IConfiguration config)
        {
            _serverRepo = serverRepo;
            _comparer = comparer;
            _emailService = emailService;
            _config = config;
        }

        public async Task ExecuteAsync()
        {
            var table = "Orders"; // puedes hacerlo dinámico
            var sourceConn = _config.GetConnectionString("Source");
            
            var servers = await _serverRepo.GetAllAsync();

            var sourceCount = await _comparer.GetCountAsync("");


            var tasks = servers.Select(async server =>
            {
                var targetCount = await _comparer.GetCountAsync(server.ConnectionString, table);

                var diff = sourceCount - targetCount;

                if (diff > 5)
                {
                    await _emailService.SendAlertAsync(server.Name, table, sourceCount, targetCount, diff);
                }
            });

            await Task.WhenAll(tasks);
        }
    }
}
