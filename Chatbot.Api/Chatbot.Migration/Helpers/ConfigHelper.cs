using Microsoft.Extensions.Configuration;

namespace Chatbot.Migration.Helpers
{
    public static class ConfigHelper
    {
        private static IConfiguration _configuration;

        public static void InitializeMigrationHelper(this IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public static IConfiguration Configuration { get => _configuration; }
    }
}
