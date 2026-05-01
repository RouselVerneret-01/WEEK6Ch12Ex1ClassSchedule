using ClassSchedule.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClassSchedule.Controllers
{
    public class ClassController : Controller
    {
        private Repository<Class> repository { get; set; }

        public ClassController(ClassScheduleContext ctx)
        {
            repository = new Repository<Class>(ctx);
        }

        public IActionResult Details(int id)
        {
            var classObj = GetClass(id);
            return View(classObj);
        }

        private Class GetClass(int id)
        {
            var options = new QueryOptions<Class>
            {
                Where = c => c.ClassId == id,
                Includes = "Teacher,Day"
            };

            return repository.Get(options);
        }
    }
}