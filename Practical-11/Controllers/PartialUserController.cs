using Practical_11.Services;
using Practical_11.Models;
using System;
using System.Web.Mvc;

namespace Practical.Controllers
{
    public class PartialUserController : Controller
    {
        private readonly IUserService _service;

        public PartialUserController()
        {
            _service = new UserService();
        }

        // Read
        public ActionResult Index()
        {
            return View(_service.GetAll());
        }

        public ActionResult Details(Guid id)
        {
            var user = _service.Get(id);
            if (user == null) return HttpNotFound();

            return View(user);
        }

        // Create
        public ActionResult Create()
        {
            return View(new User());
        }

        [HttpPost]
        public ActionResult Create(User user)
        {
            _service.Create(user);
            return RedirectToAction("Index");
        }

        // Edit
        public ActionResult Edit(Guid id)
        {
            var user = _service.Get(id);
            if (user == null) return HttpNotFound();

            return View(user);
        }

        [HttpPost]
        public ActionResult Edit(User user)
        {
            _service.Update(user);
            return RedirectToAction("Index");
        }

        // Delete
        public ActionResult Delete(Guid id)
        {
            var user = _service.Get(id);
            if (user == null) return HttpNotFound();

            return View(user);
        }

        [HttpPost, ActionName("Delete")]
        public ActionResult DeleteConfirmed(Guid id)
        {
            _service.Delete(id);
            return RedirectToAction("Index");
        }
    }
}