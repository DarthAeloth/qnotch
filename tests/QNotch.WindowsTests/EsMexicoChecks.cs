using QNotch.Core;
using QNotch.Modules.Agents;
using QNotch.Modules.Ai;
using QNotch.Modules.FileTray;

static class EsMexicoChecks
{
    public static void Run()
    {
        static void Equal(string expected, string actual)
        {
            if (expected != actual) throw new Exception($"Expected {expected}, got {actual}");
        }
        try
        {
            L.Init(null, "es-MX");
            Equal("IA", L.T("ai.name"));
            Equal("Audífonos", L.T("headphones.name"));
            Equal("2 días", AiWindowItem.WindowLabel(new UsageWindow("2-day", 20, null, DurationSeconds: 172800)));
            Equal("1 hora", AiWindowItem.WindowLabel(new UsageWindow("1-hour", 20, null, DurationSeconds: 3600)));
            Equal("45 minutos", AiWindowItem.WindowLabel(new UsageWindow("45-min", 20, null, DurationSeconds: 2700)));
            Equal("Semanal", AiWindowItem.WindowLabel(new UsageWindow("ai.weekly", 20, null, DurationSeconds: 604800)));
            Equal("Codex necesita tu permiso para usar Bash", AgentsViews.PermissionMessage("Codex needs your permission to use Bash"));
            Equal("My project message", AgentsViews.PermissionMessage("My project message"));
            Equal("es-MX", Calc.Windows.UiText.Resolve(null, System.Globalization.CultureInfo.GetCultureInfo("es-MX")));
            Equal("Configuración", Calc.Windows.UiText.For("es-MX")["settings"]);
            if (!PhoneSharePage.Html.Contains("lang=\"es-MX\"") || !PhoneSharePage.Html.Contains("Elige fotos o archivos"))
                throw new Exception("Phone page was not translated");
            if (!PhoneSharePage.Html.Contains("x.open(\"PUT\", \"u?name=\""))
                throw new Exception("Phone upload protocol changed");
            L.Init(null, "en");
            Equal("2-day", L.En("2-day"));
            if (!PhoneSharePage.Html.Contains("lang=\"en\"")) throw new Exception("English phone page changed");
        }
        finally { L.Init(null, "en"); }
    }
}
