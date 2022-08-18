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
            services.AddScoped<IIntentAndResponseService, IntentAndResponseService>();
            services.AddScoped<IPatternService, PatternService>();
            services.AddScoped<IChatbotService, ChatbotService>();
            services.AddScoped<ISessionInfoService, SessionInfoService>();
            services.AddScoped<IFeedbackService, FeedbackService>();
        }
    }
}
