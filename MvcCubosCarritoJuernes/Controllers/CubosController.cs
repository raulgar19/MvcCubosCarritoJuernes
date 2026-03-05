using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using MvcCoreSessionEmpleados.Extensions;
using MvcCubosCarritoJuernes.Helpers;
using MvcCubosCarritoJuernes.Models;
using MvcCubosCarritoJuernes.Repositories;

namespace MvcCubosCarritoJuernes.Controllers
{
    public class CubosController : Controller
    {
        private RepositoryCubos repo;
        private HelperPathProvider helper;
        private IMemoryCache memoryCache;

        public CubosController(RepositoryCubos repo, HelperPathProvider helper, IMemoryCache memoryCache)
        {
            this.repo = repo;
            this.helper = helper;
            this.memoryCache = memoryCache;
        }

        public async Task<IActionResult> Index()
        {
            List<Cubo> cubos = await this.repo.GetCubosAsync();

            return View(cubos);
        }

        public async Task<IActionResult> Detalles(int id)
        {
            Cubo cubo = await this.repo.FindCuboAsync(id);

            return View(cubo);
        }

        public async Task<IActionResult> Create()
        {

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Cubo cubo, IFormFile imagen)
        {
            string fileName = "";

            if (imagen != null)
            {
                fileName = imagen.FileName;
                string path = this.helper.MapPath(fileName, Folders.Images);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await imagen.CopyToAsync(stream);
                }
            }

            await this.repo.AddCuboAsync(cubo.Nombre, cubo.Modelo, cubo.Marca, fileName, cubo.Precio);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            Cubo cubo = await this.repo.FindCuboAsync(id);
            return View(cubo);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(Cubo cubo, IFormFile imagen)
        {
            string fileName = cubo.Imagen;

            if (imagen != null)
            {
                fileName = imagen.FileName;
                string path = this.helper.MapPath(fileName, Folders.Images);

                using (var stream = new FileStream(path, FileMode.Create))
                {
                    await imagen.CopyToAsync(stream);
                }
            }

            await this.repo.UpdateCuboAsync(cubo.IdCubo, cubo.Nombre, cubo.Modelo, cubo.Marca, fileName, cubo.Precio);

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Carrito()
        {
            List<int> idsCubos = HttpContext.Session.GetObject<List<int>>("IDSCUBOS");

            if (idsCubos == null)
            {
                return View();
            }
            else
            {
                if (idsCubos.Count == 0)
                {
                    HttpContext.Session.Remove("IDSCUBOS");

                    return View();
                }
                else
                {
                    List<Cubo> cubos = await this.repo.GetCubosCarritoAsync(idsCubos);

                    return View(cubos);
                }
            }
        }

        public IActionResult Favoritos()
        {
            List<Cubo> cubos = this.memoryCache.Get<List<Cubo>>("FAVORITOS");
            return View(cubos);
        }

        public async Task<IActionResult> AddCarrito(int id)
        {
            List<int> idsCubos = HttpContext.Session.GetObject<List<int>>("IDSCUBOS");

            if (idsCubos == null)
            {
                idsCubos = new List<int>();
            }

            idsCubos.Add(id);

            HttpContext.Session.SetObject("IDSCUBOS", idsCubos);
            return RedirectToAction("Index");
        }


        public IActionResult DeleteCarrito(int id)
        {
            List<int> idsCubos = HttpContext.Session.GetObject<List<int>>("IDSCUBOS");

            idsCubos.Remove(id);

            if (idsCubos.Count == 0)
            {
                HttpContext.Session.Remove("IDSCUBOS");
            }
            else
            {
                HttpContext.Session.SetObject("IDSCUBOS", idsCubos);
            }

            return RedirectToAction("Carrito");
        }

        public async Task<IActionResult> FinalizarCompra()
        {
            List<int> idsCubos = HttpContext.Session.GetObject<List<int>>("IDSCUBOS");

            if (idsCubos == null || idsCubos.Count == 0)
            {
                return RedirectToAction("Carrito");
            }

            foreach (int idCubo in idsCubos)
            {
                Cubo cubo = await this.repo.FindCuboAsync(idCubo);
                int cantidad = idsCubos.Count(id => id == idCubo);
                await this.repo.AddCompraAsync(idCubo, cantidad, cubo.Precio);
            }

            HttpContext.Session.Remove("IDSCUBOS");

            return RedirectToAction("CompraRealizada");
        }

        public IActionResult CompraRealizada()
        {
            return View();
        }

        public async Task<IActionResult> AddFavorito(int id)
        {
            List<Cubo> cubos = this.memoryCache.Get<List<Cubo>>("FAVORITOS");

            if (cubos == null)
            {
                cubos = new List<Cubo>();
            }

            Cubo cubo = await this.repo.FindCuboAsync(id);
            cubos.Add(cubo);

            this.memoryCache.Set("FAVORITOS", cubos);

            return RedirectToAction("Index");
        }

        public IActionResult DeleteFavorito(int id)
        {
            List<Cubo> cubos = this.memoryCache.Get<List<Cubo>>("FAVORITOS");

            if (cubos != null)
            {
                cubos.RemoveAll(c => c.IdCubo == id);

                if (cubos.Count == 0)
                {
                    this.memoryCache.Remove("FAVORITOS");
                }
                else
                {
                    this.memoryCache.Set("FAVORITOS", cubos);
                }
            }

            return RedirectToAction("Favoritos");
        }
    }
}