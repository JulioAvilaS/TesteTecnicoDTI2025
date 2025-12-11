using System.Text;
using TesteTecnico.Domain.Interfaces;

namespace TesteTecnico.Infrastructure.Services
{

    public class FakeEmailService : IEmailService
    {
        private readonly string _outputDirectory = "Logs/Emails";

        public FakeEmailService()
        {
            Directory.CreateDirectory(_outputDirectory); 
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            var fileName = $"{DateTime.Now:yyyyMMddHHmmssfff}.txt";
            var filePath = Path.Combine(_outputDirectory, fileName);

            var content = new StringBuilder();
            content.AppendLine($"--- FAKE EMAIL ---");
            content.AppendLine($"TO: {to}");
            content.AppendLine($"SUBJECT: {subject}");
            content.AppendLine($"--- BODY ---");
            content.AppendLine(body);
            content.AppendLine("------------------");

            await File.WriteAllTextAsync(filePath, content.ToString());
        }
    }
}


