using PharmacyTests.Support;
using Microsoft.Playwright;

namespace PharmacyTests.Pages;

/// <summary>
/// MedStock Pharmacy demo (https://thatsajit.github.io/demo/pharmacy/): inventory table with search and
/// filters, the add-drug form, the dispense form, the alerts lists and the dispense log. One page object,
/// because the app is a single page with tabs.
/// </summary>
public class PharmacyPage : BasePage
{
    public PharmacyPage(IPage page) : base(page)
    {
    }

    private ILocator DrugRows => Page.Locator("#drug-rows tr:not(.empty)");
    private ILocator AddMessage => Page.Locator("#add-message .alert");
    private ILocator DispenseMessage => Page.Locator("#dispense-message .alert");

    // Selectors from an older build of the app that no longer match: used to demonstrate self-healing.
    private const string LegacySearch = "#inventory-search-legacy";
    private const string LegacyAddName = "#drug-name-legacy";
    private const string LegacyAddSubmit = "button#add-drug-legacy";

    /// <summary>Opens the app with its demo data reset, so every scenario starts from the same inventory.</summary>
    public async Task<PharmacyPage> OpenAsync()
    {
        await Page.GotoAsync(TestConfig.BaseUrl.TrimEnd('/') + "/?reset=1");
        await DrugRows.First.WaitForAsync();
        return this;
    }

    public Task OpenInventoryTabAsync() => Page.ClickAsync("#tab-inventory");
    public async Task OpenDispenseTabAsync() { await Page.ClickAsync("#tab-dispense"); await Page.Locator("#dispense-drug").WaitForAsync(); }
    public Task OpenAlertsTabAsync() => Page.ClickAsync("#tab-alerts");
    public Task OpenLogTabAsync() => Page.ClickAsync("#tab-log");

    // ---- inventory ----
    public Task SearchAsync(string text) => Page.FillAsync("#search", text);
    public Task FilterFormAsync(string form) => Page.SelectOptionAsync("#filter-form", new SelectOptionValue { Label = form });
    public Task FilterPrescriptionOnlyAsync(bool on) => Page.SetCheckedAsync("#filter-rx", on);
    public Task<int> DrugRowCountAsync() => DrugRows.CountAsync();
    public async Task<IReadOnlyList<string>> DrugNamesAsync() => (await DrugRows.Locator(".name").AllInnerTextsAsync()).Select(t => t.Trim()).ToList();
    public async Task<int> StatDrugsAsync() => int.Parse(await Page.InnerTextAsync("#stat-drugs"));
    public async Task<string> StockOfAsync(string drug) => (await Page.InnerTextAsync($"#drug-rows tr[data-name='{drug}'] .stock")).Trim();
    public async Task<IReadOnlyList<string>> FlagsOfAsync(string drug) => (await Page.Locator($"#drug-rows tr[data-name='{drug}'] .flags .badge").AllInnerTextsAsync()).ToList();

    /// <summary>Keys: name, strength, form, stock, reorder, expiry (yyyy-MM-dd), price, rx (true/false). Only the keys present are set.</summary>
    public async Task FillAddFormAsync(IReadOnlyDictionary<string, string> form)
    {
        if (form.TryGetValue("name", out var name)) await Page.FillAsync("#add-name", name);
        if (form.TryGetValue("strength", out var strength)) await Page.FillAsync("#add-strength", strength);
        if (form.TryGetValue("form", out var type)) await Page.SelectOptionAsync("#add-form-type", new SelectOptionValue { Label = type });
        if (form.TryGetValue("stock", out var stock)) await Page.FillAsync("#add-stock", stock);
        if (form.TryGetValue("reorder", out var reorder)) await Page.FillAsync("#add-reorder", reorder);
        if (form.TryGetValue("expiry", out var expiry)) await Page.FillAsync("#add-expiry", expiry);
        if (form.TryGetValue("price", out var price)) await Page.FillAsync("#add-price", price);
        if (form.TryGetValue("rx", out var rx)) await Page.SetCheckedAsync("#add-rx", bool.Parse(rx));
    }

    public Task SubmitAddFormAsync() => Page.ClickAsync("#add-submit");
    public async Task<string> AddMessageAsync() => (await AddMessage.InnerTextAsync()).Trim();

