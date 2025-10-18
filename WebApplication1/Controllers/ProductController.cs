using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class ProductController : Controller
    {
        // GET: Product
        public ActionResult Index()
        {
            // 1. Intentar obtener la lista de productos de la sesión.
            List<ProductModel> products = (List<ProductModel>)Session["Products"];

            // 2. Si la Session["Products"] es NULL (es la primera vez que se carga la app),
            //    ENTONCES creamos la lista inicial por defecto.
            if (products == null)
            {
                products = new List<ProductModel>
        {
            new ProductModel
            {
                Id = 1,
                Name = "Laptop Estándar",
                Price = 850.50,
                ExpirationDate = DateTime.Now.AddYears(2)
            },
            new ProductModel
            {
                Id = 2,
                Name = "Mouse Inalámbrico",
                Price = 25.00,
                ExpirationDate = DateTime.Now.AddYears(5)
            }
        };
                // Y guardamos esta lista inicial en la sesión.
                Session["Products"] = products;
            }

            // 3. Devolvemos la lista (ya sea la inicial o la que contiene los productos creados)
            return View(products);
        }

        // GET: Product/Details/5
        public ActionResult Details(int id)
        {
            // 1. Intentar obtener la lista de productos de la sesión.
            var products = Session["Products"] as List<ProductModel>;

            // Si la lista es nula o no hay productos, devolvemos 404
            if (products == null || !products.Any())
            {
                return HttpNotFound();
            }

            // 2. Buscar el producto por el ID
            var model = products.FirstOrDefault(x => x.Id == id);

            // 3. Verificar si el producto se encontró
            if (model == null)
            {
                return HttpNotFound();
            }

            // 4. Devolver la vista, pasando el modelo encontrado
            return View(model);
        }

        // GET: Product/Create
        public ActionResult Create()
        {
            return View(new ProductModel());
        }

        // POST: Product/Create
        [HttpPost]
        [ValidateAntiForgeryToken] // 👈 Añade este atributo
        public ActionResult Create(ProductModel newProduct)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // Garantizamos que la lista existe.
                    // Si la Session["Products"] fuera null por alguna razón, la inicializamos.
                    List<ProductModel> products = (List<ProductModel>)Session["Products"] ?? new List<ProductModel>();

                    // Asignar ID:
                    int newId = products.Any() ? products.Max(p => p.Id) + 1 : 1;
                    newProduct.Id = newId;

                    // Agregar y Guardar en Session:
                    products.Add(newProduct);
                    Session["Products"] = products;

                    return RedirectToAction("Index");
                }
                return View(newProduct);
            }
            catch
            {
                return View(newProduct);
            }
        }

        // GET: Product/Edit/5
        public ActionResult Edit(int id)
        {
            var model = ((List<ProductModel>)Session["Products"]).
            Where(x => x.Id == id).FirstOrDefault();
            return View(model);
        }

        // POST: Product/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken] // Recomendado
        public ActionResult Edit(int id, ProductModel updatedProduct) // Recibimos el modelo actualizado
        {
            try
            {
                if (ModelState.IsValid)
                {
                    List<ProductModel> products = (List<ProductModel>)Session["Products"];

                    var existingProduct = products.FirstOrDefault(p => p.Id == id);

                    if (existingProduct != null)
                    {
                        existingProduct.Name = updatedProduct.Name;
                        existingProduct.Price = updatedProduct.Price;
                        existingProduct.ExpirationDate = updatedProduct.ExpirationDate;

                        return RedirectToAction("Index");
                    }
                    else
                    {
                        return HttpNotFound();
                    }
                }

                return View(updatedProduct);
            }
            catch
            {
                return View(updatedProduct);
            }
        }

        // GET: Product/Delete/5
        public ActionResult Delete(int id)
        {
            var products = (List<ProductModel>)Session["Products"];
            var model = products.FirstOrDefault(x => x.Id == id);

            if (model == null)
            {
                return HttpNotFound();
            }

            return View(model);
        }

        // POST: Product/Delete/5
        [HttpPost, ActionName("Delete")] // ActionName asegura que el enlace POST apunte a este método
        [ValidateAntiForgeryToken] // Recomendado
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                List<ProductModel> products = (List<ProductModel>)Session["Products"];

                var productToRemove = products.FirstOrDefault(p => p.Id == id);

                if (productToRemove != null)
                {
                    products.Remove(productToRemove);

                    Session["Products"] = products;
                }

                return RedirectToAction("Index");
            }
            catch
            {
                return RedirectToAction("Index");
            }
        }
    }
}
