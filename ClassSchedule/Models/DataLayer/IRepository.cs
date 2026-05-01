using System.Collections.Generic;

namespace ClassSchedule.Models
{
    public interface IRepository<T> where T : class
    {
        IEnumerable<T> List(QueryOptions<T> options);

        // Step 31
        T Get(QueryOptions<T> options);
    }
}