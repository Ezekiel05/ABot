namespace Chatbot.Api.DTO
{
    public class MessageContent : Model.Message
    {
        public bool IsPreviousMessageAQuestion { get; set; }
        public string IntentTag { get; set; }
    }
}