    // ---- dispense ----
    /// <summary>Keys: drug (option text prefix, e.g. "Paracetamol"), quantity, patient, prescription.</summary>
    public async Task FillDispenseFormAsync(IReadOnlyDictionary<string, string> form)
    {
        if (form.TryGetValue("drug", out var drug))
        {
            var options = await Page.Locator("#dispense-drug option").AllAsync();
            foreach (var o in options)
            {
                if ((await o.InnerTextAsync()).StartsWith(drug))
                {
                    await Page.SelectOptionAsync("#dispense-drug", new SelectOptionValue { Value = await o.GetAttributeAsync("value") });
                    break;
                }
            }
        }
        if (form.TryGetValue("quantity", out var qty)) await Page.FillAsync("#dispense-qty", qty);
        if (form.TryGetValue("patient", out var patient)) await Page.FillAsync("#dispense-patient", patient);
        if (form.TryGetValue("prescription", out var rx)) await Page.FillAsync("#dispense-rx", rx);
    }

    public Task SubmitDispenseAsync() => Page.ClickAsync("#dispense-submit");
    public async Task<string> DispenseMessageAsync() => (await DispenseMessage.InnerTextAsync()).Trim();

    // ---- alerts and log ----
    public async Task<IReadOnlyList<string>> LowStockNamesAsync() => await NamesAsync("#low-rows tr:not(.empty)");
    public async Task<IReadOnlyList<string>> ExpiringNamesAsync() => await NamesAsync("#exp-rows tr:not(.empty)");
    public async Task<int> AlertCountAsync() => int.Parse(await Page.InnerTextAsync("#alert-count"));
    public Task<int> LogRowCountAsync() => Page.Locator("#log-rows tr").CountAsync();
    public async Task<string> FirstLogRowAsync() => await Page.Locator("#log-rows tr").CountAsync() == 0 ? "" : await Page.Locator("#log-rows tr").First.InnerTextAsync();

    private async Task<IReadOnlyList<string>> NamesAsync(string selector)
    {
        var names = new List<string>();
        foreach (var row in await Page.Locator(selector).AllAsync())
        {
            names.Add(await row.GetAttributeAsync("data-name") ?? "");
        }
        return names;
    }

    // ---- restock and reorder suggestions ----
    public async Task OpenRestockTabAsync() { await Page.ClickAsync("#tab-restock"); await Page.Locator("#restock-drug").WaitForAsync(); }

    /// <summary>Keys: drug (option text prefix), quantity, expiry (yyyy-MM-dd), supplier.</summary>
    public async Task FillRestockFormAsync(IReadOnlyDictionary<string, string> form)
    {
        if (form.TryGetValue("drug", out var drug))
        {
            foreach (var o in await Page.Locator("#restock-drug option").AllAsync())
            {
                if ((await o.InnerTextAsync()).StartsWith(drug))
                {
                    await Page.SelectOptionAsync("#restock-drug", new SelectOptionValue { Value = await o.GetAttributeAsync("value") });
                    break;
                }
            }
        }
        if (form.TryGetValue("quantity", out var qty)) await Page.FillAsync("#restock-qty", qty);
        if (form.TryGetValue("expiry", out var expiry)) await Page.FillAsync("#restock-expiry", expiry);
        if (form.TryGetValue("supplier", out var supplier)) await Page.FillAsync("#restock-supplier", supplier);
    }

    public Task SubmitRestockAsync() => Page.ClickAsync("#restock-submit");
    public async Task<string> RestockMessageAsync() => (await Page.Locator("#restock-message .alert").InnerTextAsync()).Trim();
    public Task<int> RestockLogCountAsync() => Page.Locator("#restock-rows tr").CountAsync();
    public async Task<string> FirstRestockRowAsync() => await Page.Locator("#restock-rows tr").CountAsync() == 0 ? "" : await Page.Locator("#restock-rows tr").First.InnerTextAsync();

    /// <summary>Drug name to suggested order quantity, from the Alerts tab.</summary>
    public async Task<Dictionary<string, string>> ReorderSuggestionsAsync()
    {
        var map = new Dictionary<string, string>();
        foreach (var row in await Page.Locator("#reorder-rows tr:not(.empty)").AllAsync())
        {
            map[await row.GetAttributeAsync("data-name") ?? ""] = (await row.Locator(".suggested").InnerTextAsync()).Trim();
        }
        return map;
    }

    // ---- self-healing demonstrations ----
    public async Task SearchWithLegacyLocatorAsync(string text)
    {
        var field = await SelfHealingLocators.FindAsync(Page, LegacySearch, "Search field of the inventory (placeholder \"name or form\")");
        await field.FillAsync(text);
    }

    public async Task TypeDrugNameWithLegacyLocatorAsync(string name)
    {
        var field = await SelfHealingLocators.FindAsync(Page, LegacyAddName, "Name field of the add-drug form");
        await field.FillAsync(name);
    }

    public async Task SubmitAddFormWithLegacyLocatorAsync()
    {
        var button = await SelfHealingLocators.FindAsync(Page, LegacyAddSubmit, "\"Add drug\" button");
        await button.ClickAsync();
    }
}
