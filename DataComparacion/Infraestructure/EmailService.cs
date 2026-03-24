using System.Net.Mail;

namespace DataComparacion.Infraestructure
{
    public class EmailService : IEmailService
    {
        public async Task SendAlertAsync(string server, string table, int source, int target, int diff)
        {
            var body = $@"
        ALERTA DE DESINCRONIZACIÓN

        Server: {server}
        Tabla: {table}
        Source: {source}
        Target: {target}
        Diferencia: {diff}
        ";

            using var client = new SmtpClient("smtp.tuempresa.com");

            var mail = new MailMessage(
                "alertas@tuempresa.com",
                "admin@tuempresa.com",
                $"Desfase en {server}",
                body);

            await client.SendMailAsync(mail);
        }
    }
}
