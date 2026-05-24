namespace btvn5.Models.ViewModels;

public sealed class HomeIndexVm
{
    public required IReadOnlyList<btvn5.Models.Category> Categories { get; init; }
    public required IReadOnlyDictionary<int, int> CategoryCounts { get; init; }
    public int? SelectedCategoryId { get; init; }
    public required IReadOnlyList<btvn5.Models.Book> Books { get; init; }
}

