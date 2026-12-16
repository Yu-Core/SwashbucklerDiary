using SqlSugar;
using SwashbucklerDiary.Rcl.Models;
using System.Linq.Expressions;

namespace SwashbucklerDiary.Rcl.Repository
{
    //此处偷懒了，请勿学习，接口方法应自行定义
    public interface IBaseRepository<T> : ISimpleClient<T> where T : class, new()
    {
        Task<bool> DeleteAsync();

        Task<int> CountAsync();

        Task<bool> UpdateAsync(T entity, Expression<Func<T, object>> columns);

        Task<bool> UpdateAsync(List<T> updateObjs, Expression<Func<T, object>> columns);

        Task<List<T>> GetListAsync(Expression<Func<T, bool>>? expression, List<SortOption<T>>? sortOptions);

        Task<List<T>> GetVirtualizeListAsync(VirtualizeQueryParameters parameters, SortOption<T> sortOption, Expression<Func<T, bool>>? expression);

        Task<List<T>> GetVirtualizeListAsync(VirtualizeQueryParameters parameters, List<SortOption<T>> sortOptions, Expression<Func<T, bool>>? expression);
    }
}
