using Microsoft.AspNetCore.SignalR;
using Chatty.Api.Services;
using System.Threading.Tasks;
using System;

namespace Chatty.Api.Hubs
{
    public class ChatHub : Hub
    {
        private readonly DalSerivce _dalService;

        public ChatHub(DalSerivce dalService)
        {
            _dalService = dalService;
        }

        public async Task SendMessage(int senderId, int receiverId, string content, int? parentMessageID)
        {
            Console.WriteLine($"Received Message: SenderID={senderId}, ReceiverID={receiverId}, Content='{content}', ParentMessageID={parentMessageID}");
            // Save the message to the database
            try
            {
                var messageToSend = await Task.Run(() => _dalService.SendMessage(senderId, receiverId, content, parentMessageID));
                // var messageToSend = new
                // {
                //     SenderID = senderId,
                //     ReceiverID = receiverId,
                //     Content = content,
                //     ParentMessageID = parentMessageID,
                //     Timestamp = DateTime.UtcNow
                // };
                if (messageToSend != null)
                {
                    await Clients.User(receiverId.ToString()).SendAsync("ReceiveMessage", messageToSend);
                    await Clients.User(senderId.ToString()).SendAsync("ReceiveMessage", messageToSend);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving message: {ex.Message}");
            }
        }
    }
}


