using Microsoft.Playwright;

namespace PharmacyTests.Pages;

/// <summary>The dispense log tab: its search box, the dispensed/returned summary, each entry's status and the Return button.</summary>
public class DispenseLog : BasePage
{
    public DispenseLog(IPage page) : base(page)
    {
    }

    private static string Row(string patient) => $"#log-rows tr[data-patient='{patient}']";

    private async Task<string> TextAsync(string selector) => (await Page.Locator(selector).InnerTextAsync()).Trim();

    /// <summary>The log lives on its own tab, so it is opened before anything on it is read or clicked.</summary>
    public async Task OpenAsync()
    {
        await Page.Locator("#tab-log").ClickAsync();
        await Page.Locator("#log-search").WaitForAsync();
    }

    public async Task<string> StatusOfAsync(string patient)
    {
        await OpenAsync();
        return await TextAsync(Row(patient) + " .status");
    }

    public async Task<bool> CanReturnAsync(string patient)
    {
        await OpenAsync();
        await Page.Locator(Row(patient)).WaitForAsync();
        return await Page.Locator(Row(patient) + " .return-entry").CountAsync() > 0;
    }

    public async Task ReturnEntryAsync(string patient)
    {
        await OpenAsync();
        await Page.Locator(Row(patient) + " .return-entry").ClickAsync();
        await Page.Locator("#log-message .alert").WaitForAsync();
    }

    public async Task<string> MessageAsync()
    {
        await OpenAsync();
        return await TextAsync("#log-message .alert");
    }

    public async Task<string> SummaryAsync()
    {
        await OpenAsync();
        return await TextAsync("#log-summary");
    }

    public async Task SearchForAsync(string text)
    {
        await OpenAsync();
        await Page.Locator("#log-search").FillAsync(text);
    }

    public async Task<string> NoMatchNoticeAsync()
    {
        await OpenAsync();
        return await TextAsync("#log-no-match");
    }
}
