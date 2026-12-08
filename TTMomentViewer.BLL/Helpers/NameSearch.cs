namespace TTMomentViewer.BLL.Helpers;

public static class NameSearch
{
    public static IReadOnlyList<T> Filter<T>(IReadOnlyList<T> items, Func<T, string> getName, string? query)
    {
        if (string.IsNullOrWhiteSpace(query)) return items;

        var term = query.Trim();
        return items.Where(item => Matches(getName(item), term)).ToList();
    }

    private static bool Matches(string name, string term) =>
        name.Contains(term, StringComparison.OrdinalIgnoreCase);
}
