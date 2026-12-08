namespace MrBlumi.NotifyPropertyChanged.Tests.Helpers;

public static class ModuleInitializer
{
    [Before(TestDiscovery)]
    public static Task Configure(BeforeTestDiscoveryContext context)
    {
        context.Settings.Reporting.HtmlReportEnabled = false;
        context.Settings.Reporting.JsonReportEnabled = false;

        VerifySourceGenerators.Initialize();
        UseProjectRelativeDirectory("Snapshots");

        return Task.CompletedTask;
    }
}
