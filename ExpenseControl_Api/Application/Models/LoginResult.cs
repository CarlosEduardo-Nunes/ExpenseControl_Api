namespace ExpenseControl_Api.Application.Models
{
    public class LoginResult
    {
        public bool Success { get; set; }
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public string Message { get; set; } = string.Empty;

        public LoginResult() { }

        public static LoginResult CreateSuccess(string token, DateTime expiresAt)
        {
            return new LoginResult
            {
                Success = true,
                Token = token,
                ExpiresAt = expiresAt
            };
        }

        public static LoginResult CreateFailure(string message)
        {
            return new LoginResult
            {
                Success = false,
                Message = message
            };
        }
    }
}
