public enum Language
{
    En,
    Bg,
}
public static class LanguageExtensions
{
    // using (this Lanugage language) makes it akin to a function of Language,
    // thus the function may be called using Language.En.ToString()
    public static string ToCode(this Language language) => language switch
    {
        Language.En => "en",
        Language.Bg => "bg",
        _ => "en"
    };
}