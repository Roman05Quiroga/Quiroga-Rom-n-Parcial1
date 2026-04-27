using WebApplication1.Models;
using WebApplication1.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication1.Controllers
{
    public class ProductoController : Controller
    {
        // GET: ProductoController

        AppDbContext context = new AppDbContext();
        public ActionResult Index()
        {
            var favoritos = context.producto.
                Where(f => f.favorito == true)
                .ToList();

            ViewBag.Favoritos = context.producto.Where(f => f.favorito == true).Count();
            ViewBag.PRODUCTOS = context.producto.ToList().Count();

            return View(favoritos);
        }

        // GET: ProductoController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: ProductoController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ProductoController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Producto producto)
        {
            context.producto.Add(producto);
            context.SaveChanges();
            return RedirectToAction("Lista");
        }

        // GET: ProductoController/Edit/5
        public ActionResult Edit(int id)
        {
            var resultado = context.producto.Find(id);
            return View(resultado);
        }

        // POST: ProductoController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Producto producto)
        {
            context.producto.Update(producto);
            context.SaveChanges();

            return RedirectToAction("Lista");
        }

  
        public ActionResult Delete(Producto producto)
        {
            context.producto.Remove(producto);
            context.SaveChanges();
            return RedirectToAction("Lista");
        }

        public ActionResult Lista()
        {
            ViewBag.Favoritos = context.producto.Where(f => f.favorito == true).Count();
            ViewBag.PRODUCTOS = context.producto.ToList().Count();
            var lista = context.producto.ToList();
            return View(lista);
        }
    }
}
