using Microsoft.Playwright;

namespace PharmacyTests.Pages;

/// <summary>The inventory tab's totals, the dispense form's stock hint, the log's empty notice and the reset button.</summary>
public class Dashboard : BasePage
{
    public Dashboard(IPage page) : base(page)
    {
    }

    private async Task<string> TextAsync(string selector) => (await Page.Locator(selector).InnerTextAsync()).Trim();

    /// <summary>The totals sit on the inventory tab, so it is opened before they are read.</summary>
    public async Task OpenSummaryAsync()
    {
        await Page.Locator("#tab-inventory").ClickAsync();
        await Page.Locator("#stat-drugs").WaitForAsync();
    }

    public Task<string> DrugsAsync() => TextAsync("#stat-drugs");
    public Task<string> UnitsAsync() => TextAsync("#stat-units");
    public Task<string> StockValueAsync() => TextAsync("#stat-value");

    /// <summary>Opens the dispense tab and selects the first drug whose option starts with the given name.</summary>
    public async Task PickForDispenseAsync(string drug)
    {
        await Page.Locator("#tab-dispense").ClickAsync();
        var select = Page.Locator("#dispense-drug");
        await select.WaitForAsync();
        foreach (var option in await select.Locator("option").AllAsync())
        {
            if ((await option.InnerTextAsync()).StartsWith(drug))
            {
                await select.SelectOptionAsync(await option.GetAttributeAsync("value") ?? "");
                return;
            }
        }
        throw new ArgumentException($"No dispense option starting with {drug}");
    }

    public Task<string> StockHintAsync() => TextAsync("#dispense-stock-hint");

    public Task<string> LogNoticeAsync() => TextAsync("#log-empty");

    /// <summary>Clicks the reset button and returns to the inventory tab, where the reset message is shown.</summary>
    public async Task ResetDemoDataAsync()
    {
        await Page.Locator("#reset").ClickAsync();
        await Page.Locator("#tab-inventory").ClickAsync();
    }
}
