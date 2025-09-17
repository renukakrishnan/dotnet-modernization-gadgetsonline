
using System.Threading.Tasks;
using GadgetsOnline.Models;
using GadgetsOnline.Services;
using Microsoft.AspNetCore.Mvc;

namespace GadgetsOnline.ViewComponents
{
    public class CategoryMenuViewComponent : ViewComponent
    {
        private readonly Inventory _inventory;

        public CategoryMenuViewComponent()
        {
            _inventory = new Inventory();
        }

        public IViewComponentResult Invoke()
        {
            var categories = _inventory.GetAllCategories();
            return View(categories);
        }
    }
}