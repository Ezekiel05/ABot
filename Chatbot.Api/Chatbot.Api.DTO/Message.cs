namespace Chatbot.Api.DTO
{
    public class Message : Model.Message
    {
        public string MessageDateString { get => MessageDate.ToString("MM/dd/yyyy hh:mm:ss tt"); }
    }
}
