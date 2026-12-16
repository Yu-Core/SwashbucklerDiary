using SqlSugar;
using SwashbucklerDiary.Rcl.Extensions;
using SwashbucklerDiary.Rcl.Models;
using SwashbucklerDiary.Rcl.Services;
using SwashbucklerDiary.Shared;
using System.Linq.Expressions;

namespace SwashbucklerDiary.Rcl.Repository
{
#pragma warning disable CS0472 // 由于此类型的值永不等于 "null"，该表达式的结果始终相同
    public class TagRepository : BaseRepository<TagModel>, ITagRepository
    {
        public TagRepository(ISqlSugarClient context,
            ISettingService settingService) : base(context, settingService)
        {
        }

        public override Task<List<TagModel>> GetListAsync()
        {
            return Context.Queryable<TagModel>()
                .OrderByDescending(it => it.CreateTime)
                .ToListAsync();
        }

        public override Task<List<TagModel>> GetListAsync(Expression<Func<TagModel, bool>> expression)
        {
            return Context.Queryable<TagModel>()
                .Where(expression)
                .OrderByDescending(it => it.CreateTime)
                .ToListAsync();
        }

        public override Task<bool> DeleteAsync(TagModel tag)
        {
            return Context.DeleteNav(tag)
                .Include(it => it.Diaries, new DeleteNavOptions()
                {
                    ManyToManyIsDeleteA = true
                })
                .ExecuteCommandAsync();
        }

        public Task<TagModel> GetByIdIncludesAsync(Guid id)
        {
            Expression<Func<TagModel, List<DiaryModel>>> expression =
                t => t.Diaries!
                .Where(d => d.Template == null || d.Template == false)
                .OrderByDescending(d => d.CreateTime)
                .ToList();
            return Context.Queryable<TagModel>()
                .Includes(expression, d => d.Tags)
                .Includes(expression, d => d.Resources)
                .InSingleAsync(id);
        }

        public override Task<List<TagModel>> GetVirtualizeListAsync(VirtualizeQueryParameters parameters, List<SortOption<TagModel>> sortOptions, Expression<Func<TagModel, bool>>? expression)
        {
            return Context.Queryable<TagModel>()
                .Includes(it => it.Diaries)
                .WhereIF(expression != null, expression)
                .OrderBy(sortOptions)
                .ToVirtualizeListAsync(parameters);
        }
    }
}
