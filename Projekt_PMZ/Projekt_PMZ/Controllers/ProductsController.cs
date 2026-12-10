using Microsoft.AspNetCore.Mvc;
using Projekt_PMZ.Entities;
using System.Xml.Linq;

namespace Projekt_PMZ.Controllers
{
    [ApiController]
    [Route("api/product")]
    public class ProductsController : ControllerBase
    {
        private static readonly List<Product> _product = new List<Product> //List na simulaci dat, později bude DB
        {
            new Product { Id = 1, Name = "LEGO Technic Ferrari SF-24", Price = 5499, StockQuantity = 12, PiecesCount = 1361, Age = 18, IsHidden = false, CategoryId = 1 },
            new Product { Id = 2, Name = "LEGO Star Wars Millennium Falcon", Price = 2099, StockQuantity = 8, PiecesCount = 921, Age = 9, IsHidden = false, CategoryId = 2 },
            new Product { Id = 3, Name = "LEGO Icons Eiffelova věž", Price = 6499, StockQuantity = 5, PiecesCount = 10001, Age = 18, IsHidden = false, CategoryId = 3 }
        };

        [HttpGet]
        public ActionResult<List<Product>> GetAll()
        { //ActionResult protože nevíme zda se výsledek povede, může být Ok (200) nebo nějaká chyba, třeba NotFound (404)
            return Ok(_product); //výsledek se musí zabalit do správného resultu v tomto případě Ok
        }

        [HttpGet("{id}")]
        public ActionResult<Product> GetById(int id)
        {
            foreach (var a in _product) //Author? author = _authors.FirstOrDefault(a => a.Id == id)
            {
                if (a.Id == id)
                {
                    return Ok(a); //povedlo se najít, vrátím 200
                }
            }
            return NotFound(); //404
        }

        
    }
}
