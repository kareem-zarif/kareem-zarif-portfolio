using KareemPortfolio.Domain.HomePage;
using KareemPortfolio.Domain.PortfolioIdentity;

namespace KareemPortfolio.Infrastructure.HomePage;

/// <summary>
/// Seed content for the home page (Story 2.1). Provides bilingual, business
/// oriented defaults so the public site renders fully before the admin edits
/// anything.
/// </summary>
internal static class HomePageDefaults
{
    public static HomePageContent Create()
    {
        return new HomePageContent(
            CreateHero(),
            CreateTechStack(),
            CreateFeaturedProjects(),
            CreateErpHighlight(),
            CreateBusinessValue(),
            CreateContactCallToAction());
    }

    private static HomeHeroSection CreateHero()
    {
        return new HomeHeroSection(
            new LocalizedText("Business-Oriented .NET Full Stack Developer", "مطوّر .NET Full Stack يركز على أنظمة الأعمال"),
            new LocalizedText("I build business systems, not just screens.", "أبني أنظمة أعمال، وليس مجرد شاشات."),
            new LocalizedText(
                "I design and ship ERP, CRM, and workflow-driven web applications with ASP.NET Core, Angular, SQL Server, and clean architecture.",
                "أصمم وأطلق تطبيقات ويب قائمة على سير العمل مثل ERP وCRM باستخدام ASP.NET Core وAngular وSQL Server وبنية نظيفة."),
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
                    openInNewTab: false)
            ],
            [
                new HomeHeroStat("business-systems", "5+", new LocalizedText("Business systems delivered", "نظام أعمال تم تسليمه"), 10),
                new HomeHeroStat("stack", "Full", new LocalizedText("Full-stack .NET + Angular", ".NET + Angular متكامل"), 20),
                new HomeHeroStat("focus", "ERP", new LocalizedText("ERP & workflow focus", "تركيز على ERP وسير العمل"), 30)
            ],
            isVisible: true);
    }

    private static IReadOnlyList<TechStackCard> CreateTechStack()
    {
        return
        [
            new TechStackCard(
                "aspnet-core",
                new LocalizedText("ASP.NET Core", "ASP.NET Core"),
                new LocalizedText("Backend & APIs", "الخلفية وواجهات البرمجة"),
                new LocalizedText("Secure REST APIs with clean, layered architecture.", "واجهات REST آمنة ببنية نظيفة ومقسّمة إلى طبقات."),
                "server",
                10,
                isPrimary: true),
            new TechStackCard(
                "angular",
                new LocalizedText("Angular", "Angular"),
                new LocalizedText("Frontend", "الواجهة الأمامية"),
                new LocalizedText("Responsive, bilingual single-page applications.", "تطبيقات صفحة واحدة متجاوبة وثنائية اللغة."),
                "layout",
                20,
                isPrimary: true),
            new TechStackCard(
                "sql-server",
                new LocalizedText("SQL Server", "SQL Server"),
                new LocalizedText("Database", "قاعدة البيانات"),
                new LocalizedText("Relational data design with EF Core migrations.", "تصميم بيانات علائقي مع ترحيلات EF Core."),
                "database",
                30,
                isPrimary: true),
            new TechStackCard(
                "ef-core",
                new LocalizedText("Entity Framework Core", "Entity Framework Core"),
                new LocalizedText("Data Access", "الوصول إلى البيانات"),
                new LocalizedText("Productive, testable data access and modeling.", "وصول إلى البيانات منتج وقابل للاختبار."),
                "git-branch",
                40,
                isPrimary: false),
            new TechStackCard(
                "jwt-auth",
                new LocalizedText("JWT Authentication", "مصادقة JWT"),
                new LocalizedText("Security", "الأمان"),
                new LocalizedText("Token-based auth with role and permission checks.", "مصادقة قائمة على الرموز مع التحقق من الأدوار والصلاحيات."),
                "shield",
                50,
                isPrimary: false),
            new TechStackCard(
                "clean-architecture",
                new LocalizedText("Clean Architecture", "البنية النظيفة"),
                new LocalizedText("Architecture", "البنية"),
                new LocalizedText("Domain, Application, and Infrastructure layers.", "طبقات النطاق والتطبيق والبنية التحتية."),
                "layers",
                60,
                isPrimary: false)
        ];
    }

    private static IReadOnlyList<FeaturedProject> CreateFeaturedProjects()
    {
        return
        [
            new FeaturedProject(
                "enterprise-erp",
                "enterprise-erp-system",
                new LocalizedText("Enterprise ERP System", "نظام ERP للمؤسسات"),
                new LocalizedText(
                    "A Daftra-style ERP covering sales, inventory, and reporting with role-based access.",
                    "نظام ERP بنمط دفترة يغطي المبيعات والمخزون والتقارير مع صلاحيات حسب الدور."),
                new LocalizedText("Replaces manual spreadsheets with secure, auditable business workflows.", "يستبدل الجداول اليدوية بسير عمل آمن وقابل للتدقيق."),
                "ERP",
                ["ASP.NET Core", "Angular", "SQL Server", "EF Core", "JWT"],
                "https://github.com/kareem-zarif",
                string.Empty,
                "/projects/enterprise-erp-system",
                10,
                isErp: true),
            new FeaturedProject(
                "factory-ecommerce",
                "factory-to-customer-ecommerce",
                new LocalizedText("Factory-to-Customer E-Commerce", "تجارة إلكترونية من المصنع إلى العميل"),
                new LocalizedText(
                    "An e-commerce platform connecting factories directly with customers.",
                    "منصة تجارة إلكترونية تربط المصانع مباشرة بالعملاء."),
                new LocalizedText("Shortens the supply chain and increases factory margins.", "يقصّر سلسلة التوريد ويزيد هوامش المصنع."),
                "E-Commerce",
                ["ASP.NET Core", "Angular", "SQL Server"],
                "https://github.com/kareem-zarif",
                string.Empty,
                "/projects/factory-to-customer-ecommerce",
                20,
                isErp: false),
            new FeaturedProject(
                "portfolio",
                "full-stack-portfolio",
                new LocalizedText("Full Stack Portfolio", "موقع أعمال متكامل"),
                new LocalizedText(
                    "This portfolio: an Angular front end backed by a clean ASP.NET Core API.",
                    "هذا الموقع: واجهة Angular مدعومة بواجهة برمجة ASP.NET Core نظيفة."),
                new LocalizedText("Demonstrates end-to-end full-stack delivery and cloud readiness.", "يثبت التسليم المتكامل والجاهزية للسحابة."),
                "Full Stack",
                ["ASP.NET Core", "Angular", "Azure"],
                "https://github.com/kareem-zarif",
                string.Empty,
                "/projects/full-stack-portfolio",
                30,
                isErp: false)
        ];
    }

    private static ErpHighlight CreateErpHighlight()
    {
        return new ErpHighlight(
            new LocalizedText("Enterprise ERP — my strongest proof", "نظام ERP للمؤسسات — أقوى دليل لدي"),
            new LocalizedText(
                "A real, multi-module ERP built with ASP.NET Core APIs, an Angular front end, SQL Server, and EF Core, with role-based permissions and reporting.",
                "نظام ERP حقيقي متعدد الوحدات مبني بواجهات ASP.NET Core وواجهة Angular وSQL Server وEF Core مع صلاحيات حسب الدور وتقارير."),
            [
                new ErpHighlightCard(
                    "layered-architecture",
                    new LocalizedText("Layered Architecture", "بنية مقسّمة إلى طبقات"),
                    new LocalizedText("ABP/clean-architecture mindset with separated layers per module.", "عقلية ABP/البنية النظيفة مع فصل الطبقات لكل وحدة."),
                    "layers",
                    10),
                new ErpHighlightCard(
                    "role-permissions",
                    new LocalizedText("Role-Based Permissions", "صلاحيات حسب الدور"),
                    new LocalizedText("Secure workflows with granular authorization checks.", "سير عمل آمن مع تحقق دقيق من الصلاحيات."),
                    "shield",
                    20),
                new ErpHighlightCard(
                    "reporting",
                    new LocalizedText("Business Reporting", "تقارير الأعمال"),
                    new LocalizedText("Operational reports that drive real business decisions.", "تقارير تشغيلية تقود قرارات أعمال حقيقية."),
                    "bar-chart",
                    30),
                new ErpHighlightCard(
                    "fullstack-integration",
                    new LocalizedText("Frontend/Backend Integration", "تكامل الواجهة والخلفية"),
                    new LocalizedText("Angular screens wired to ASP.NET Core APIs end to end.", "شاشات Angular موصولة بواجهات ASP.NET Core من البداية للنهاية."),
                    "link",
                    40)
            ],
            "enterprise-erp-system",
            "/projects/enterprise-erp-system",
            isVisible: true);
    }

    private static IReadOnlyList<BusinessValuePillar> CreateBusinessValue()
    {
        return
        [
            new BusinessValuePillar(
                "business-first",
                new LocalizedText("Business-First Thinking", "تفكير يبدأ من الأعمال"),
                new LocalizedText("I translate business workflows into reliable software, not just UI.", "أترجم سير عمل الأعمال إلى برمجيات موثوقة، وليس مجرد واجهات."),
                "target",
                10),
            new BusinessValuePillar(
                "end-to-end",
                new LocalizedText("End-to-End Delivery", "تسليم متكامل"),
                new LocalizedText("From database to deployed UI, I own the full stack.", "من قاعدة البيانات إلى الواجهة المنشورة، أتولى المكدس الكامل."),
                "workflow",
                20),
            new BusinessValuePillar(
                "maintainable",
                new LocalizedText("Maintainable & Secure", "قابل للصيانة وآمن"),
                new LocalizedText("Clean architecture and authentication built in from day one.", "بنية نظيفة ومصادقة مدمجة منذ اليوم الأول."),
                "shield-check",
                30)
        ];
    }

    private static ContactCallToActionSection CreateContactCallToAction()
    {
        return new ContactCallToActionSection(
            new LocalizedText("Have a business system in mind?", "هل لديك نظام أعمال في ذهنك؟"),
            new LocalizedText(
                "Let's talk about how I can help you design, build, and ship it.",
                "لنتحدث عن كيفية مساعدتي لك في تصميمه وبنائه وإطلاقه."),
            new LocalizedText("Contact Me", "تواصل معي"),
            "/contact",
            new LocalizedText("View Projects", "عرض المشاريع"),
            "/projects",
            isVisible: true);
    }
}
