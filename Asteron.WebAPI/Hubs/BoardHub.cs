using Microsoft.AspNetCore.SignalR;

using System.Security.Policy;

namespace Asteron.WebAPI.Hubs
{
    public class BoardHub : Hub
    {
        //Kullanıcı pano sayfasını açtığında bu panonun odasına katılır.

        public async Task JoinBoardGroup(string boardId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, boardId);
        }

        //Kullanıcı panodan ayrıldığında odadan çıkar.

        public async Task LeaveBoardGroup(string boardId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, boardId);
        }
    }
}
