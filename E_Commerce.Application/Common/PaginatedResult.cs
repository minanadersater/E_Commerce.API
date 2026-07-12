using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Common
{
    public class PaginatedResult<TEntity>
    {
        public PaginatedResult(IReadOnlyList<TEntity> data, int pageSize, int pageIndex, int count)
        {
            this.Data = data;
            this.pageSize = pageSize;
            this.PageIndex = pageIndex;
            this.Count = count;
        }

        public IReadOnlyList<TEntity> Data { get; set; } = [];
        
        public int pageSize { get; set; }
        public int PageIndex { get; set; }
        public int Count { get; set; }
    }
}
