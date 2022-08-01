namespace Chatbot.Api.DTO
{
    public class ResponseCollection : Model.Response
    {
        public int ContentCount { get; set; }
        public string ContentText { get => $"Contains {ContentCount} response content{(ContentCount > 1 ? "s" : "")}."; }
    }
}
