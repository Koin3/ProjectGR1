public static class UserSession
{
    public static int UserId { get; private set; }
    public static string Username { get; private set; }
    public static string Role { get; private set; }

    public static void SuccessLogin(int userId, string username, string role)
    {
        UserId = userId;
        Username = username;
        Role = role;
    }

    // Сброс при выходе из аккаунта
    public static void Logout()
    {
        Username = null;
        Role = null;
    }
}