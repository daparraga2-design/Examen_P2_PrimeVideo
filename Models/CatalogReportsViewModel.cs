namespace PrimeVideo.Models;

public class CatalogReportsViewModel
{
    public IReadOnlyList<ContentTypeReportRow> ContentByType { get; init; } = [];

    public IReadOnlyList<ReleaseYearReportRow> TopReleaseYears { get; init; } = [];
}

public class ContentTypeReportRow
{
    public string ContentType { get; init; } = string.Empty;

    public int Count { get; init; }
}

public class ReleaseYearReportRow
{
    public short ReleaseYear { get; init; }

    public int Count { get; init; }
}
