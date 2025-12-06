using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;
using DebtNetting.Application.DTO;
using DebtNetting.Application.Infrastructure;

namespace DebtNetting.Infrastructure.FileIO;

internal sealed class CsvClaimsFileService : IClaimsFileService, ISettlementsFileService
{
    private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;
    private static readonly JsonSerializerOptions ClaimsJsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };
    private static readonly JsonSerializerOptions SettlementsJsonOptions = new()
    {
        WriteIndented = true
    };

    public IReadOnlyCollection<ClaimDto> LoadClaims(string filePath)
    {
        ArgumentNullException.ThrowIfNull(filePath);

        var extension = Path.GetExtension(filePath).ToLowerInvariant();

        return extension switch
        {
            ".csv" => LoadClaimsFromCsv(filePath),
            ".json" => LoadClaimsFromJson(filePath),
            _ => throw new NotSupportedException($"File extension '{extension}' is not supported.")
        };
    }

    public void SaveClaims(string filePath, IReadOnlyCollection<ClaimDto> claims)
    {
        ArgumentNullException.ThrowIfNull(filePath);
        ArgumentNullException.ThrowIfNull(claims);

        var extension = Path.GetExtension(filePath).ToLowerInvariant();

        switch (extension)
        {
            case ".csv":
                SaveClaimsToCsv(filePath, claims);
                break;
            case ".json":
                SaveClaimsToJson(filePath, claims);
                break;
            default:
                throw new NotSupportedException($"File extension '{extension}' is not supported.");
        }
    }

    public void SaveSettlements(string filePath, IReadOnlyCollection<SettlementDto> settlements)
    {
        ArgumentNullException.ThrowIfNull(filePath);
        ArgumentNullException.ThrowIfNull(settlements);

        var extension = Path.GetExtension(filePath).ToLowerInvariant();

        switch (extension)
        {
            case ".csv":
                SaveSettlementsToCsv(filePath, settlements);
                break;
            case ".json":
                SaveSettlementsToJson(filePath, settlements);
                break;
            default:
                throw new NotSupportedException($"File extension '{extension}' is not supported.");
        }
    }

    private static IReadOnlyCollection<ClaimDto> LoadClaimsFromCsv(string filePath)
    {
        var lines = File.ReadAllLines(filePath);
        var result = new List<ClaimDto>();

        foreach (var rawLine in lines)
        {
            var line = rawLine.Trim();
            if (string.IsNullOrWhiteSpace(line))
                continue;

            if (line.StartsWith("FromCompany", StringComparison.OrdinalIgnoreCase))
                continue;

            var parts = line.Split([',', ';'], StringSplitOptions.None);
            if (parts.Length < 3)
                continue;

            var from = parts[0].Trim();
            var to = parts[1].Trim();
            if (!decimal.TryParse(parts[2].Trim(), NumberStyles.Number, Culture, out var amount))
                continue;

            if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to) || amount <= 0)
                continue;

            result.Add(new ClaimDto
            {
                FromCompany = from,
                ToCompany = to,
                Amount = amount
            });
        }

        return result;
    }

    private static void SaveClaimsToCsv(string filePath, IReadOnlyCollection<ClaimDto> claims)
    {
        using var writer = new StreamWriter(filePath);

        writer.WriteLine("FromCompany,ToCompany,Amount");

        foreach (var c in claims)
        {
            var line = string.Join(",",
                EscapeCsv(c.FromCompany),
                EscapeCsv(c.ToCompany),
                c.Amount.ToString(Culture));
            writer.WriteLine(line);
        }
    }

    private static void SaveSettlementsToCsv(string filePath, IReadOnlyCollection<SettlementDto> settlements)
    {
        using var writer = new StreamWriter(filePath);

        writer.WriteLine("FromCompany,ToCompany,Amount");

        foreach (var s in settlements)
        {
            var line = string.Join(",",
                EscapeCsv(s.FromCompany),
                EscapeCsv(s.ToCompany),
                s.Amount.ToString(Culture));
            writer.WriteLine(line);
        }
    }

    private static string EscapeCsv(string value)
    {
        if (value is null)
            return string.Empty;

        var needsQuotes = value.Contains(',') || value.Contains('"') || value.Contains(';');
        if (!needsQuotes)
            return value;

        var escaped = value.Replace("\"", "\"\"");
        return $"\"{escaped}\"";
    }

    private static IReadOnlyCollection<ClaimDto> LoadClaimsFromJson(string filePath)
    {
        var json = File.ReadAllText(filePath);

        var claims = JsonSerializer.Deserialize<List<ClaimDto>>(json, ClaimsJsonOptions);
        return claims ?? new List<ClaimDto>();
    }

    private static void SaveClaimsToJson(string filePath, IReadOnlyCollection<ClaimDto> claims)
    {
        var json = JsonSerializer.Serialize(claims, SettlementsJsonOptions);
        File.WriteAllText(filePath, json);
    }

    private static void SaveSettlementsToJson(string filePath, IReadOnlyCollection<SettlementDto> settlements)
    {
        var json = JsonSerializer.Serialize(settlements, SettlementsJsonOptions);
        File.WriteAllText(filePath, json);
    }
}
