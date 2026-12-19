namespace CodeMate.Api.Services
{
    public interface IAIService
    {
        Task<string> GenerateResponseAsync(
            string prompt,
            CancellationToken cancellationToken = default);
    }

}
