using KareemPortfolio.Domain.PortfolioIdentity;

namespace KareemPortfolio.Infrastructure.PortfolioIdentity;

internal static class PortfolioIdentityDefaults
{
    public static PortfolioIdentityProfile Create()
    {
        return new PortfolioIdentityProfile(
            new LocalizedText("Kareem Zarif", "كريم ظريف"),
            new LocalizedText(
                "Business-Oriented .NET Full Stack Developer",
                "مطوّر .NET Full Stack يركز على أنظمة الأعمال"),
            new LocalizedText(
                "I build business systems, not just screens.",
                "أبني أنظمة أعمال، وليس مجرد شاشات."),
            new LocalizedText(
                "I design and build ERP, CRM, and workflow-driven web applications with ASP.NET Core, Angular, SQL Server, and clean architecture.",
                "أصمم وأبني تطبيقات ويب قائمة على سير العمل مثل ERP وCRM باستخدام ASP.NET Core وAngular وSQL Server وبنية نظيفة."),
            [
                ".NET full-stack development",
                "ERP and CRM workflows",
                "Enterprise application architecture",
                "Admin dashboards and business CRUD",
                "SQL Server and cloud-ready APIs"
            ],
            [
                new HeroCallToAction(
                    "view-projects",
                    new LocalizedText("View Projects", "عرض المشاريع"),
                    "/projects",
                    10,
                    isPrimary: true,
                    openInNewTab: false),
                new HeroCallToAction(
                    "download-cv",
                    new LocalizedText("Download CV", "تحميل السيرة الذاتية"),
                    "/assets/kareem-zarif-cv.pdf",
                    20,
                    isPrimary: false,
                    openInNewTab: true),
                new HeroCallToAction(
                    "contact-me",
                    new LocalizedText("Contact Me", "تواصل معي"),
                    "/contact",
                    30,
                    isPrimary: false,
                    openInNewTab: false),
                new HeroCallToAction(
                    "github",
                    new LocalizedText("GitHub", "GitHub"),
                    "https://github.com/kareem-zarif",
                    40,
                    isPrimary: false,
                    openInNewTab: true)
            ]);
    }
}
