namespace safeusa.application.Responses
{
    public class baseCommandResponse
    {
        public int? id { get; set; }
        public Guid? publicId { get; set; }            // the new or changed record, for the client
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public List<string> Errors { get; set; } = new();
    }
}
