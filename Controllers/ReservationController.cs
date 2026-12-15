using G1AspNet.Data;
using Microsoft.AspNetCore.Mvc;
using G1AspNet.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using G1AspNet.ViewModels;
using System.Runtime.CompilerServices;
using System.Data;
using Microsoft.VisualBasic;
using G1AspNet.Enums;
using G1AspNet.Utilities;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.Design.Serialization;


namespace G1AspNet.Controllers;

[Authorize]
public class ReservationsController : Controller
{

    private readonly ApplicationDbContext context;

    private readonly UserManager<ApplicationUser> userManager;

    public ReservationsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {

        this.context = context;
        this.userManager = userManager;

    }
    // Estados que ocupan una prenda
    private static readonly ReservationStatus[] ActiveStatuses =
    {
    ReservationStatus.Pending,
    ReservationStatus.Confirmed
    };


    public async Task<IActionResult> Index(string? search, string? idUser, DateTime? pickUp, 
    DateTime? expire, int pageNumber = 1, int pageSize = 5)
    {

        pageNumber = pageNumber < 1 ? 1 : pageNumber;
        pageSize = pageSize < 1 ? 5 : pageSize;

        var reservations = context.Reservations.AsQueryable();



        if (User.IsInRole(RoleNames.Admin))
        {
            reservations = reservations
            .Include(r => r.ClothingItem)
            .Include(r => r.ApplicationUser);

            ViewBag.Users = await userManager.Users
                .OrderBy(u => u.DisplayName)
                .ToListAsync();

            if (!string.IsNullOrWhiteSpace(idUser))
            {


                reservations = reservations.Where(r => r.ApplicationUser.Id == idUser);
                ViewBag.idUser = idUser;



            }

        }
        else
        {

            reservations = context.Reservations.
            Include(r => r.ClothingItem).
            Include(r => r.ApplicationUser).
            Where(r => r.ApplicationUserId == User.GetRequiredUserId());


        }

        if (!string.IsNullOrWhiteSpace(search))
        {

            reservations = reservations.Where(r => r.ClothingItem.Name.ToLower().Contains(search.ToLower().Trim()));

            

        }

        if (pickUp != null)
        {

            reservations = reservations.Where(r => r.PickupDate >= pickUp);

        }

        if (expire != null)
        {

            reservations = reservations.Where(r => r.ExpiresAt >= expire);

        }
       

        ViewBag.search = search;

        ViewBag.PickupDate = pickUp;

        ViewBag.Expire = expire;      
                     
        ViewBag.Usuarios = idUser;

        var pagedItems = PaginatedList<Reservation>.Create(reservations, pageNumber, pageSize);        

        return View(pagedItems);

    }

    public IActionResult Details(int id)
    {
        var reservation = context.Reservations
        .Include(r => r.ClothingItem)
        .Include(r => r.ApplicationUser)
        .FirstOrDefault(r => r.Id == id);

        if (reservation == null)
        {
            return NotFound();
        }

        return View(reservation);

    }



    private void LoadData()
    {

        if (User.IsInRole(RoleNames.Admin))
        {

            var users = userManager.GetUsersInRoleAsync(RoleNames.User).Result;

            ViewBag.Users = new SelectList(users.OrderBy(u => u.UserName), "Id", "DisplayName");

        }
        else
        {

            ViewBag.Users = new SelectList(context.Users.Where(u => u.Id == User.GetRequiredUserId()), "Id", "DisplayName");


        }


        ViewBag.ClothingItems = new SelectList(context.ClothingItems, "Id", "Name");

    }

    private void Available(int id)
    {


        ClothingItem prenda = context.ClothingItems.
        FirstOrDefault(p => p.Id == id);

        prenda.Status = ItemStatus.Available;


    }

    [HttpPost]
    [Authorize(Roles = RoleNames.Admin)]
    public IActionResult Expire()
    {

        var reserves = context.Reservations.
        Where(r => r.ExpiresAt <= DateTime.Today && r.Status != ReservationStatus.Expired).
        Where(r => r.Status == ReservationStatus.Pending  || r.Status == ReservationStatus.Confirmed).
        ToList();

        int vencidas = reserves.Count;

        if (vencidas == 0)
        {

            TempData["Message"] = "No hubo reservas vencidas";

            return RedirectToAction("Index");

        }

        foreach (Reservation res in reserves)
        {

            res.Status = ReservationStatus.Expired;


            Available(res.ClothingItemId);





        }

        context.SaveChanges();

        TempData["Message"] = "Expiraron " + vencidas + " reservas";


        return RedirectToAction("Index");

    }

    [HttpGet]
    public IActionResult Create(int? clothingItemId)
    {

        var reservation = new Reservation
        {

            PickupDate = DateTime.Today.AddDays(1),
            ExpiresAt = DateTime.Today.AddDays(7)

        };

        LoadData();
        return View("Form", reservation);


    }

