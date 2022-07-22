using Microsoft.Extensions.DependencyInjection;

namespace Chatbot.Service
{
    public static class DependencyInjection
    {
        public static void RegisterServices(this IServiceCollection services)
        {
            services.AddScoped<IMessageService, MessageService>();
            services.AddScoped<IIntentService, IntentService>();
            services.AddScoped<IResponseService, ResponseService>();
        }
    }
}
