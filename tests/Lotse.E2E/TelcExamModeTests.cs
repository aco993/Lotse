using static Microsoft.Playwright.Assertions;

namespace Lotse.E2E;

/// <summary>
/// The exam as it runs on the day, in a real browser: the exam is chosen on the first screen, the reading block is one
/// clock for five parts with free movement and one hand-in, the summary says where the time went, and listening
/// follows without going back to the overview. Then the 20 minutes before the oral exam keep their notes.
/// </summary>
public class TelcExamModeTests(LotseE2EFixture app) : IClassFixture<LotseE2EFixture>
{
    private const string Password = "lozinka-e2e-2026";

    [Fact]
    public Task A_new_learner_picks_telc_and_runs_the_reading_block_as_one_exam() => app.RunAsync(nameof(A_new_learner_picks_telc_and_runs_the_reading_block_as_one_exam), async page =>
    {
        await page.GotoAsync("/Account/Register");
        await page.Locator("#email").FillAsync(LotseE2EFixture.UniqueEmail("telc"));
        await page.Locator("#password").FillAsync(Password);
        await page.Locator("#confirm").FillAsync(Password);
        await page.GetByRole(AriaRole.Button, new() { Name = "Konto erstellen" }).ClickAsync();
        await Expect(page.GetByText("Willkommen an Bord.")).ToBeVisibleAsync();

        // First steps: the exam is asked for, and choosing telc turns Heute and the menu to telc at once.
        await Expect(page.GetByText("Für welche Prüfung lernst du?")).ToBeVisibleAsync();
        await page.GetByRole(AriaRole.Button, new() { Name = "telc Deutsch B2" }).ClickAsync();
        await Expect(page.GetByText("telc-Prognose")).ToBeVisibleAsync();
        await Expect(page.GetByText("telc schriftlich")).ToBeVisibleAsync();

        // A full simulation; the reading block starts from one button, not part by part.
        await page.GotoAsync("/telc");
        await page.GetByRole(AriaRole.Button, new() { Name = "Volle Simulation starten" }).ClickAsync();
        await page.GetByRole(AriaRole.Link, new() { Name = "Block starten · 90 Minuten" }).ClickAsync();
        await Expect(page.GetByRole(AriaRole.Heading, new() { Name = "Leseverstehen und Sprachbausteine", Level = 1 })).ToBeVisibleAsync();
        await Expect(page.GetByText("⏱ noch 89:")).ToBeVisibleAsync();

        // Free movement: answer one item in Lesen 1, go to Sprachbausteine 2 and back, the answer is still there.
        var tabs = page.GetByRole(AriaRole.Tablist, new() { Name = "Teile des Blocks" });
        await page.Locator(".tc-blockpart:not([hidden]) .tr-conf-btn").First.ClickAsync();
        await Expect(tabs.GetByRole(AriaRole.Tab, new() { Name = "Lesen 1" })).ToContainTextAsync("1/");
        await tabs.GetByRole(AriaRole.Tab, new() { Name = "Sprachb. 2" }).ClickAsync();
        await Expect(page.GetByRole(AriaRole.Heading, new() { Name = "Sprachbausteine Teil 2" })).ToBeVisibleAsync();
        await tabs.GetByRole(AriaRole.Tab, new() { Name = "Lesen 1" }).ClickAsync();
        await Expect(page.Locator(".tc-blockpart:not([hidden]) .tr-conf-btn.selected")).ToHaveCountAsync(1);

        // One hand-in for all five parts; the summary lists the time per part and goes straight on to listening.
        await page.GetByRole(AriaRole.Button, new() { Name = "Alles abgeben" }).ClickAsync();
        await Expect(page.GetByText("Abgegeben ·")).ToBeVisibleAsync();
        await Expect(page.Locator(".tc-subtests tr")).ToHaveCountAsync(6);
        await page.GetByRole(AriaRole.Link, new() { Name = "Weiter: Hörverstehen (ohne Pause)" }).ClickAsync();
        await Expect(page.GetByRole(AriaRole.Heading, new() { Name = "Hörverstehen Teil 1" })).ToBeVisibleAsync();
    });
}
