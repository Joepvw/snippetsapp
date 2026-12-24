using System.Text;
using FluentAssertions;
using SnippetLauncher.Core.Domain;
using SnippetLauncher.Core.Storage;

namespace SnippetLauncher.Core.Tests;

/// <summary>
/// Pins the on-disk text of snippet files. Users have these files in their own git repo, so a YAML
/// library upgrade that writes the same snippet differently shows up as noise in their sync.
/// The expected text was written by YamlDotNet 17.0.1.
/// </summary>
public sealed class SnippetFileFormatTests : IDisposable
{
    private static readonly DateTimeOffset Created = new(2026, 4, 28, 10, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Updated = new(2026, 5, 1, 8, 30, 15, TimeSpan.Zero);

    private const string ExistingFile = """
        ---
        id: bestaand
        title: "Prijzen: \"NL\" & it's #1 — café €"
        tags:
        - faq
        - '#hashtag'
        - 'true: ja'
        - 2026-04-28
        - "\U0001F600"
        - a, b
        placeholders:
        - name: customer_name
          label: Klantnaam
          default: ''
        - name: adres
          label: '[adres]'
          default: >-
            Straat 1

            1234 AB  Plaats

            'Nederland'
        - name: pad
          label: C:\map\x
          default: 123
        created: 2026-04-28T10:00:00+00:00
        updated: 2026-05-01T08:30:15+00:00
        ---
        Hoi {customer_name},

          ingesprongen regel met "quotes", 'quotes' en een tab:	einde
        ---
        Groet — café € 😀

        """;

    private readonly string _tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());

    public SnippetFileFormatTests() => Directory.CreateDirectory(_tempDir);

    [Fact]
    public async Task LoadAndSave_ExistingFile_KeepsTextIdentical()
    {
        var path = Path.Combine(_tempDir, "bestaand.md");
        var before = OnDisk(ExistingFile);
        File.WriteAllText(path, before, Encoding.UTF8);

        var clock = new FakeClock(Updated);
        using var usage = new UsageStore(Path.Combine(_tempDir, ".local", "usage.json"), clock);
        using var repo = new SnippetRepository(_tempDir, usage, clock);
        await repo.LoadAllAsync();
        await repo.SaveAsync(repo.Get("bestaand")!);

        File.ReadAllText(path, Encoding.UTF8).Should().Be(before);
    }

    /// <summary>17.0.1 wrote these unquoted, so they came back as null or without the tab.</summary>
    [Theory]
    [InlineData("null")]
    [InlineData("~")]
    [InlineData("\tingesprongen")]
    [InlineData("tab erachter\t")]
    [InlineData("\n")]
    public void Serialize_ValueThatOlderVersionLost_SurvivesRoundTrip(string value)
    {
        var snippet = new Snippet("x", "X", [], "body", [new Placeholder("n", "L", value)], Created, Updated);

        var restored = SnippetSerializer.Deserialize("x", SnippetSerializer.Serialize(snippet));

        restored.Placeholders.Should().ContainSingle().Which.Default.Should().Be(value);
    }

    /// <summary>The frontmatter uses the platform newline, the delimiters and the body use LF.</summary>
    private static string OnDisk(string text)
    {
        var lf = text.ReplaceLineEndings("\n");
        var close = lf.IndexOf("\n---\n", StringComparison.Ordinal) + 1;
        return "---\n" + lf[4..close].ReplaceLineEndings(Environment.NewLine) + lf[close..];
    }

    public void Dispose()
    {
        try { Directory.Delete(_tempDir, recursive: true); } catch (IOException) { }
    }
}
