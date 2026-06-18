/*using KissLog.AspNetCore;
using KissLog.CloudListeners.Auth;
using KissLog.CloudListeners.RequestLogsListener;
using System.Diagnostics;
using System.Text;

namespace NOL.Presentation.Api.Configurations
{
    public class KissLogConfiguration
    {
        public static void ConfigureKissLog(IOptionsBuilder options, IConfiguration configuration)
        {
            // configuração opcional do KissLog
            options.Options
                .AppendExceptionDetails((Exception ex) =>
                {
                    StringBuilder sb = new();

                    if (ex is NullReferenceException nullRefException)
                    {
                        sb.AppendLine("Important: check for null references");
                    }

                    return sb.ToString();
                });

            // registros internos do KissLog
            options.InternalLog = (message) =>
            {
                Debug.WriteLine(message);
            };

            // registrar saída de logs
            RegisterKissLogListeners(options, configuration);
        }
        private static void RegisterKissLogListeners(IOptionsBuilder options, IConfiguration configuration)
        {
            options.Listeners.Add(new RequestLogsApiListener(new Application(configuration["KissLog.OrganizationId"], configuration["KissLog.ApplicationId"]))
            {
                ApiUrl = configuration["KissLog.ApiUrl"]
            });
        }
    }
}*/
