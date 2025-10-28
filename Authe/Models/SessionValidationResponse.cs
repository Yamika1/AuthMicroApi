namespace MICROAPI.Models
{
    public class SessionValidationResponse
    {
        public bool IsValid { get; set; }   

        public string Message { get; set; } = string.Empty; 

        public UserInfo? UserInfo { get; set; }  
    }
}
