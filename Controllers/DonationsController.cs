using G1AspNet.Data;
using G1AspNet.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace G1AspNet.Controllers
{
    [Authorize]
    public class DonationsController : Controller
    {
        private readonly ApplicationDbContext context;

        // Rellena el desplegable de sedes del formulario (la vista lo lee de ViewBag.Locations).
        private void LoadLists(int? selectedLocation = null)
        {
            ViewBag.Locations = new SelectList(context.Locations.OrderBy(l => l.Name), "Id", "Name", selectedLocation);
        }

        public DonationsController(ApplicationDbContext context)
        {
            this.context = context;
        }
        // GET: DonationController
        // para hacer la pagincion, tienes que pasarle el pageNumber y el pageSize, aqui es donde le pones el limite de cuanto quieres que salga, por eso puse 5
        [Authorize(Roles = RoleNames.Admin)]
        public IActionResult Index(string? search, DateTime? dateFrom,
    DateTime? dateTo, int? location, string? sortBy, bool descending, int pageNumber = 1, int pageSize = 5)
        {
            // Añade estas lineas para que el usuario no cambie manualmente el numero de la pagina y no le pete
            // son comprobaciones de seguridad
            pageNumber = pageNumber < 1 ? 1 : pageNumber;
            pageSize = pageSize < 1 ? 10 : pageSize;

            var query = context.Donations.AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(r => r.DonorName.ToLower().Contains(search.ToLower().Trim()));
            }
            if (dateFrom is not null)
            {
                query = query.Where(r => r.DonatedAt >= dateFrom.Value.Date);
            }

            if (dateTo is not null)
            {
                var endDate = dateTo.Value.Date.AddDays(1);
                query = query.Where(r => r.DonatedAt < endDate);
            }
            if (location is not null)
            {
                query = query.Where(r => r.LocationId == location);
            }
            ViewBag.dateFrom = dateFrom;
            ViewBag.dateTo = dateTo;
            ViewBag.sortBy = sortBy;
            ViewBag.Search = search;
            ViewBag.location = location;
            ViewBag.descending = descending;
            LoadLists(location);

            query = query.Include(c => c.ClothingItems).Include(l => l.Location);

            if (!string.IsNullOrEmpty(sortBy))
            {
                switch (sortBy)
                {
                    case "name":
                        query = descending ? query.OrderByDescending(d => d.DonorName.ToLower()) : query.OrderBy(d => d.DonorName.ToLower());
                        break;
                    case "date":
                        query = descending ? query.OrderByDescending(d => d.DonatedAt) : query.OrderBy(d => d.DonatedAt);
                        break;
                    case "location":
                        query = descending
                            ? query.OrderByDescending(d => d.Location == null ? null : d.Location.Name.ToLower())
                            : query.OrderBy(d => d.Location == null ? null : d.Location.Name.ToLower());
                        break;
                    default:
                        query = query.OrderBy(d => d.DonorName.ToLower());
                        break;
                }
            }
            else
            {
                query = query.OrderBy(d => d.DonorName.ToLower());
            }
            query.ToList();
            //pasale a la clase paginatedList el resultado de la query y desde ahi se ordena.
            // Como le devuelves una lista de PaginatedList, cambia el @model en el index de tu pagina o peta
            var pagedItems = PaginatedList<Donation>.Create(query, pageNumber, pageSize);
            return View(pagedItems);
            //return View(query.ToList());

        }

        [Authorize(Roles = RoleNames.Admin)]
        public IActionResult Details(int id)
        {

            var donation = context.Donations
            .Include(d => d.Location)
            .Include(d => d.ClothingItems)
            .FirstOrDefault(d => d.Id == id);

            if (donation == null)
            {
                return NotFound();
            }

            return View(donation);
        }

        [Authorize(Roles = RoleNames.Admin)]
        [HttpGet]
        public IActionResult Create()
        {
            var donation = new Donation();
            LoadLists();
            return View("Form", donation);
        }

        [Authorize(Roles = RoleNames.Admin)]
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var donation = context.Donations.Find(id);
            if (donation == null)
            {
                return NotFound();
            }

            LoadLists();
            return View("Form", donation);
        }

        [Authorize(Roles = RoleNames.Admin)]
        [HttpPost]
        public IActionResult Save(Donation donation)
        {

            if (!ModelState.IsValid)
            {
                LoadLists(donation.LocationId);
                return View("Form", donation);
            }

            if (donation.Id == 0)
            {
                context.Donations.Add(donation);
            }
            else
            {
                context.Donations.Update(donation);
            }

            context.SaveChanges();

            TempData["Message"] = "Donación guardada correctamente.";
            return RedirectToAction("Details", new { id = donation.Id });
        }

        [Authorize(Roles = RoleNames.Admin)]
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var donation = context.Donations.Find(id);
            if (donation == null)
            {
                return NotFound();
            }

            context.Donations.Remove(donation);
            context.SaveChanges();

            TempData["Message"] = "Donación eliminada correctamente.";
            return RedirectToAction("Index");
        }
    }
}
