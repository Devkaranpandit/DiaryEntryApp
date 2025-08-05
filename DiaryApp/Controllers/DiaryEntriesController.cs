using DiaryApp.Data;
using DiaryApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace DiaryApp.Controllers
{
    public class DiaryEntriesController : Controller
    {
        private readonly DiaryDbContext _db;

        public DiaryEntriesController(DiaryDbContext db)
        {
               _db = db;
        }
        public IActionResult Index()
        {
            List<Diary> DiaryEntryList = _db.diaryEntries.ToList();
            return View(DiaryEntryList);
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Diary obj)
        {
            _db.diaryEntries.Add(obj);
            _db.SaveChanges();
            return RedirectToAction("Index", "DiaryEntries");
        }

        [HttpGet]
        public IActionResult Edit(int? id)
        {
            Diary diaryEntry = _db.diaryEntries.Find(id); 
            return View(diaryEntry);
        }

        [HttpPost]

        public IActionResult Edit(Diary obj)
        {
            _db.diaryEntries.Update(obj);
            _db.SaveChanges();
            return RedirectToAction("Index", "DiaryEntries");
        }

        [HttpGet]
        public IActionResult Delete(int? id)
        {
            Diary diaryEntry = _db.diaryEntries.Find(id);
            return View(diaryEntry);
        }

        [HttpPost]

        public IActionResult Delete(Diary obj)
        {
            _db.diaryEntries.Remove(obj);
            _db.SaveChanges();
            return RedirectToAction("Index", "DiaryEntries");
        }
    }
}
