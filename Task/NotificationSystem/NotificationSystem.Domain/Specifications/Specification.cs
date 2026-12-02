using System.Linq.Expressions;

namespace NotificationSystem.Domain.Specifications
{
    public class Specification<T>(Expression<Func<T, bool>> criteria) : ISpecification<T>
    {
        public Expression<Func<T, bool>> Criteria { get; } = criteria
            ?? throw new ArgumentNullException(nameof(criteria));
        public Expression<Func<T, object>>? OrderBy { get; private set; } 
        public Expression<Func<T, object>>? OrderByDescending { get; private set; }
        public Specification<T> AddOrderBy(Expression<Func<T, object>> orderBy)
        {
            OrderBy = orderBy;
            return this;
        }
        public Specification<T> AddOrderByDescending(Expression<Func<T, object>> orderByDescending)
        {
            OrderByDescending = orderByDescending;
            return this;
        }
        public Specification<T> And(ISpecification<T> other) => Combine(other, Expression.AndAlso);
        public Specification<T> Or(ISpecification<T> other) => Combine(other, Expression.OrElse);
        public Specification<T> Not()
        {
            var body = Expression.Not(Criteria.Body);
            return new Specification<T>(Expression.Lambda<Func<T, bool>>(body, Criteria.Parameters));
        }
        private Specification<T> Combine(ISpecification<T> other, Func<Expression, Expression, BinaryExpression> operation)
        {
            ArgumentNullException.ThrowIfNull(other);
            var parameter = Criteria.Parameters[0];
            var visitor = new ParameterReplacer(other.Criteria.Parameters[0], parameter);
            var otherBody = visitor.Visit(other.Criteria.Body)!;
            var body = operation(Criteria.Body, otherBody);
            return new Specification<T>(Expression.Lambda<Func<T, bool>>(body, parameter));
        }
    }
}
