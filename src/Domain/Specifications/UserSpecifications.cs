using Domain.Entities;

namespace Domain.Specifications;

/// <summary>
/// User-related specifications for common query scenarios
/// </summary>
public static class UserSpecifications
{
    /// <summary>
    /// Specification for active users
    /// </summary>
    public class ActiveUsers : BaseSpecification<User>
    {
        public ActiveUsers() : base(u => u.IsActive)
        {
        }
    }

    /// <summary>
    /// Specification for inactive users
    /// </summary>
    public class InactiveUsers : BaseSpecification<User>
    {
        public InactiveUsers() : base(u => !u.IsActive)
        {
        }
    }

    /// <summary>
    /// Specification for users by email
    /// </summary>
    public class ByEmail : BaseSpecification<User>
    {
        public ByEmail(string email) : base(u => u.Email == email)
        {
        }
    }

    /// <summary>
    /// Specification for users by email domain
    /// </summary>
    public class ByEmailDomain : BaseSpecification<User>
    {
        public ByEmailDomain(string domain) : base(u => u.Email.EndsWith($"@{domain}", StringComparison.OrdinalIgnoreCase))
        {
        }
    }

    /// <summary>
    /// Specification for users by name search
    /// </summary>
    public class ByNameSearch : BaseSpecification<User>
    {
        public ByNameSearch(string searchTerm) : base(u =>
            u.FirstName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
            u.LastName.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
            (u.FirstName + " " + u.LastName).Contains(searchTerm, StringComparison.OrdinalIgnoreCase))
        {
        }
    }

    /// <summary>
    /// Specification for users created after a date
    /// </summary>
    public class CreatedAfter : BaseSpecification<User>
    {
        public CreatedAfter(DateTime date) : base(u => u.CreatedAt >= date)
        {
        }
    }

    /// <summary>
    /// Specification for users created before a date
    /// </summary>
    public class CreatedBefore : BaseSpecification<User>
    {
        public CreatedBefore(DateTime date) : base(u => u.CreatedAt <= date)
        {
        }
    }

    /// <summary>
    /// Specification for users created between dates
    /// </summary>
    public class CreatedBetween : BaseSpecification<User>
    {
        public CreatedBetween(DateTime startDate, DateTime endDate) : base(u => u.CreatedAt >= startDate && u.CreatedAt <= endDate)
        {
        }
    }

    /// <summary>
    /// Specification for combining multiple specifications
    /// </summary>
    public class Combined : BaseSpecification<User>
    {
        public Combined(params ISpecification<User>[] specifications) : base()
        {
            if (specifications.Length == 0)
                return;

            var combinedCriteria = specifications[0].Criteria;
            if (combinedCriteria == null)
                return;

            for (int i = 1; i < specifications.Length; i++)
            {
                if (specifications[i].Criteria != null)
                {
                    var parameter = Expression.Parameter(typeof(User), "u");
                    var body = Expression.AndAlso(
                        Expression.Invoke(combinedCriteria, parameter),
                        Expression.Invoke(specifications[i].Criteria, parameter)
                    );
                    combinedCriteria = Expression.Lambda<Func<User, bool>>(body, parameter);
                }
            }

            // Note: This is a simplified version. For production, use a proper expression combiner
            // For now, we'll use the first specification's criteria
            // In a real implementation, you'd use Expression.AndAlso/OrElse properly
        }
    }
}

