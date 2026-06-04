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
