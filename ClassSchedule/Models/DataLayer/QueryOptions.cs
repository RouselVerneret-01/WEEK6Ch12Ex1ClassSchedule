using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace ClassSchedule.Models
{
    public class QueryOptions<T>
    {
        // Filtering
        public Expression<Func<T, bool>> Where { get; set; }

        // Sorting (SAFE EF CORE STYLE)
        public Expression<Func<T, object>> OrderBy { get; set; }
        public Expression<Func<T, object>> ThenOrderBy { get; set; }

        // Includes
        public string Includes { get; set; }

        // Helpers
        public bool HasWhere => Where != null;
        public bool HasOrderBy => OrderBy != null;
        public bool HasThenOrderBy => ThenOrderBy != null;
        public bool HasIncludes => !string.IsNullOrEmpty(Includes);

        public List<string> GetIncludes()
        {
            return Includes?.Split(',').ToList() ?? new List<string>();
        }
    }
}