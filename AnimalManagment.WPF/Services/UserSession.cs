namespace AnimalManagment.WPF.Services
{
    public static class UserSession
    {
        public static string Token { get; set; } = string.Empty;

        public static string UserId { get; set; } = string.Empty;

        public static string UserName { get; set; } = string.Empty;

        public static string Email { get; set; } = string.Empty;

        public static string Role { get; set; } = string.Empty;
    }
}