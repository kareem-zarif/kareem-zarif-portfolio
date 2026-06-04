using KareemPortfolio.Domain.AppShell;
using KareemPortfolio.Domain.PortfolioIdentity;

namespace KareemPortfolio.Infrastructure.AppShell;

internal static class AppShellDefaults
{
    public static AppShellConfiguration Create()
    {
        return new AppShellConfiguration(
            new LocalizedText("Kareem Zarif", "كريم ظريف"),
            "KZ",
            new LocalizedText("Business systems, not just screens.", "أنظمة أعمال، وليس مجرد شاشات."),
            "en",
            ["en", "ar"],
            "dark",
            ["dark", "light"],
            BuildNavigation(),
            BuildFooterLinks(),
            BuildRoutes(),
            BuildNotFound());
    }

    private static IReadOnlyList<NavigationItem> BuildNavigation()
    {
        return
        [
            // Public navbar
            new NavigationItem("home", new LocalizedText("Home", "الرئيسية"), "/", "home", 10, LayoutAreas.Public, requiresAuth: false, isExternal: false, openInNewTab: false, exactMatch: true),
            new NavigationItem("projects", new LocalizedText("Projects", "المشاريع"), "/projects", "layers", 20, LayoutAreas.Public, requiresAuth: false, isExternal: false, openInNewTab: false, exactMatch: false),
            new NavigationItem("experience", new LocalizedText("Experience", "الخبرات"), "/experience", "timeline", 30, LayoutAreas.Public, requiresAuth: false, isExternal: false, openInNewTab: false, exactMatch: false),
            new NavigationItem("contact", new LocalizedText("Contact", "تواصل"), "/contact", "mail", 40, LayoutAreas.Public, requiresAuth: false, isExternal: false, openInNewTab: false, exactMatch: false),

            // Admin sidebar
            new NavigationItem("admin-dashboard", new LocalizedText("Dashboard", "لوحة التحكم"), "/admin/dashboard", "dashboard", 10, LayoutAreas.Admin, requiresAuth: true, isExternal: false, openInNewTab: false, exactMatch: false),
            new NavigationItem("admin-projects", new LocalizedText("Projects", "المشاريع"), "/admin/projects", "layers", 20, LayoutAreas.Admin, requiresAuth: true, isExternal: false, openInNewTab: false, exactMatch: false),
            new NavigationItem("admin-skills", new LocalizedText("Skills", "المهارات"), "/admin/skills", "stack", 30, LayoutAreas.Admin, requiresAuth: true, isExternal: false, openInNewTab: false, exactMatch: false),
            new NavigationItem("admin-experience", new LocalizedText("Experience", "الخبرات"), "/admin/experience", "timeline", 40, LayoutAreas.Admin, requiresAuth: true, isExternal: false, openInNewTab: false, exactMatch: false),
            new NavigationItem("admin-messages", new LocalizedText("Messages", "الرسائل"), "/admin/messages", "inbox", 50, LayoutAreas.Admin, requiresAuth: true, isExternal: false, openInNewTab: false, exactMatch: false)
        ];
    }

    private static IReadOnlyList<FooterLink> BuildFooterLinks()
    {
        return
        [
            // Quick navigation
            new FooterLink("footer-home", new LocalizedText("Home", "الرئيسية"), "/", "home", FooterGroups.Navigate, 10, isExternal: false, openInNewTab: false),
            new FooterLink("footer-projects", new LocalizedText("Projects", "المشاريع"), "/projects", "layers", FooterGroups.Navigate, 20, isExternal: false, openInNewTab: false),
            new FooterLink("footer-experience", new LocalizedText("Experience", "الخبرات"), "/experience", "timeline", FooterGroups.Navigate, 30, isExternal: false, openInNewTab: false),
            new FooterLink("footer-contact", new LocalizedText("Contact", "تواصل"), "/contact", "mail", FooterGroups.Navigate, 40, isExternal: false, openInNewTab: false),

            // Social / contact links (GitHub, LinkedIn, email, CV)
            new FooterLink("github", new LocalizedText("GitHub", "GitHub"), "https://github.com/kareem-zarif", "github", FooterGroups.Social, 50, isExternal: true, openInNewTab: true),
            new FooterLink("linkedin", new LocalizedText("LinkedIn", "LinkedIn"), "https://www.linkedin.com/in/kareem-zarif", "linkedin", FooterGroups.Social, 60, isExternal: true, openInNewTab: true),
            new FooterLink("email", new LocalizedText("Email", "البريد الإلكتروني"), "mailto:hello@kareemzarif.dev", "mail", FooterGroups.Contact, 70, isExternal: true, openInNewTab: false),
            new FooterLink("download-cv", new LocalizedText("Download CV", "تحميل السيرة الذاتية"), "/assets/kareem-zarif-cv.pdf", "download", FooterGroups.Resources, 80, isExternal: false, openInNewTab: true)
        ];
    }

    private static IReadOnlyList<RouteDefinition> BuildRoutes()
    {
        return
        [
            new RouteDefinition("/", LayoutAreas.Public, new LocalizedText("Home", "الرئيسية"), requiresAuth: false, isDynamic: false, 10),
            new RouteDefinition("/projects", LayoutAreas.Public, new LocalizedText("Projects", "المشاريع"), requiresAuth: false, isDynamic: false, 20),
            new RouteDefinition("/projects/:slug", LayoutAreas.Public, new LocalizedText("Project Case Study", "دراسة حالة المشروع"), requiresAuth: false, isDynamic: true, 30),
            new RouteDefinition("/experience", LayoutAreas.Public, new LocalizedText("Experience", "الخبرات"), requiresAuth: false, isDynamic: false, 40),
            new RouteDefinition("/contact", LayoutAreas.Public, new LocalizedText("Contact", "تواصل"), requiresAuth: false, isDynamic: false, 50),
            new RouteDefinition("/admin/login", LayoutAreas.Admin, new LocalizedText("Admin Login", "دخول المدير"), requiresAuth: false, isDynamic: false, 60),
            new RouteDefinition("/admin/dashboard", LayoutAreas.Admin, new LocalizedText("Dashboard", "لوحة التحكم"), requiresAuth: true, isDynamic: false, 70),
            new RouteDefinition("/admin/projects", LayoutAreas.Admin, new LocalizedText("Manage Projects", "إدارة المشاريع"), requiresAuth: true, isDynamic: false, 80),
            new RouteDefinition("/admin/skills", LayoutAreas.Admin, new LocalizedText("Manage Skills", "إدارة المهارات"), requiresAuth: true, isDynamic: false, 90),
            new RouteDefinition("/admin/experience", LayoutAreas.Admin, new LocalizedText("Manage Experience", "إدارة الخبرات"), requiresAuth: true, isDynamic: false, 100),
            new RouteDefinition("/admin/messages", LayoutAreas.Admin, new LocalizedText("Messages", "الرسائل"), requiresAuth: true, isDynamic: false, 110)
        ];
    }

    private static NotFoundContent BuildNotFound()
    {
        return new NotFoundContent(
            new LocalizedText("Page not found", "الصفحة غير موجودة"),
            new LocalizedText(
                "The page you are looking for doesn't exist or has moved.",
                "الصفحة التي تبحث عنها غير موجودة أو تم نقلها."),
            new LocalizedText("Back to home", "العودة إلى الرئيسية"),
            "/");
    }
}
