using System.Web.Mvc;
using System.Linq;
using Acme.OrdersWeb.Models;

namespace Acme.OrdersWeb.Controllers
{
    public class OrdersController : Controller
    {
        private readonly OrdersContext _db = new OrdersContext();

        public ActionResult Index()
        {
            var orders = _db.Orders.ToList();
            return View(orders);
        }
    }
}
