namespace MrBlumi.NotifyPropertyChanged.IntegrationTests.Helpers;

public static class ModuleInitializer
{
    [Before(TestDiscovery)]
    public static Task Configure(BeforeTestDiscoveryContext context)
    {
        context.Settings.Reporting.HtmlReportEnabled = false;
        context.Settings.Reporting.JsonReportEnabled = false;

        return Task.CompletedTask;
    }
}
