using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
namespace shopthethao.Models
{
    public class PagedResult<T>
    {
        public IEnumerable<T> Items { get; set; } = Enumerable.Empty<T>();
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 12;
        public int TotalItems { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalItems / PageSize);

        // Helper for pager UI
        public int StartPage
        {
            get
            {
                var start = Page - 2;
                if (start < 1) start = 1;
                return start;
            }
        }
        public int EndPage
        {
            get
            {
                var end = Page + 2;
                if (end > TotalPages) end = TotalPages;
                return end;
            }
        }
    }
}
