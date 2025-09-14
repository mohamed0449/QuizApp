using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using QuizApp.Data;
using QuizApp.Models.ViewModel;

namespace QuizApp.Controllers
{
    public class QuizController : Controller
    {
        private readonly AppDbContext dbContext;
        public QuizController(AppDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var questions = dbContext.Questions.Include(x => x.Options)
                .Select(x => new QuestionItem()
                {
                    Id = x.Id,
                    Text = x.Text,
                    Options = x.Options.Select(o => new SelectListItem
                    {
                        Value = o.Id.ToString(),
                        Text = o.Text
                    }).ToList()
                })
                .ToList();

            return View(new QuizViewModel() { Questions = questions });
        }
        [HttpPost]
        public IActionResult Submit(List<Guid> userAnswers)
        {
            var questions = dbContext.Questions.ToList();
            var score = 0;
            var Totalscored = questions.Count;

            for (int i = 0; i < userAnswers.Count; i++)
            {
               if( questions[i].CorrectOption == userAnswers[i])
               {
                    score++;
               }
              
            }
            ViewBag.Score = score;
            ViewBag.Totalscored = Totalscored;

            return View("Results");
        }
    }
}