    [HttpGet]
    public IActionResult Edit(int id)
    {

        var reservation = context.Reservations.Find(id);
        if (reservation == null)
        {

            return NotFound();

        }

        LoadData();
        return View("Form", reservation);


    }


    [HttpPost]
    public IActionResult Save(Reservation reserve)
    {
        if (!ModelState.IsValid)
        {
            LoadData();
            return View("Form", reserve);
        }


        bool expires = reserve.Status == Enums.ReservationStatus.Cancelled ||
        reserve.Status == Enums.ReservationStatus.Expired;


        

        ClothingItem cloth = context.ClothingItems.
        FirstOrDefault(c => c.Id == reserve.ClothingItemId);

        Console.WriteLine(cloth.Status);
        

        if (cloth.Status == Enums.ItemStatus.Reserved)
        {

            
            ModelState.AddModelError(
                    "",
                    "Prenda no disponible.");
                    LoadData();
                    return View("Form", reserve);

        }
        else
        {
            
            cloth.Status = Enums.ItemStatus.Reserved;

        }

        if (expires)
        {

            Available(reserve.ClothingItemId);

        }

        bool reservaActiva =
        reserve.Status == Enums.ReservationStatus.Confirmed ||
        reserve.Status == Enums.ReservationStatus.Pending;

        if (reservaActiva)
        {
            int reservasActivas = context.Reservations.Count(r =>
                r.ClothingItemId == reserve.ClothingItemId &&
                r.Id != reserve.Id &&
                (r.Status == Enums.ReservationStatus.Confirmed ||
                 r.Status == Enums.ReservationStatus.Pending));

            if (reservasActivas > 0)
            {
                ModelState.AddModelError(
                    "",
                    "Solo puede haber una reserva activa para esta prenda.");

                LoadData();
                return View("Form", reserve);
            }
        }

        if (reserve.Id == 0)
        {
            context.Reservations.Add(reserve);
        }
        else
        {
            context.Reservations.Update(reserve);
        }

        context.SaveChanges();

        TempData["Message"] = "Reserva guardada correctamente";
        return RedirectToAction("Details", new { id = reserve.Id });
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {

        var reservation = VisibleReservations()
            .Include(r => r.ClothingItem)
            .FirstOrDefault(r => r.Id == id);
        if (reservation == null)
        {

            return NotFound();

        }
        if (IsActive(reservation) && reservation.ClothingItem != null)
        {
            reservation.ClothingItem.Status = ItemStatus.Available;
        }
        context.Reservations.Remove(reservation);

        context.SaveChanges();

        TempData["Message"] = "Reserva borrada";
        return RedirectToAction("Index");
    }


    // este metodo establece el estado de la reserva indicada como "PickedUp" y su prenda correspondiente como "Delivered"
    [Authorize(Roles = RoleNames.Admin)]
    [HttpPost]
    public IActionResult SetPickedUp(int id)
    {
        var reservation = context.Reservations.Find(id);

        // se comprueba que la reserva existe y si su estado es Pending o confirmed
        if (reservation != null &&
            (reservation.Status == ReservationStatus.Pending ||
             reservation.Status == ReservationStatus.Confirmed)
        )
        {
            reservation.Status = ReservationStatus.PickedUp; // asigna la reserva como Recogida

            // si tiene prenda, asigna la prenda como enviada
            var clothingItem = context.ClothingItems.Find(reservation.ClothingItemId);
            if (clothingItem != null)
            {
                clothingItem.Status = ItemStatus.Delivered;
                context.Update(clothingItem);
            }

            context.Update(reservation);
            context.SaveChanges();

            TempData["Message"] = "Entrega realizada con exito.";
            return RedirectToAction("Index");
        }

        TempData["Message"] = "No se pudo actualizar el estado de la reserva.";
        return RedirectToAction("Details", new { id });

    }

    // Comprueba si la reserva sigue activa
    private static bool IsActive(Reservation reservation)
    {
        return ActiveStatuses.Contains(reservation.Status);
    }
    private IQueryable<Reservation> VisibleReservations()
    {
        var query = context.Reservations.AsQueryable();

        if (!User.IsInRole("Admin"))
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            query = query.Where(r => r.ApplicationUserId == userId);
        }

        return query;
    }

