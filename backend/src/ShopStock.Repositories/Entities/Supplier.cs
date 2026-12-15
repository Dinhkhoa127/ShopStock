namespace ShopStock.Repositories.Entities;

/// <summary>Table <c>suppliers</c> (database/data-dictionary.md §3).</summary>
public class Supplier : BaseEntity
{
    public string Name { get; set; } = string.Empty;

    public string? ContactName { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? Note { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}
