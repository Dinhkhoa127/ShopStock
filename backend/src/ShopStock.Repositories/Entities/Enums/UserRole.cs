namespace ShopStock.Repositories.Entities.Enums;

/// <summary>Each user has exactly one role (FR-AUTH-03). Stored as owner, warehouse, sales.</summary>
public enum UserRole
{
    Owner,
    Warehouse,
    Sales,
}
