namespace SearchApi.Models;

public class SearchResponse
{
    public string Query { get; set; } = string.Empty;
    public int TotalResults { get; set; }
    public List<SearchHit> Hits { get; set; } = new();
    public long ElapsedMs { get; set; }
}

public class SearchHit
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public double Score { get; set; }
}

public class SuggestResponse
{
    public string Query { get; set; } = string.Empty;
    public List<string> Suggestions { get; set; } = new();
}
