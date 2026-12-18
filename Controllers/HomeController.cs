using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Mvc.Models;

namespace Mvc.Controllers;

public class HomeController : Controller
{
    private static readonly List<TaskItem> Tasks =
    [
        new TaskItem { Id = 1, Title = "პროექტის გაცნობა" },
        new TaskItem { Id = 2, Title = "პირველი საქმის დამატება", IsCompleted = true }
    ];

    public IActionResult Index()
    {
        return View(Tasks);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Add(string title)
    {
        if (!string.IsNullOrWhiteSpace(title) && title.Length <= 100)
        {
            Tasks.Add(new TaskItem
            {
                Id = Tasks.Count == 0 ? 1 : Tasks.Max(task => task.Id) + 1,
                Title = title.Trim()
            });
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Toggle(int id)
    {
        var task = Tasks.FirstOrDefault(task => task.Id == id);
        if (task is not null)
        {
            task.IsCompleted = !task.IsCompleted;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(int id)
    {
        var task = Tasks.FirstOrDefault(task => task.Id == id);
        if (task is not null)
        {
            Tasks.Remove(task);
        }

        return RedirectToAction(nameof(Index));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
