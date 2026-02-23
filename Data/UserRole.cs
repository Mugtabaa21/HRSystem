namespace hrr.Data
{
    public enum AllowedRole
    {
        Employee,
        Admin,
        HR
    }

    public class UserRole
    {
        public string Username { get; set; }

        public AllowedRole Role { get; set; }
    }
}
