using Microsoft.AspNetCore.SignalR;
using HospitalBedManagement.Models;
using System.Threading.Tasks;

namespace HospitalBedManagement.Hubs
{
    public class BedHub : Hub
    {
        public async Task UpdateBedStatus(Bed bed)
        {
            await Clients.All.SendAsync("ReceiveBedUpdate", bed);
        }

        public async Task TriggerNurseCall(int bedId, string message)
        {
            await Clients.All.SendAsync("ReceiveNurseCall", bedId, message);
        }

        public async Task BroadcastOccupancyUpdate(object stats)
        {
            await Clients.All.SendAsync("ReceiveOccupancyUpdate", stats);
        }
    }
}
