using System.Linq.Expressions;

namespace Domain.Specifications;

/// <summary>
/// Specification pattern interface for encapsulating business rules
/// that can be used to filter, sort, and include related data
/// </summary>
public interface ISpecification<T>
{
    /// <summary>
    /// Criteria expression for filtering
    /// </summary>
    Expression<Func<T, bool>>? Criteria { get; }

    /// <summary>
    /// List of include expressions for eager loading related entities
    /// </summary>
    List<Expression<Func<T, object>>> Includes { get; }

    /// <summary>
    /// List of string-based includes for complex navigation properties
    /// </summary>
    List<string> IncludeStrings { get; }

    /// <summary>
    /// Expression for ordering
    /// </summary>
    Expression<Func<T, object>>? OrderBy { get; }

    /// <summary>
    /// Expression for descending ordering
    /// </summary>
    Expression<Func<T, object>>? OrderByDescending { get; }

    /// <summary>
    /// Expression for then-by ordering
    /// </summary>
    Expression<Func<T, object>>? ThenBy { get; }

    /// <summary>
    /// Expression for then-by descending ordering
    /// </summary>
    Expression<Func<T, object>>? ThenByDescending { get; }

    /// <summary>
    /// Number of records to take (for pagination)
    /// </summary>
    int? Take { get; }

    /// <summary>
    /// Number of records to skip (for pagination)
    /// </summary>
    int? Skip { get; }

    /// <summary>
    /// Whether to track entities (for read-only scenarios)
    /// </summary>
    bool IsTrackingEnabled { get; }

    /// <summary>
    /// Check if specification is satisfied by an entity
    /// </summary>
    bool IsSatisfiedBy(T entity);
}

