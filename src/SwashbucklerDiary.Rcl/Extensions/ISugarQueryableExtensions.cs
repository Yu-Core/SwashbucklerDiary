using SqlSugar;
using SwashbucklerDiary.Rcl.Models;

namespace SwashbucklerDiary.Rcl.Extensions
{
    public static class ISugarQueryableExtensions
    {
        public static async Task<List<T>> ToVirtualizeListAsync<T>(this ISugarQueryable<T> queryable, int startIndex, int count, RefAsync<int> totalItemCount)
        {
            var list = await queryable.Clone().Skip(startIndex).Take(count).ToListAsync();
            var countQueryable = queryable.Clone();
            countQueryable.QueryBuilder.Includes = null;
            totalItemCount.Value = await countQueryable.CountAsync();
            return list;
        }

        public static Task<List<T>> ToVirtualizeListAsync<T>(this ISugarQueryable<T> queryable, int startIndex, int count, RefAsync<int> totalItemCount, CancellationToken token)
        {
            queryable.Context.Ado.CancellationToken = token;
            return queryable.ToVirtualizeListAsync(startIndex, count, totalItemCount);
        }

        public static async Task<List<T>> ToVirtualizeListAsync<T>(this ISugarQueryable<T> queryable, VirtualizeQueryParameters parameters)
        {
            RefAsync<int> totalItemCount = 0;
            var list = await queryable.ToVirtualizeListAsync(parameters.StartIndex, parameters.Count, totalItemCount);
            parameters.TotalItemCount = totalItemCount;
            return list;
        }

        public static Task<List<T>> ToVirtualizeListAsync<T>(this ISugarQueryable<T> queryable, VirtualizeQueryParameters parameters, CancellationToken token)
        {
            queryable.Context.Ado.CancellationToken = token;
            return queryable.ToVirtualizeListAsync(parameters);
        }

        public static ISugarQueryable<T> OrderBy<T>(this ISugarQueryable<T> queryable, List<SortOption<T>> sortOptions)
        {
            foreach (var sortOption in sortOptions)
            {
                queryable = queryable.OrderByIF(sortOption.OrderByExpression != null, sortOption.OrderByExpression, sortOption.IsDescending ? OrderByType.Desc : OrderByType.Asc);
            }

            return queryable;
        }

        public static ISugarQueryable<T> OrderByIF<T>(this ISugarQueryable<T> queryable, bool isOrderBy, List<SortOption<T>> sortOptions)
        {
            if (!isOrderBy) return queryable;

            return queryable.OrderBy(sortOptions);
        }
    }
}
