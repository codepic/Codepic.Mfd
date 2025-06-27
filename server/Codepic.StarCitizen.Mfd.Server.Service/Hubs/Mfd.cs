using Codepic.StarCitizen.Mfd.Server.Services.Platform;
using Microsoft.AspNetCore.SignalR;
using SharpHook;

namespace Codepic.StarCitizen.Mfd.Server.Services.Hubs;

public partial class Mfd : Hub
{
    private static Class2 _interActionService = new Class2();

    public async Task SendMessage(string timestamp, string message)
    {
        await _interActionService.ExecuteLabel(message);

        await Clients.All.SendAsync("ServerMessage", timestamp, message);
    }
}
