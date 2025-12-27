using KairaCQRS.Dispatchers;
using KairaCQRS.Features.CQRS.Queries;
using KairaCQRS.Features.Mediator.Commands;
using KairaCQRS.Features.Mediator.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace KairaCQRS.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController(IMediator _mediator, IDispatcher dispatcher) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var products = await _mediator.Send(new GetProductsQuery());
            return View(products);
        }

        public async Task<IActionResult> CreateProduct()
        {
            var categories =
                await dispatcher.SendAsync(new GetCategoryQuery());

            ViewBag.categories = (from x in categories
                                  select new SelectListItem
                                  {
                                      Text = x.CategoryName,
                                      Value = x.CategoryId.ToString()
                                  }).ToList();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(CreateProductCommand command)
        {
            //Fast Fail Yöntemi 

            var categories =
                await dispatcher.SendAsync(new GetCategoryQuery());

            ViewBag.categories = (from x in categories
                                  select new SelectListItem
                                  {
                                      Text = x.CategoryName,
                                      Value = x.CategoryId.ToString()
                                  }).ToList();

            if (!ModelState.IsValid)
            {
                return View(command);
            }

            await _mediator.Send(command);
            return RedirectToAction("Index");

        }

        public async Task<IActionResult> UpdateProduct(int id)
        {
            var categories =
                await dispatcher.SendAsync(new GetCategoryQuery());

            ViewBag.categories = (from x in categories
                                  select new SelectListItem
                                  {
                                      Text = x.CategoryName,
                                      Value = x.CategoryId.ToString()
                                  }).ToList();

            var product = await _mediator.Send(new GetProductByIdQuery(id));
            return View(product);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateProduct(UpdateProductCommand command)
        {

            var categories =
                await dispatcher.SendAsync(new GetCategoryQuery());

            ViewBag.categories = (from x in categories
                                  select new SelectListItem
                                  {
                                      Text = x.CategoryName,
                                      Value = x.CategoryId.ToString()
                                  }).ToList();
            if (!ModelState.IsValid)
            {
                return View(command);
            }

            await _mediator.Send(command);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> DeleteProduct(int id)
        {
            await _mediator.Send(new RemoveProductCommand(id));
            return RedirectToAction(nameof(Index));
        }
    }
}
