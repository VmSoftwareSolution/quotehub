using System.Security.Cryptography;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using QuoteHub.Infrastructure.Persistence;
using QuoteHub.Infrastructure.Security;

namespace QuoteHub.Infrastructure.Tests.Persistence;

/// <summary>
/// El esquema se crea con los scripts de <c>database/ddl</c>, no desde EF. Este test falla si una tabla, columna o
/// índice único del modelo de EF no está en los scripts, para que el SQL y el código no se desalineen en silencio.
/// </summary>
public sealed class DatabaseScriptsTests
{
    private static readonly string Scripts = ReadDdlScripts();

    public static TheoryData<string, string> ModelColumns()
    {
        var data = new TheoryData<string, string>();
        foreach (var entity in CreateModel().GetEntityTypes())
        {
            var table = entity.GetTableName()!;
            foreach (var property in entity.GetProperties())
            {
                data.Add(table, property.GetColumnName());
            }
        }

        return data;
    }

    public static TheoryData<string> ModelUniqueIndexes()
    {
        var data = new TheoryData<string>();
        foreach (var index in CreateModel().GetEntityTypes().SelectMany(e => e.GetIndexes()).Where(i => i.IsUnique))
        {
            data.Add(index.GetDatabaseName()!);
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(ModelColumns))]
    public void Scripts_DeclareEveryMappedColumn(string table, string column)
    {
        var match = TableBlock(table).Match(Scripts);

        Assert.True(match.Success, $"database/ddl no crea la tabla '{table}'.");
        Assert.Matches(new Regex($@"^\s*{column}\s", RegexOptions.Multiline), match.Groups["body"].Value);
    }

    [Theory]
    [MemberData(nameof(ModelUniqueIndexes))]
    public void Scripts_DeclareEveryUniqueIndex(string index)
    {
        Assert.Matches(new Regex($@"CREATE UNIQUE INDEX IF NOT EXISTS {index}\s"), Scripts);
    }

    private static Regex TableBlock(string table) =>
        new($@"CREATE TABLE IF NOT EXISTS {table}\s*\((?<body>.*?)\n\);", RegexOptions.Singleline);

    private static Microsoft.EntityFrameworkCore.Metadata.IModel CreateModel()
    {
        var key = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        var protector = new SensitiveDataProtector(Options.Create(new EncryptionOptions
        {
            ActiveKeyId = "v1",
            Keys = new() { ["v1"] = key },
            LookupHashKey = key,
        }));
        var options = new DbContextOptionsBuilder<QuoteHubDbContext>()
            .UseNpgsql("Host=unused")
            .UseSnakeCaseNamingConvention()
            .Options;

        using var context = new QuoteHubDbContext(options, protector);
        return context.Model;
    }

    private static string ReadDdlScripts()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !Directory.Exists(Path.Combine(directory.FullName, "database", "ddl")))
        {
            directory = directory.Parent;
        }

        Assert.NotNull(directory);
        var files = Directory.GetFiles(Path.Combine(directory.FullName, "database", "ddl"), "*.sql").Order();
        return string.Join('\n', files.Select(File.ReadAllText));
    }
}
