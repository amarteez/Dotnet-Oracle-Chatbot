namespace OracleRun.Services;

public class ChatService
{
    public Task<string?> ExtraerRucAsync(string mensaje)
    {if(string.IsNullOrWhiteSpace(mensaje))
        return Task.FromResult<string?>(null);

    return Task.FromResult<string?>("123-45600");
    }
}