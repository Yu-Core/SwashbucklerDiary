using System.Linq.Expressions;

namespace SwashbucklerDiary.Rcl.Models
{
    public class SortOption<T>
    {
        public SortOption(Expression<Func<T, object>>? orderByExpression = null, bool isDescending = false)
        {
            OrderByExpression = orderByExpression;
            IsDescending = isDescending;
        }

        public Expression<Func<T, object>>? OrderByExpression { get; set; }
        public bool IsDescending { get; set; }
    }
}
