namespace TuneArenaApi;

public class LobbyService
{
    private readonly RedisManager _redis;
    public LobbyService(RedisManager redis)
    {
        _redis = redis;
    }

    public async Task CreateLobbyAsync(string lobbyId, string hostToken)
    {
        var lobby = new
        {
            status = "waiting",
            host = hostToken,
            createdAt = DateTime.UtcNow
        };
        await _redis.SetAsync($"lobby:{lobbyId}", lobby, TimeSpan.FromHours(1));
    }

    public async Task AddUserToLobbyAsync(string lobbyId, string userToken, string nickname)
    {
        await _redis.SetAsync($"user:{userToken}", new
        {
            nickname,
            lobbyId,
            score = 0
        });

        var users = await _redis.GetAsync<List<string>>($"lobby:{lobbyId}:users") ?? [];
        if (!users.Contains(userToken))
        {
            users.Add(userToken);
            await _redis.SetAsync($"lobby:{lobbyId}:users", users);
        }
    }

    public async Task<List<string>> GetUsersInLobbyAsync(string lobbyId)
    {
        return await _redis.GetAsync<List<string>>($"lobby:{lobbyId}:users") ?? [];
    }
}
