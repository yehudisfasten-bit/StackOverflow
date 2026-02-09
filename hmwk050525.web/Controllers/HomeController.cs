using System.Diagnostics;
using hmwk050525.data;
using hmwk050525.web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace hmwk050525.web.Controllers
{
    public class HomeController : Controller
    {
        private string _connectionString;
        public HomeController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ConStr");
        }
        public IActionResult Index()
        {
            var repo = new SORepo(_connectionString);
            var vm = new IndexViewModel();
            vm.Questions = repo.AllQuestions();
            return View(vm);
        }
        [Authorize]
        public IActionResult AskQuestion()
        {
            return View();
        }
        [Authorize]
        [HttpPost]
        public IActionResult AskQuestion(string title, string text, List<string> tags)
        {
            var repo = new SORepo(_connectionString);
            Person p = repo.GetByEmail(User.Identity.Name);
            var q = new Question();
            q.Title = title;
            q.Text = text;
            q.DatePosted = DateTime.Now;
            q.PersonId = p.Id;
            repo.AddQuestion(q, tags);
            return Redirect("/home/index");
        }
        public IActionResult ViewQuestion(int id)
        {
            var repo = new SORepo(_connectionString);
            var vm = new QuestionViewModel();
            vm.Question = repo.GetQuestion(id);
            return View(vm);
        }

        [Authorize]
        [HttpPost]
        public IActionResult AddAnswer(Answer answer)
        {
            var repo = new SORepo(_connectionString);
            Person p = repo.GetByEmail(User.Identity.Name);
            var a = new Answer();
            a.QuestionId = answer.QuestionId;
            a.Text = answer.Text;
            a.PersonId = p.Id;
            a.DatePosted = DateTime.Now;
            repo.AddAnAnswer(a);
            return Redirect($"/home/ViewQuestion?id={answer.QuestionId}");
        }
    }
}
