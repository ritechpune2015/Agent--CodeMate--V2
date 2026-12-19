namespace CodeMate.Api.Configurations
{
    public class AIOptions
    {
        public string Provider { get; set; } = "OpenAI";

        public string OpenAIKey { get; set; } = string.Empty;

        public string ModelName { get; set; } = string.Empty;

        public string EmbeddingModel { get; set; } = string.Empty;
    }
}
