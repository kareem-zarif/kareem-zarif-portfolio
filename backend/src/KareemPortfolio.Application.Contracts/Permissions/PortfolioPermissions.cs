namespace KareemPortfolio.Application.Contracts.Permissions;

public static class PortfolioPermissions
{
    public const string GroupName = "Portfolio";

    public static class Identity
    {
        public const string Read = GroupName + ".Identity.Read";
        public const string Manage = GroupName + ".Identity.Manage";
    }

    public static class AppShell
    {
        public const string Read = GroupName + ".AppShell.Read";
        public const string Manage = GroupName + ".AppShell.Manage";
    }

    public static class HomePage
    {
        public const string Read = GroupName + ".HomePage.Read";
        public const string Manage = GroupName + ".HomePage.Manage";
    }
}
