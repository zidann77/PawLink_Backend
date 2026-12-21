namespace PawLink.Domain.Common;

/// <summary>
/// Base type for domain entities.
/// The identifier type is generic because the existing database uses both
/// integer identity keys (int/bigint) and a natural fixed-length code (char(3)).
/// </summary>
/// <typeparam name="TId">The entity identifier type.</typeparam>
public abstract class BaseEntity<TId>
    where TId : notnull
{
    /// <summary>
    /// The entity identifier. It is mapped to the existing primary key column
    /// of each table (for example CountryID, CityID, AreaID, LookupID, CurrencyCode).
    /// </summary>
    public TId Id { get; private set; } = default!;
}
