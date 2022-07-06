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
                string connStringForLocal = "Server=EDRIAN-BEA-PC\\SQLEXPRES;Database=Chatbot;User ID=cbdbl_rwx;Password=Baz1nga";
                return string.IsNullOrEmpty(connStringValFromConfig) ? connStringForLocal : connStringValFromConfig;
            }
        }
    }
}
