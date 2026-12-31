using NUnit.Framework;
using PharmacyTests.Pages;
using PharmacyTests.Support;
using Reqnroll;

namespace PharmacyTests.Steps;

/// <summary>Returning a dispensed item and searching the dispense log.</summary>
[Binding]
public sealed class ReturnSteps
{
    private readonly ScenarioState _state;

    public ReturnSteps(ScenarioState state)
    {
        _state = state;
    }

    private DispenseLog Log => new(_state.Page);

    [When("I return the log entry for {string}")]
    public Task WhenIReturnTheLogEntryFor(string patient) => Log.ReturnEntryAsync(patient);

    [When("I search the dispense log for {string}")]
    public Task WhenISearchTheDispenseLogFor(string text) => Log.SearchForAsync(text);

    [Then("the log message is {string}")]
    public async Task ThenTheLogMessageIs(string expected) => Assert.That(await Log.MessageAsync(), Is.EqualTo(expected), "Log message");

    [Then("the log entry for {string} has the status {string}")]
    public async Task ThenTheLogEntryForHasTheStatus(string patient, string status) =>
        Assert.That(await Log.StatusOfAsync(patient), Is.EqualTo(status), $"Status of the entry for {patient}");

    [Then("the log entry for {string} can be returned")]
    public async Task ThenTheLogEntryForCanBeReturned(string patient) =>
        Assert.That(await Log.CanReturnAsync(patient), Is.True, $"Return button shown for {patient}");

    [Then("the log entry for {string} cannot be returned")]
    public async Task ThenTheLogEntryForCannotBeReturned(string patient) =>
        Assert.That(await Log.CanReturnAsync(patient), Is.False, $"Return button shown for {patient}");

    [Then("the log summary reads {string}")]
    public async Task ThenTheLogSummaryReads(string expected) => Assert.That(await Log.SummaryAsync(), Is.EqualTo(expected), "Log summary");

    [Then("the log search notice reads {string}")]
    public async Task ThenTheLogSearchNoticeReads(string expected) =>
        Assert.That(await Log.NoMatchNoticeAsync(), Is.EqualTo(expected), "Log search notice");
}
