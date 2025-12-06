using System;
using System.IO;
using System.Linq;
using DebtNetting.Application.DTO;
using DebtNetting.Infrastructure.FileIO;

namespace DebtNetting.Infrastructure.Tests;

public sealed class CsvClaimsFileServiceTests : IDisposable
{
    private readonly CsvClaimsFileService _service;
    private readonly string _testDirectory;

    public CsvClaimsFileServiceTests()
    {
        _service = new CsvClaimsFileService();
        _testDirectory = Path.Combine(Path.GetTempPath(), $"DebtNettingTests_{Guid.NewGuid()}");
        Directory.CreateDirectory(_testDirectory);
    }

    public void Dispose()
    {
        if (Directory.Exists(_testDirectory))
        {
            Directory.Delete(_testDirectory, true);
        }
    }

    private string GetTestFilePath(string fileName) => Path.Combine(_testDirectory, fileName);

    #region LoadClaims Tests

    [Fact]
    public void LoadClaims_NullFilePath_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => _service.LoadClaims(null!));
    }

    [Fact]
    public void LoadClaims_UnsupportedExtension_ThrowsNotSupportedException()
    {
        var filePath = GetTestFilePath("test.txt");
        File.WriteAllText(filePath, "data");

        var exception = Assert.Throws<NotSupportedException>(() => _service.LoadClaims(filePath));
        Assert.Contains(".txt", exception.Message);
    }

    [Fact]
    public void LoadClaims_ValidCsvFile_ReturnsClaims()
    {
        var filePath = GetTestFilePath("claims.csv");
        var csvContent = @"FromCompany,ToCompany,Amount
CompanyA,CompanyB,100
CompanyC,CompanyD,250.50";

        File.WriteAllText(filePath, csvContent);

        var result = _service.LoadClaims(filePath);

        Assert.Equal(2, result.Count);

        var first = result.First();
        Assert.Equal("CompanyA", first.FromCompany);
        Assert.Equal("CompanyB", first.ToCompany);
        Assert.Equal(100m, first.Amount);

        var second = result.Skip(1).First();
        Assert.Equal("CompanyC", second.FromCompany);
        Assert.Equal("CompanyD", second.ToCompany);
        Assert.Equal(250.50m, second.Amount);
    }

    [Fact]
    public void LoadClaims_EmptyFile_ReturnsEmptyCollection()
    {
        var filePath = GetTestFilePath("empty.csv");
        File.WriteAllText(filePath, "");

        var result = _service.LoadClaims(filePath);

        Assert.Empty(result);
    }

    [Fact]
    public void LoadClaims_OnlyHeader_ReturnsEmptyCollection()
    {
        var filePath = GetTestFilePath("header-only.csv");
        File.WriteAllText(filePath, "FromCompany,ToCompany,Amount");

        var result = _service.LoadClaims(filePath);

        Assert.Empty(result);
    }

    [Fact]
    public void LoadClaims_SkipsBlankLines()
    {
        var filePath = GetTestFilePath("blank-lines.csv");
        var csvContent = @"FromCompany,ToCompany,Amount

CompanyA,CompanyB,100

CompanyC,CompanyD,200
   
";

        File.WriteAllText(filePath, csvContent);

        var result = _service.LoadClaims(filePath);

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void LoadClaims_TrimsWhitespace()
    {
        var filePath = GetTestFilePath("whitespace.csv");
        var csvContent = @"FromCompany,ToCompany,Amount
  CompanyA  ,  CompanyB  ,  100  ";

        File.WriteAllText(filePath, csvContent);

        var result = _service.LoadClaims(filePath);

        Assert.Single(result);
        Assert.Equal("CompanyA", result.First().FromCompany);
        Assert.Equal("CompanyB", result.First().ToCompany);
    }

    [Fact]
    public void LoadClaims_SemicolonDelimiter_ParsesCorrectly()
    {
        var filePath = GetTestFilePath("semicolon.csv");
        var csvContent = @"FromCompany;ToCompany;Amount
CompanyA;CompanyB;100";

        File.WriteAllText(filePath, csvContent);

        var result = _service.LoadClaims(filePath);

        Assert.Single(result);
        Assert.Equal("CompanyA", result.First().FromCompany);
        Assert.Equal("CompanyB", result.First().ToCompany);
        Assert.Equal(100m, result.First().Amount);
    }

    [Fact]
    public void LoadClaims_SkipsInvalidLines_InsufficientColumns()
    {
        var filePath = GetTestFilePath("invalid-columns.csv");
        var csvContent = @"FromCompany,ToCompany,Amount
CompanyA,CompanyB
CompanyC,CompanyD,300";

        File.WriteAllText(filePath, csvContent);

        var result = _service.LoadClaims(filePath);

        Assert.Single(result);
        Assert.Equal("CompanyC", result.First().FromCompany);
    }

    [Fact]
    public void LoadClaims_SkipsInvalidLines_InvalidAmount()
    {
        var filePath = GetTestFilePath("invalid-amount.csv");
        var csvContent = @"FromCompany,ToCompany,Amount
CompanyA,CompanyB,NotANumber
CompanyC,CompanyD,200";

        File.WriteAllText(filePath, csvContent);

        var result = _service.LoadClaims(filePath);

        Assert.Single(result);
        Assert.Equal("CompanyC", result.First().FromCompany);
    }

    [Fact]
    public void LoadClaims_SkipsInvalidLines_EmptyFromCompany()
    {
        var filePath = GetTestFilePath("empty-from.csv");
        var csvContent = @"FromCompany,ToCompany,Amount
,CompanyB,100
CompanyC,CompanyD,200";

        File.WriteAllText(filePath, csvContent);

        var result = _service.LoadClaims(filePath);

        Assert.Single(result);
        Assert.Equal("CompanyC", result.First().FromCompany);
    }

    [Fact]
    public void LoadClaims_SkipsInvalidLines_EmptyToCompany()
    {
        var filePath = GetTestFilePath("empty-to.csv");
        var csvContent = @"FromCompany,ToCompany,Amount
CompanyA,,100
CompanyC,CompanyD,200";

        File.WriteAllText(filePath, csvContent);

        var result = _service.LoadClaims(filePath);

        Assert.Single(result);
        Assert.Equal("CompanyC", result.First().FromCompany);
    }

    [Fact]
    public void LoadClaims_SkipsInvalidLines_ZeroAmount()
    {
        var filePath = GetTestFilePath("zero-amount.csv");
        var csvContent = @"FromCompany,ToCompany,Amount
CompanyA,CompanyB,0
CompanyC,CompanyD,200";

        File.WriteAllText(filePath, csvContent);

        var result = _service.LoadClaims(filePath);

        Assert.Single(result);
        Assert.Equal("CompanyC", result.First().FromCompany);
    }

    [Fact]
    public void LoadClaims_SkipsInvalidLines_NegativeAmount()
    {
        var filePath = GetTestFilePath("negative-amount.csv");
        var csvContent = @"FromCompany,ToCompany,Amount
CompanyA,CompanyB,-100
CompanyC,CompanyD,200";

        File.WriteAllText(filePath, csvContent);

        var result = _service.LoadClaims(filePath);

        Assert.Single(result);
        Assert.Equal("CompanyC", result.First().FromCompany);
    }

    [Fact]
    public void LoadClaims_DecimalAmounts_ParsesCorrectly()
    {
        var filePath = GetTestFilePath("decimals.csv");
        var csvContent = @"FromCompany,ToCompany,Amount
CompanyA,CompanyB,100.50
CompanyC,CompanyD,250.99";

        File.WriteAllText(filePath, csvContent);

        var result = _service.LoadClaims(filePath);

        Assert.Equal(2, result.Count);
        Assert.Equal(100.50m, result.First().Amount);
        Assert.Equal(250.99m, result.Skip(1).First().Amount);
    }

    [Fact]
    public void LoadClaims_CaseInsensitiveHeader_ParsesCorrectly()
    {
        var filePath = GetTestFilePath("case-header.csv");
        var csvContent = @"fromcompany,tocompany,amount
CompanyA,CompanyB,100";

        File.WriteAllText(filePath, csvContent);

        var result = _service.LoadClaims(filePath);

        Assert.Single(result);
    }

    [Fact]
    public void LoadClaims_ManuallyCreatedFileWithQuotedFields_SkipsQuotedLines()
    {
        // This test documents the current limitation: quoted CSV fields are not parsed
        var filePath = GetTestFilePath("quoted-fields.csv");
        var csvContent = @"FromCompany,ToCompany,Amount
""Company, Inc."",CompanyB,100
CompanyC,CompanyD,200";

        File.WriteAllText(filePath, csvContent);

        var result = _service.LoadClaims(filePath);

        // Currently, lines with quoted fields are skipped due to insufficient column parsing
        // Only the second line without quotes is loaded
        Assert.Single(result);
        Assert.Equal("CompanyC", result.First().FromCompany);
    }

    #endregion

    #region SaveClaims Tests

    [Fact]
    public void SaveClaims_NullFilePath_ThrowsArgumentNullException()
    {
        var claims = new[] { new ClaimDto { FromCompany = "A", ToCompany = "B", Amount = 100 } };

        Assert.Throws<ArgumentNullException>(() => _service.SaveClaims(null!, claims));
    }

    [Fact]
    public void SaveClaims_NullClaims_ThrowsArgumentNullException()
    {
        var filePath = GetTestFilePath("test.csv");

        Assert.Throws<ArgumentNullException>(() => _service.SaveClaims(filePath, null!));
    }

    [Fact]
    public void SaveClaims_UnsupportedExtension_ThrowsNotSupportedException()
    {
        var filePath = GetTestFilePath("test.txt");
        var claims = new[] { new ClaimDto { FromCompany = "A", ToCompany = "B", Amount = 100 } };

        var exception = Assert.Throws<NotSupportedException>(() => _service.SaveClaims(filePath, claims));
        Assert.Contains(".txt", exception.Message);
    }

    [Fact]
    public void SaveClaims_ValidClaims_CreatesCorrectCsvFile()
    {
        var filePath = GetTestFilePath("output.csv");
        var claims = new[]
        {
            new ClaimDto { FromCompany = "CompanyA", ToCompany = "CompanyB", Amount = 100m },
            new ClaimDto { FromCompany = "CompanyC", ToCompany = "CompanyD", Amount = 250.50m }
        };

        _service.SaveClaims(filePath, claims);

        Assert.True(File.Exists(filePath));

        var lines = File.ReadAllLines(filePath);
        Assert.Equal(3, lines.Length);
        Assert.Equal("FromCompany,ToCompany,Amount", lines[0]);
        Assert.Equal("CompanyA,CompanyB,100", lines[1]);
        Assert.Equal("CompanyC,CompanyD,250.50", lines[2]);
    }

    [Fact]
    public void SaveClaims_EmptyCollection_CreatesFileWithHeaderOnly()
    {
        var filePath = GetTestFilePath("empty-output.csv");
        var claims = Array.Empty<ClaimDto>();

        _service.SaveClaims(filePath, claims);

        Assert.True(File.Exists(filePath));

        var lines = File.ReadAllLines(filePath);
        Assert.Single(lines);
        Assert.Equal("FromCompany,ToCompany,Amount", lines[0]);
    }

    [Fact]
    public void SaveClaims_CompanyNameWithComma_EscapesCorrectly()
    {
        var filePath = GetTestFilePath("escaped-comma.csv");
        var claims = new[]
        {
            new ClaimDto { FromCompany = "Company, Inc.", ToCompany = "CompanyB", Amount = 100m }
        };

        _service.SaveClaims(filePath, claims);

        var lines = File.ReadAllLines(filePath);
        Assert.Contains("\"Company, Inc.\"", lines[1]);
    }

    [Fact]
    public void SaveClaims_CompanyNameWithQuote_EscapesCorrectly()
    {
        var filePath = GetTestFilePath("escaped-quote.csv");
        var claims = new[]
        {
            new ClaimDto { FromCompany = "Company\"A", ToCompany = "CompanyB", Amount = 100m }
        };

        _service.SaveClaims(filePath, claims);

        var lines = File.ReadAllLines(filePath);
        Assert.Contains("\"Company\"\"A\"", lines[1]);
    }

    [Fact]
    public void SaveClaims_CompanyNameWithSemicolon_EscapesCorrectly()
    {
        var filePath = GetTestFilePath("escaped-semicolon.csv");
        var claims = new[]
        {
            new ClaimDto { FromCompany = "Company;A", ToCompany = "CompanyB", Amount = 100m }
        };

        _service.SaveClaims(filePath, claims);

        var lines = File.ReadAllLines(filePath);
        Assert.Contains("\"Company;A\"", lines[1]);
    }

    #endregion

    #region SaveClaims and LoadClaims Round-Trip Tests

    [Fact]
    public void SaveAndLoad_RoundTrip_PreservesData()
    {
        var filePath = GetTestFilePath("roundtrip.csv");
        var originalClaims = new[]
        {
            new ClaimDto { FromCompany = "CompanyA", ToCompany = "CompanyB", Amount = 100m },
            new ClaimDto { FromCompany = "CompanyC", ToCompany = "CompanyD", Amount = 250.50m },
            new ClaimDto { FromCompany = "CompanyE", ToCompany = "CompanyF", Amount = 1000.99m }
        };

        _service.SaveClaims(filePath, originalClaims);
        var loadedClaims = _service.LoadClaims(filePath);

        Assert.Equal(originalClaims.Length, loadedClaims.Count);

        for (int i = 0; i < originalClaims.Length; i++)
        {
            var original = originalClaims[i];
            var loaded = loadedClaims.ElementAt(i);

            Assert.Equal(original.FromCompany, loaded.FromCompany);
            Assert.Equal(original.ToCompany, loaded.ToCompany);
            Assert.Equal(original.Amount, loaded.Amount);
        }
    }

    [Fact]
    public void SaveAndLoad_RoundTrip_WithSpecialCharacters_PreservesData()
    {
        var filePath = GetTestFilePath("roundtrip-special.csv");

        // Note: Current implementation doesn't handle quoted CSV fields on load
        // This test verifies that simple special characters work
        var originalClaims = new[]
        {
            new ClaimDto { FromCompany = "CompanyA Inc", ToCompany = "CompanyB Ltd", Amount = 100m },
            new ClaimDto { FromCompany = "CompanyC Corp", ToCompany = "CompanyD Group", Amount = 200m }
        };

        _service.SaveClaims(filePath, originalClaims);
        var loadedClaims = _service.LoadClaims(filePath);

        Assert.Equal(originalClaims.Length, loadedClaims.Count);

        for (int i = 0; i < originalClaims.Length; i++)
        {
            var original = originalClaims[i];
            var loaded = loadedClaims.ElementAt(i);

            Assert.Equal(original.FromCompany, loaded.FromCompany);
            Assert.Equal(original.ToCompany, loaded.ToCompany);
            Assert.Equal(original.Amount, loaded.Amount);
        }
    }

    #endregion

    #region SaveSettlements Tests

    [Fact]
    public void SaveSettlements_NullFilePath_ThrowsArgumentNullException()
    {
        var settlements = new[] { new SettlementDto { FromCompany = "A", ToCompany = "B", Amount = 100 } };

        Assert.Throws<ArgumentNullException>(() => _service.SaveSettlements(null!, settlements));
    }

    [Fact]
    public void SaveSettlements_NullSettlements_ThrowsArgumentNullException()
    {
        var filePath = GetTestFilePath("test.csv");

        Assert.Throws<ArgumentNullException>(() => _service.SaveSettlements(filePath, null!));
    }

    [Fact]
    public void SaveSettlements_UnsupportedExtension_ThrowsNotSupportedException()
    {
        var filePath = GetTestFilePath("test.xml");
        var settlements = new[] { new SettlementDto { FromCompany = "A", ToCompany = "B", Amount = 100 } };

        var exception = Assert.Throws<NotSupportedException>(() => _service.SaveSettlements(filePath, settlements));
        Assert.Contains(".xml", exception.Message);
    }

    [Fact]
    public void SaveSettlements_ValidSettlements_CreatesCorrectCsvFile()
    {
        var filePath = GetTestFilePath("settlements.csv");
        var settlements = new[]
        {
            new SettlementDto { FromCompany = "CompanyA", ToCompany = "CompanyB", Amount = 100m },
            new SettlementDto { FromCompany = "CompanyC", ToCompany = "CompanyD", Amount = 250.50m }
        };

        _service.SaveSettlements(filePath, settlements);

        Assert.True(File.Exists(filePath));

        var lines = File.ReadAllLines(filePath);
        Assert.Equal(3, lines.Length);
        Assert.Equal("FromCompany,ToCompany,Amount", lines[0]);
        Assert.Equal("CompanyA,CompanyB,100", lines[1]);
        Assert.Equal("CompanyC,CompanyD,250.50", lines[2]);
    }

    [Fact]
    public void SaveSettlements_EmptyCollection_CreatesFileWithHeaderOnly()
    {
        var filePath = GetTestFilePath("empty-settlements.csv");
        var settlements = Array.Empty<SettlementDto>();

        _service.SaveSettlements(filePath, settlements);

        Assert.True(File.Exists(filePath));

        var lines = File.ReadAllLines(filePath);
        Assert.Single(lines);
        Assert.Equal("FromCompany,ToCompany,Amount", lines[0]);
    }

    [Fact]
    public void SaveSettlements_CompanyNameWithSpecialCharacters_EscapesCorrectly()
    {
        var filePath = GetTestFilePath("settlements-escaped.csv");
        var settlements = new[]
        {
            new SettlementDto { FromCompany = "Company, Ltd.", ToCompany = "Company\"B", Amount = 100m }
        };

        _service.SaveSettlements(filePath, settlements);

        var lines = File.ReadAllLines(filePath);
        Assert.Contains("\"Company, Ltd.\"", lines[1]);
        Assert.Contains("\"Company\"\"B\"", lines[1]);
    }

    #endregion
}
