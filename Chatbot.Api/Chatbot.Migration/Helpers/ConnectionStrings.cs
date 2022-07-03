using Microsoft.Extensions.Configuration;

namespace Chatbot.Migration.Helpers
{
    public static class ConnectionStrings
    {
        public static string ChatbotDB
        {
            get
            {
                string connStringValFromConfig = ConfigHelper.Configuration.GetConnectionString("Chatbot-DB");
                string connStringForLocal = "data source=(LocalDb)\\MSSQLLocalDB;initial catalog=Chatbot;integrated security=True;MultipleActiveResultSets=True;App=EntityFramework";
                return string.IsNullOrEmpty(connStringValFromConfig) ? connStringForLocal : connStringValFromConfig;
            }
        }
    }
}
