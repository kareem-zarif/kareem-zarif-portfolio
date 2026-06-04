using KareemPortfolio.Application.Contracts.Abstractions;

namespace KareemPortfolio.HttpApi.Localization;

public sealed class PortfolioStringLocalizer : IPortfolioStringLocalizer
{
    private static readonly HashSet<string> SupportedCultures = new(StringComparer.OrdinalIgnoreCase)
    {
        "en",
        "ar"
    };

    private static readonly Dictionary<string, Dictionary<string, string>> Values = new(StringComparer.OrdinalIgnoreCase)
    {
        ["en"] = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["Errors.ValidationFailed"] = "Validation failed.",
            ["Errors.LocalizedText.EnglishRequired"] = "English text is required.",
            ["Errors.LocalizedText.ArabicRequired"] = "Arabic text is required.",
            ["Errors.LocalizedText.EnglishTooLong"] = "English text exceeds the allowed length.",
            ["Errors.LocalizedText.ArabicTooLong"] = "Arabic text exceeds the allowed length.",
            ["Errors.CallToAction.KeyRequired"] = "Call-to-action key is required.",
            ["Errors.CallToAction.UrlRequired"] = "Call-to-action URL is required.",
            ["Errors.CallToAction.DisplayOrderInvalid"] = "Call-to-action display order must be zero or greater.",
            ["Errors.Identity.AudienceFocusRequired"] = "At least one audience focus item is required.",
            ["Errors.Identity.CallToActionsRequired"] = "At least one call-to-action is required.",
            ["Errors.Identity.PrimaryCallToActionRequired"] = "One primary call-to-action is required.",
            ["Errors.AppShell.BrandInitialsInvalid"] = "Brand initials are required and must be at most four characters.",
            ["Errors.AppShell.SupportedCulturesRequired"] = "At least one supported culture is required.",
            ["Errors.AppShell.DefaultCultureNotSupported"] = "The default culture must be one of the supported cultures.",
            ["Errors.AppShell.SupportedThemesRequired"] = "At least one supported theme is required.",
            ["Errors.AppShell.DefaultThemeNotSupported"] = "The default theme must be one of the supported themes.",
            ["Errors.AppShell.PublicNavigationRequired"] = "At least one public navigation item is required.",
            ["Errors.AppShell.FooterLinksRequired"] = "At least one footer link is required.",
            ["Errors.AppShell.NavigationKeyRequired"] = "Navigation item key is required.",
            ["Errors.AppShell.NavigationRouteRequired"] = "Navigation item route is required.",
            ["Errors.AppShell.FooterKeyRequired"] = "Footer link key is required.",
            ["Errors.AppShell.FooterUrlRequired"] = "Footer link URL is required.",
            ["Errors.AppShell.RoutePathRequired"] = "Route path is required.",
            ["Errors.AppShell.RoutePathInvalid"] = "Route path must start with a forward slash.",
            ["Errors.AppShell.DisplayOrderInvalid"] = "Display order must be zero or greater.",
            ["Errors.Home.DisplayOrderInvalid"] = "Display order must be zero or greater.",
            ["Errors.Home.HeroActionsRequired"] = "At least one hero call-to-action is required.",
            ["Errors.Home.PrimaryActionRequired"] = "One primary hero call-to-action is required.",
            ["Errors.Home.StatKeyRequired"] = "Hero stat key is required.",
            ["Errors.Home.StatValueRequired"] = "Hero stat value is required.",
            ["Errors.Home.TechStackRequired"] = "At least one tech-stack card is required.",
            ["Errors.Home.TechCardKeyRequired"] = "Tech-stack card key is required.",
            ["Errors.Home.FeaturedProjectsRequired"] = "At least one featured project is required.",
            ["Errors.Home.FeaturedErpRequired"] = "At least one featured ERP project is required on the home page.",
            ["Errors.Home.ProjectKeyRequired"] = "Featured project key is required.",
            ["Errors.Home.ProjectSlugRequired"] = "Featured project slug is required.",
            ["Errors.Home.ErpCardKeyRequired"] = "ERP highlight card key is required.",
            ["Errors.Home.BusinessValueRequired"] = "At least one business-value pillar is required.",
            ["Errors.Home.PillarKeyRequired"] = "Business-value pillar key is required.",
            ["Errors.Home.ContactPrimaryUrlRequired"] = "The contact call-to-action primary URL is required.",
            ["Errors.Auth.InvalidCredentials"] = "Invalid username or password.",
            ["Errors.Auth.NotConfigured"] = "Authentication is not configured. Set admin credentials and a signing key.",
            ["Errors.Common.Unexpected"] = "An unexpected server error occurred."
        },
        ["ar"] = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["Errors.ValidationFailed"] = "فشل التحقق من البيانات.",
            ["Errors.LocalizedText.EnglishRequired"] = "النص الإنجليزي مطلوب.",
            ["Errors.LocalizedText.ArabicRequired"] = "النص العربي مطلوب.",
            ["Errors.LocalizedText.EnglishTooLong"] = "النص الإنجليزي أطول من الحد المسموح.",
            ["Errors.LocalizedText.ArabicTooLong"] = "النص العربي أطول من الحد المسموح.",
            ["Errors.CallToAction.KeyRequired"] = "مفتاح زر الدعوة لاتخاذ إجراء مطلوب.",
            ["Errors.CallToAction.UrlRequired"] = "رابط زر الدعوة لاتخاذ إجراء مطلوب.",
            ["Errors.CallToAction.DisplayOrderInvalid"] = "ترتيب العرض يجب أن يكون صفرًا أو أكبر.",
            ["Errors.Identity.AudienceFocusRequired"] = "يجب إضافة عنصر واحد على الأقل للجمهور المستهدف.",
            ["Errors.Identity.CallToActionsRequired"] = "يجب إضافة زر دعوة لاتخاذ إجراء واحد على الأقل.",
            ["Errors.Identity.PrimaryCallToActionRequired"] = "يجب تحديد زر دعوة لاتخاذ إجراء رئيسي واحد.",
            ["Errors.AppShell.BrandInitialsInvalid"] = "الأحرف المختصرة للعلامة مطلوبة ويجب ألا تتجاوز أربعة أحرف.",
            ["Errors.AppShell.SupportedCulturesRequired"] = "يجب دعم لغة واحدة على الأقل.",
            ["Errors.AppShell.DefaultCultureNotSupported"] = "يجب أن تكون اللغة الافتراضية ضمن اللغات المدعومة.",
            ["Errors.AppShell.SupportedThemesRequired"] = "يجب دعم سمة واحدة على الأقل.",
            ["Errors.AppShell.DefaultThemeNotSupported"] = "يجب أن تكون السمة الافتراضية ضمن السمات المدعومة.",
            ["Errors.AppShell.PublicNavigationRequired"] = "يجب إضافة عنصر تنقل عام واحد على الأقل.",
            ["Errors.AppShell.FooterLinksRequired"] = "يجب إضافة رابط واحد على الأقل في التذييل.",
            ["Errors.AppShell.NavigationKeyRequired"] = "مفتاح عنصر التنقل مطلوب.",
            ["Errors.AppShell.NavigationRouteRequired"] = "مسار عنصر التنقل مطلوب.",
            ["Errors.AppShell.FooterKeyRequired"] = "مفتاح رابط التذييل مطلوب.",
            ["Errors.AppShell.FooterUrlRequired"] = "رابط التذييل مطلوب.",
            ["Errors.AppShell.RoutePathRequired"] = "مسار الصفحة مطلوب.",
            ["Errors.AppShell.RoutePathInvalid"] = "يجب أن يبدأ مسار الصفحة بشرطة مائلة.",
            ["Errors.AppShell.DisplayOrderInvalid"] = "ترتيب العرض يجب أن يكون صفرًا أو أكبر.",
            ["Errors.Home.DisplayOrderInvalid"] = "ترتيب العرض يجب أن يكون صفرًا أو أكبر.",
            ["Errors.Home.HeroActionsRequired"] = "يجب إضافة زر دعوة لاتخاذ إجراء واحد على الأقل في القسم الرئيسي.",
            ["Errors.Home.PrimaryActionRequired"] = "يجب تحديد زر دعوة رئيسي واحد في القسم الرئيسي.",
            ["Errors.Home.StatKeyRequired"] = "مفتاح الإحصائية في القسم الرئيسي مطلوب.",
            ["Errors.Home.StatValueRequired"] = "قيمة الإحصائية في القسم الرئيسي مطلوبة.",
            ["Errors.Home.TechStackRequired"] = "يجب إضافة بطاقة تقنية واحدة على الأقل.",
            ["Errors.Home.TechCardKeyRequired"] = "مفتاح البطاقة التقنية مطلوب.",
            ["Errors.Home.FeaturedProjectsRequired"] = "يجب إضافة مشروع مميز واحد على الأقل.",
            ["Errors.Home.FeaturedErpRequired"] = "يجب أن يظهر مشروع ERP مميز واحد على الأقل في الصفحة الرئيسية.",
            ["Errors.Home.ProjectKeyRequired"] = "مفتاح المشروع المميز مطلوب.",
            ["Errors.Home.ProjectSlugRequired"] = "معرّف المشروع المميز (slug) مطلوب.",
            ["Errors.Home.ErpCardKeyRequired"] = "مفتاح بطاقة إبراز ERP مطلوب.",
            ["Errors.Home.BusinessValueRequired"] = "يجب إضافة ركيزة قيمة أعمال واحدة على الأقل.",
            ["Errors.Home.PillarKeyRequired"] = "مفتاح ركيزة قيمة الأعمال مطلوب.",
            ["Errors.Home.ContactPrimaryUrlRequired"] = "رابط الدعوة الرئيسي في قسم التواصل مطلوب.",
            ["Errors.Auth.InvalidCredentials"] = "اسم المستخدم أو كلمة المرور غير صحيحة.",
            ["Errors.Auth.NotConfigured"] = "لم يتم إعداد المصادقة. اضبط بيانات المدير ومفتاح التوقيع.",
            ["Errors.Common.Unexpected"] = "حدث خطأ غير متوقع في الخادم."
        }
    };

    public string this[string key, string? culture = null]
    {
        get
        {
            var normalizedCulture = NormalizeCulture(culture);
            if (Values[normalizedCulture].TryGetValue(key, out var value))
            {
                return value;
            }

            return Values["en"].TryGetValue(key, out var fallback) ? fallback : key;
        }
    }

    public string NormalizeCulture(string? culture)
    {
        if (string.IsNullOrWhiteSpace(culture))
        {
            return "en";
        }

        var normalized = culture.Trim().Split('-', '_')[0].ToLowerInvariant();
        return SupportedCultures.Contains(normalized) ? normalized : "en";
    }

    public string ResolveDirection(string culture)
    {
        return NormalizeCulture(culture) == "ar" ? "rtl" : "ltr";
    }
}
