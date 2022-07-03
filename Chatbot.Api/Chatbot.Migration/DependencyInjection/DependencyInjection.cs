using Microsoft.Extensions.DependencyInjection;

namespace Chatbot.Migration
{
    public static class DependencyInjection
    {
        public static void RegisterContext(this IServiceCollection services)
        {
            services.AddScoped<ChatbotDbContext>();
        }
    }
}
