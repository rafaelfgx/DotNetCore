using System.Linq.Expressions;

namespace DotNetCore.Extensions;

public static class QueryableExtensions
{
    extension<T>(IQueryable<T> queryable)
    {
        public IQueryable<T> Filter(string property, object value) => queryable.Filter(property, string.Empty, value);

        public IQueryable<T> Filter(string property, string comparison, object value)
        {
            if (string.IsNullOrWhiteSpace(property) || value is null || string.IsNullOrWhiteSpace(value.ToString())) return queryable;

            var parameter = Expression.Parameter(typeof(T));

            var left = Create(property, parameter);

            try
            {
                value = Change(value, Nullable.GetUnderlyingType(left.Type) ?? left.Type);
            }
            catch
            {
                return Enumerable.Empty<T>().AsQueryable();
            }

            var right = Expression.Constant(value, left.Type);

            var body = Create(left, comparison, right);

            var expression = Expression.Lambda<Func<T, bool>>(body, parameter);

            return queryable.Where(expression);
        }

        public IQueryable<T> Order(string property, bool ascending)
        {
            if (queryable is null || string.IsNullOrWhiteSpace(property)) return queryable;

            var parameter = Expression.Parameter(typeof(T));

            var body = Create(property, parameter);

            var expression = Expression.Lambda(body, parameter);

            var method = ascending ? nameof(Queryable.OrderBy) : nameof(Queryable.OrderByDescending);

            return queryable.Provider.CreateQuery<T>(Expression.Call(typeof(Queryable), method, [typeof(T), body.Type], queryable.Expression, Expression.Quote(expression)));
        }

        public IQueryable<T> Page(int index, int size) => queryable is null || index <= 0 || size <= 0 ? queryable : queryable.Skip((index - 1) * size).Take(size);
    }

    private static object Change(object value, Type type)
    {
        if (!type.IsEnum) return Convert.ChangeType(value, type);

        var stringValue = value.ToString();

        return stringValue is null ? null : Enum.Parse(type, stringValue);
    }

    private static Expression Create(string property, Expression parameter) => property.Split('.').Aggregate(parameter, Expression.Property);

    private static Expression Create(Expression left, string comparison, Expression right)
    {
        if (string.IsNullOrWhiteSpace(comparison) && left.Type == typeof(string))
        {
            return Expression.Call(left, nameof(string.Contains), Type.EmptyTypes, right);
        }

        var type = comparison switch
        {
            "<" => ExpressionType.LessThan,
            "<=" => ExpressionType.LessThanOrEqual,
            ">" => ExpressionType.GreaterThan,
            ">=" => ExpressionType.GreaterThanOrEqual,
            "!=" => ExpressionType.NotEqual,
            _ => ExpressionType.Equal
        };

        return Expression.MakeBinary(type, left, right);
    }
}
