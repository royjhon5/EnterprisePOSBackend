using EnterprisePOS.API.Models;
using Microsoft.EntityFrameworkCore;

namespace EnterprisePOS.API.Helpers
{
    public class PageResult<T>
    {
        public ExtendedPageDetails ExtendedPageDetails { set; get; }
        public List<T> DataResult { get; set; }

        public PageResult(List<T> items, int count, int pageNumber, int pageSize)
        {
            ExtendedPageDetails = new ExtendedPageDetails();
            ExtendedPageDetails.TotalCount = count;
            ExtendedPageDetails.PageSize = pageSize;
            ExtendedPageDetails.CurrentPage = pageNumber;
            ExtendedPageDetails.TotalPages = (int)Math.Ceiling(count / (double)pageSize);
            ExtendedPageDetails.HasPrevious = ExtendedPageDetails.CurrentPage > 1;
            ExtendedPageDetails.HasNext = ExtendedPageDetails.CurrentPage < ExtendedPageDetails.TotalPages;

            DataResult = new List<T>();
            DataResult.AddRange(items);
        }
        public static async Task<PageResult<T>> ToPagedListAsync(IQueryable<T> source, int pageNumber, int pageSize)
        {
            var count = await source.CountAsync();
            var items = source.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();
            return new PageResult<T>(items.Result, count, pageNumber, pageSize);
        }

        public static async Task<PageResult<T>> EnumerableListToPagedListAsync(IEnumerable<T> source, int pageNumber, int pageSize)
        {
            var count = source.Count();
            var items = await Task.Run(() => source.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList());
            return new PageResult<T>(items, count, pageNumber, pageSize);
        }
    }
}
