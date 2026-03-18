using Microsoft.AspNetCore.Mvc;
using Services.Implementations;
using Services.Interfaces;
using NguyenSinhNhatMVC.ViewModels;

namespace NguyenSinhNhatMVC.Controllers
{
    public class ReportController : BaseController
    {
        private readonly INewsArticleService _newsArticleService;

        public ReportController(INewsArticleService newsArticleService)
        {
            _newsArticleService = newsArticleService;
        }

        // GET: Report/Index
        [HttpGet]
        public IActionResult Index()
        {
            if (!IsLoggedIn)
            {
                return RedirectToLogin();
            }

            if (!IsAdmin)
            {
                return RedirectToUnauthorized();
            }

            var model = new ReportViewModel
            {
                StartDate = DateTime.Now.AddMonths(-1).Date,
                EndDate = DateTime.Now.Date
            };

            model.Statistics = _newsArticleService.GetNewsStatisticsByDateRange(model.StartDate, model.EndDate);

            return View(model);
        }

        // POST: Report/Generate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Generate(ReportViewModel model)
        {
            if (!IsLoggedIn)
            {
                return RedirectToLogin();
            }

            if (!IsAdmin)
            {
                return RedirectToUnauthorized();
            }

            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            if (model.StartDate > model.EndDate)
            {
                ModelState.AddModelError("", "Start date must be before end date.");
                return View("Index", model);
            }

            try
            {
                var statistics = _newsArticleService.GetNewsStatisticsByDateRange(model.StartDate, model.EndDate);
                model.Statistics = statistics;

                return View("Index", model);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred: " + ex.Message);
                return View("Index", model);
            }
        }
    }
}