    [HttpPost]
    public IActionResult Cancel(int id)
    {
        // Buscar la reserva dentro de las reservas visibles para el usuario
        var reservation = VisibleReservations()
            .Include(r => r.ClothingItem)
            .FirstOrDefault(r => r.Id == id);

        // Si no existe o no pertenece al usuario, devolver 404
        if (reservation == null)
        {
            return NotFound();
        }

        // Comprobar si todavía se puede cancelar
        if (!IsActive(reservation))
        {
            TempData["Error"] = "Solo se puede cancelar una reserva pendiente o confirmada.";
            return RedirectToAction("Details", new { id });
        }

        // Cambiar el estado de la reserva
        reservation.Status = ReservationStatus.Cancelled;

        // Liberar la prenda
        if (reservation.ClothingItem != null)
        {
            reservation.ClothingItem.Status = ItemStatus.Available;
        }

        context.SaveChanges();

        TempData["Message"] = "Reserva cancelada. La prenda vuelve a estar disponible.";

        return RedirectToAction("Details", new { id });
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize]
    public IActionResult Reserve(int clothingItemId)
    {
        // Buscar la prenda
        var clothingItem = context.ClothingItems
            .FirstOrDefault(i => i.Id == clothingItemId);

        if (clothingItem == null)
        {
            return NotFound();
        }

        // Comprobamos aqui tambien por si acaso
        if (clothingItem.Status != ItemStatus.Available)
        {
            TempData["Message"] = "Esta prenda no está disponible.";
            return RedirectToAction("Details", "ClothingItems",
                new { id = clothingItemId });
        }

        // Obtener el usuario conectado
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (userId == null)
        {
            return Unauthorized();
        }

        // Crear la reserva
        var reservation = new Reservation
        {
            ClothingItemId = clothingItemId,
            ApplicationUserId = userId,
            Status = ReservationStatus.Pending,
            PickupDate = DateTime.Today.AddDays(1),
            ExpiresAt = DateTime.Today.AddDays(7)
        };

        // Cambiar disponibilidad
        clothingItem.Status = ItemStatus.Reserved;

        context.Reservations.Add(reservation);

        context.SaveChanges();

        TempData["Message"] = "Prenda reservada correctamente.";

        return RedirectToAction("Details", "ClothingItems",
            new { id = clothingItemId });
    }

    // TODO (issue #17): Create, Edit, Save y Delete con su vista Form (las vistas, en la issue #18)
    // El código ya está escrito aquí abajo, comentado. El modelo que funciona es LocationController.

    // TODO (issue #17): Create, Edit, Save y Delete
    // Pasos: 1) borra la línea «/* DESCOMENTA DESDE AQUÍ» y la línea «FIN DESCOMENTA */», 2) ajusta los campos de tu entidad, 3) crea Views/Reservations/Form.cshtml, 4) descomenta los botones de Index y Details.

    /*
    // Rellena los desplegables del formulario (la vista los lee de ViewBag.ClothingItems y ViewBag.Users).
    private void LoadLists()
    {
        // Ajusta: aquí salen todas las prendas; podrías mostrar solo las que están Available.
        ViewBag.ClothingItems = new SelectList(context.ClothingItems.OrderBy(c => c.Name), "Id", "Name");
        // context.Users son las cuentas de Identity (ApplicationUser).
        ViewBag.Users = new SelectList(context.Users.OrderBy(u => u.UserName), "Id", "UserName");
    }
/*
    // GET /Reservations/Create
    // Enseña el formulario vacío (la vista Form sirve para crear y para editar).
    [HttpGet]
    public IActionResult Create()
    {
        // Una reserva nueva (Id = 0): se recoge mañana y caduca dentro de una semana.
        var reservation = new Reservation
        {
            PickupDate = DateTime.Today.AddDays(1),
            ExpiresAt = DateTime.Today.AddDays(7)
        };
        LoadLists();
        return View("Form", reservation);
    }

    // GET /Reservations/Edit/3
    // Enseña el mismo formulario relleno con los datos de la reserva.
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var reservation = context.Reservations.Find(id);
        if (reservation == null)
        {
            return NotFound();
        }

        LoadLists();
        return View("Form", reservation);
    }

    // POST /Reservations/Save
    // Recibe el formulario. Id == 0 es una reserva nueva; Id > 0 es una que se edita.
    [HttpPost]
    public IActionResult Save(Reservation reservation)
    {
        // Si falla alguna validación, volvemos al formulario (y hay que volver a cargar los desplegables).
        if (!ModelState.IsValid)
        {
            LoadLists();
            return View("Form", reservation);
        }

        if (reservation.Id == 0)
        {
            context.Reservations.Add(reservation);
        }
        else
        {
            context.Reservations.Update(reservation);
        }

        context.SaveChanges();

        TempData["Message"] = "Reserva guardada correctamente.";
        return RedirectToAction("Details", new { id = reservation.Id });
    }

    // POST /Reservations/Delete/3
    // Una reserva no tiene entidades que dependan de ella, así que se puede borrar directamente.
    [HttpPost]
    public IActionResult Delete(int id)
    {
        var reservation = context.Reservations.Find(id);
        if (reservation == null)
        {
            return NotFound();
        }

        context.Reservations.Remove(reservation);
        context.SaveChanges();

        TempData["Message"] = "Reserva eliminada correctamente.";
        return RedirectToAction("Index");

        
    }
    */

}

