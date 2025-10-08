namespace Chatty.Api.Models
{
    public class SendMessageRequest
    {
        public int SenderID { get; set; }
        public int ReceiverID { get; set; }
        public string Content { get; set; } = string.Empty;
        public int? ParentMessageID { get; set; }
    }
}