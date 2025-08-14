using Microsoft.AspNetCore.SignalR;

namespace TuneArenaApi;

public class GameHub : Hub
{
    private readonly LobbyService _lobby;

    public GameHub(LobbyService lobby)
    {
        _lobby = lobby;
    }

    public async Task JoinLobby(string lobbyId, string userToken, string nickname)
    {
        await _lobby.AddUserToLobbyAsync(lobbyId, userToken, nickname);
        await Groups.AddToGroupAsync(Context.ConnectionId, lobbyId);
        await Clients.Group(lobbyId).SendAsync("UserJoined", nickname);
    }

    public async Task StartGame(string lobbyId)
    {
        // notify all users in the lobby
        await Clients.Group(lobbyId).SendAsync("GameStarted");
    }

    public async Task SubmitAnswer(string lobbyId, string token, string answer)
    {
        // Qui potresti salvarlo in Redis o elaborarlo subito
        await Clients.Group(lobbyId).SendAsync("AnswerReceived", token);
    }
}
