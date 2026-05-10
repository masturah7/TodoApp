namespace TodoApp.Response
{
    public class ErrorResponse
    {
        public int StatusCode { get; set; }

        public string Message { get; set; } = string.Empty;

        public Dictionary<string, string[]> Errors { get; set; }
            = new Dictionary<string, string[]>();

        public DateTime Timestamp { get; set; }
            = DateTime.UtcNow;
    }
}
