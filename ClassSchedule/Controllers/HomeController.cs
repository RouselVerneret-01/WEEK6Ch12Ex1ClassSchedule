using ClassSchedule.Models;
using Microsoft.AspNetCore.Mvc;

namespace ClassSchedule.Controllers
{
    public class HomeController : Controller
    {
        private Repository<Class> classes { get; set; }
        private Repository<Day> days { get; set; }

        public HomeController(ClassScheduleContext ctx)
        {
            classes = new Repository<Class>(ctx);
            days = new Repository<Day>(ctx);
        }

        public ViewResult Index(int id)
        {
            var dayOptions = new QueryOptions<Day>
            {
                OrderBy = d => d.DayId
            };

            var classOptions = new QueryOptions<Class>
            {
                Includes = "Teacher,Day",
                OrderBy = c => c.DayId,
                ThenOrderBy = c => c.MilitaryTime
            };

            if (id != 0)
                classOptions.Where = c => c.DayId == id;

            ViewBag.Id = id;
            ViewBag.Days = days.List(dayOptions);

            return View(classes.List(classOptions));
        }
    }
}