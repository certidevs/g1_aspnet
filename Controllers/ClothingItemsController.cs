using G1AspNet.Data;
using G1AspNet.Enums;
using G1AspNet.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;
using System.Drawing;


namespace G1AspNet.Controllers;

public class ClothingItemsController : Controller
{
    private readonly ApplicationDbContext context;
    private readonly IWebHostEnvironment environment;

    public ClothingItemsController(ApplicationDbContext context, IWebHostEnvironment environment)
    {
        this.context = context;
        this.environment = environment;
    }

    public IActionResult Index(SizeType? sizeType,
        ClothingColor? color, 
        ClothingMaterial? material,
        ItemCondition? condition, 
        ItemStatus? status,
        int? donationId,
        int? locationId,
        int? categoryId,
        string size = "",
        string search = "",
        string sortBy = "name",
        bool sortDescending = false,
        string returnTo = "",
        int returnToId = 0)
    {

        // Limpiar y comprobar los paramétros de la búqueda

        // Conservar la búsqueda tal como la introduce el usuario en el Viewbag antes de limpiarla
        ViewBag.Search = search;
        search = search.Trim();

        string[] validSortBy = {"name", "category", "size", "color", "state", "location"};
        sortBy = !validSortBy.Contains(sortBy.ToLower()) ? validSortBy[0] : sortBy.ToLower();
        
        ViewBag.SortBy = sortBy;
        ViewBag.SortDescending = sortDescending;

        string[] validReturnTo ={"index", "donation", "category"};
        returnTo = !validReturnTo.Contains(returnTo.ToLower()) ? validReturnTo[0] : returnTo.ToLower();

        ViewBag.ReturnTo = returnTo;
        ViewBag.ReturnToId = returnToId;

        // Filtrar

        var query = context.ClothingItems.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(i => i.Name.ToLower().Contains(search.Trim().ToLower()));
        }

        if (categoryId > 0)
        {
            query = query.Where(i => i.CategoryId == categoryId);
            ViewBag.CategoryId = categoryId;
        }

        if (sizeType is not null)
        {
            query = query.Where(t => t.SizeType == sizeType);
        }

        if (color is not null)
        {
            query = query.Where(i => i.Color == color);
        }

        if (material is not null)
        {
            query = query.Where(i => i.Material == material);
        }

        if (!string.IsNullOrWhiteSpace(size))
        {
            query = query.Where(i => i.Size == size);
        }

        if (condition is not null)
        {
            query = query.Where(i => i.Condition == condition);
        }

        if (status is not null)
        {
            query = query.Where(i => i.Status == status);
        }

        if (locationId is not null)
        {
            query = query.Where(i => i.LocationId == locationId);
        }

        if (donationId is not null)
        {
            query = query.Where(i => i.DonationId == donationId);
        }

        // Ordenar

        query = query
            .Include(i => i.Category)
            .Include(i => i.Location)
            .Include(i => i.Donation);

        query = sortBy switch
        {
            "category" => sortDescending
                ? query.OrderByDescending(i => i.Category!.Name)
                : query.OrderBy(i => i.Category!.Name),
            "size"=> sortDescending
                ? query.OrderByDescending(i => i.Size)
                : query.OrderBy(i => i.Size),
            "color"=> sortDescending
            ?query.OrderByDescending(i => i.Color!.ToString())
                : query.OrderBy(i => i.Color!.ToString()),
            "state"=> sortDescending
                ? query.OrderByDescending(i => i.Status!.ToString())
                : query.OrderBy(i => i.Status!.ToString()),
            "location"=> sortDescending
                ?query.OrderByDescending(i => i.Location!.Name)
                : query.OrderBy(i => i.Location!.Name),
            _ => sortDescending
                ? query.OrderByDescending(i => i.Name)
                : query.OrderBy(i => i.Name)
        };

        var clothingItems = query.ToList();

        // Options para el formulario de filtrado
        LoadFilterLists(categoryId,
            sizeType,
            size,
            color,
            material,
            condition,
            status,
            locationId,
            donationId);

        return View(clothingItems);
    }

    public IActionResult Details(int id, bool returnToDonation = false)
    {

        var clothingItemQuery = context.ClothingItems
            .Where(i => i.Id == id)
            .Include(i => i.Category)
            .Include(i => i.Location)
            .Include(i => i.Donation)
            .Include(i => i.Reservations);

        // Las reservas solo se muestran a los administradores
        if (User.IsInRole(RoleNames.Admin))
        {
            clothingItemQuery = clothingItemQuery.Include(i => i.Reservations);
        }

        var clothingItem = clothingItemQuery
            .FirstOrDefault();

        if (clothingItem == null)
        {
            return NotFound();
        }

        ViewBag.ReturnToDonation = returnToDonation;
        return View(clothingItem);
    }

    // TODO: Actulizar el resto de Clothing Item para que funcione returnUrl
    [Authorize(Roles = RoleNames.Admin)]
    [HttpGet]
    public IActionResult Create(int? donationId, string? returnUrl )
    {

        var clothingItem = new ClothingItem
            {
                DonationId = donationId,
                Status = ItemStatus.Available
            };

        LoadFormLists(clothingItem);
        ViewBag.ReturnUrl = returnUrl;

        return View("Form", clothingItem);
    }

    // TODO: Controlar a donde vuelve despues de eliminar
    [Authorize(Roles = RoleNames.Admin)]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(ClothingItem clothingItem, string? returnUrl)
    {
        if (!ModelState.IsValid)
        {
            // Comprobar errores en consola:
            // var errores = ModelState
            //     .Where(x => x.Value != null && x.Value.Errors.Count > 0)
            //     .Select(x => new { 
            //         Campo = x.Key, 
            //         Errores = string.Join(", ", x.Value!.Errors
            //             .Select(e => e.ErrorMessage ?? e.Exception?.Message ?? "Error desconocido")) 
            //     });

            // // Cambiado a Console.WriteLine para que pinte en la terminal de dotnet watch
            // Console.WriteLine("=== ERRORES DE VALIDACIÓN ENCONTRADOS ===");
            // foreach (var err in errores)
            // {
            //     Console.WriteLine($"👉 Campo: {err.Campo} | Detalle: {err.Errores}");
            // }
            // Console.WriteLine("=========================================");

            // Hay que volver a cargar los desplegables, o el formulario reaparece sin opciones.
            LoadFormLists(clothingItem);
            ViewBag.ReturnUrl = returnUrl;
            TempData["Error"] = "Error al intentar guardar los datos de la prenda.";
            return View("Form", clothingItem);
        }

        // detectar si ya habia una imagen antes
        ClothingItem? actual = await context.ClothingItems.AsNoTracking().FirstOrDefaultAsync(x => x.Id == clothingItem.Id);
        if (actual != null)
        {
            if (actual.ImageFileName != clothingItem.ImageFileName)
            {
                ImageController.DeleteImage(environment, actual.ImageFileName);
            }
        }

        // guardado de imagenes
        clothingItem.ImageFileName = await ImageController.SaveImage(environment, clothingItem.ImageFile);


        if (clothingItem.Id == 0)
        {
            context.ClothingItems.Add(clothingItem);
        }
        else
        {
            context.ClothingItems.Update(clothingItem);
        }
        context.SaveChanges();

        TempData["Message"] = "Prenda guardada correctamente.";
        // El && es para comprobar que la url es local, para que no nos la lien
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }
        
        return RedirectToAction("Details", new { id = clothingItem.Id });
    }

    // TODO: alinear con la lógica de negocio
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Retire(int id)
    {
        var clothingItem = context.ClothingItems.Find(id);
        if (clothingItem == null)
        {
            return NotFound();
        }

        if (clothingItem.Status == ItemStatus.Available)
        {
            clothingItem.Status = ItemStatus.Retired;
            context.SaveChanges();
            TempData["Message"] = "Prenda retirada.";
        }
        else
        {
            TempData["Error"] = "Solo se pueden retirar las prendas en estado disponible.";
        }

        return RedirectToAction("Details", new { id = clothingItem.Id });
    }

    // TODO: Mofidicar para que recuerde a donde tiene que volver despues de guardar los datos
    [Authorize(Roles = RoleNames.Admin)]
    [HttpGet]
    public IActionResult Edit(int id, int? donationId, bool returnToDonation = false)
    {
        var clothingItem = context.ClothingItems.Find(id);
        if (clothingItem == null)
        {
            return NotFound();
        }

        LoadFormLists(clothingItem);
        ViewBag.ReturnToDonation = returnToDonation;

        return View("Form", clothingItem);
    }

    // TODO: Comprobar como alinearlo con la lógica de negocio, ¿cuando se permite borrar?
    // TODO: Controlar a donde vuelve después de eliminar
    [Authorize(Roles = RoleNames.Admin)]
    [HttpPost]
    public IActionResult Delete(int id, bool returnToDonation = false)
    {
        var clothingItem = context.ClothingItems.Find(id);
        if (clothingItem == null)
        {
            return NotFound();
        }

        // Las reservas son historial (la relación es Restrict): se comprueba antes de borrar para no provocar un error 500.
        if (context.Reservations.Any(r => r.ClothingItemId == id))
        {
            TempData["Error"] = "No se puede eliminar la prenda: tiene reservas. Edítala y ponla en estado Retirada.";
            return RedirectToAction("Details", new
            {
                id,
                returnToDonation
            });
        }

        // eliminación de la imagen si contiene una relacionada
        if (clothingItem.ImageFileName != null)
        {
            DeleteImage(clothingItem.ImageFileName);
        }

        // Se elimina la prenda de la base de datos, pero el objeto clothingItem sigue en RAM y se puede consultar sus mnétodos antes de que desapareca con el return
        context.ClothingItems.Remove(clothingItem);
        context.SaveChanges();

        TempData["Message"] = "Prenda borrada.";

        if (returnToDonation && clothingItem.DonationId is not null)
        {
            return RedirectToAction("Details", "Donations", new { id = clothingItem.DonationId });
        }
        else
        {
            return RedirectToAction("Index");
        }
    }

    [Authorize(Roles = RoleNames.Admin)]
    [HttpPost]
    private void DeleteImage(string? imageFileName)
    {
        if (string.IsNullOrEmpty(imageFileName))
            return;

        // Obtener la ruta física de wwwroot
        string webRoot = environment.WebRootPath;

        // Convertir la ruta relativa en ruta física
        string relativePath = imageFileName.TrimStart('/')
            .Replace('/', Path.DirectorySeparatorChar);

        string fullPath = Path.Combine(webRoot, relativePath);

        // Comprobar que el archivo existe
        if (System.IO.File.Exists(fullPath))
        {
            System.IO.File.Delete(fullPath);
        }
    }

    private void LoadFilterLists (
        int? categoryId,
        SizeType? sizeType,
        string? size,
        ClothingColor? color,
        ClothingMaterial? material,
        ItemCondition? condition,
        ItemStatus? status,
        int? locationId,
        int? donationId)
    {
        if (User.IsInRole(RoleNames.Admin))
        {
            LoadDonations("Todas", donationId?.ToString() ?? "");
        }
        LoadCategories("Todas", categoryId?.ToString() ?? "");        
        LoadSizeTypes("Todos", ((int?)sizeType)?.ToString() ?? "");
        LoadSizes("Selecciona primero el tipo de talla", ((int?)sizeType)?.ToString() ?? "", "Todas", size ?? "");
        LoadColors("Todos", ((int?)color)?.ToString() ?? "");
        LoadMaterials("Todos", ((int?)material)?.ToString() ?? "");
        LoadConditions("Todos", ((int?)condition)?.ToString() ?? "");
        LoadStatus("Todos", ((int?)status)?.ToString() ?? "");
        LoadLocations("Todas", locationId?.ToString() ?? "");
    }

    private void LoadFormLists (ClothingItem? clothingItem = null)
    {
        LoadDonations("Selecciona la donacion", clothingItem?.DonationId.ToString() ?? "");
        LoadCategories("Selecciona la categoria", clothingItem?.CategoryId.ToString() ?? "");
        LoadSizeTypes("Selecciona el tipo de talla", ((int?)clothingItem?.SizeType).ToString() ?? "");
        LoadSizes("Selecciona primero el tipo de talla", ((int?)clothingItem?.SizeType).ToString() ?? "", "Selecciona la talla", clothingItem?.Size ?? "");
        LoadColors("Selecciona el color", ((int?)clothingItem?.Color).ToString() ?? "");
        LoadMaterials("Selecciona el material", ((int?)clothingItem?.Material).ToString() ?? "");
        LoadConditions("Selecciona el estado", ((int?)clothingItem?.Condition).ToString() ?? "");
        // TODO: Controlar los estados con botones y dejar de cargar el listado
        LoadStatus("Selecciona la disponibilidad", ((int?)clothingItem?.Status).ToString() ?? "");
        LoadLocations("Selecciona la sede", clothingItem?.LocationId.ToString() ?? "");
    }

    private void LoadCategories (string placeholder = "", string selectedItemId = "")
    {
        var categories = context.Categories
            .OrderBy(c => c.Name)
            .ToList();

        var placeholderOption = new SelectListItem
        {
            Value = "",
            Text = placeholder
        };
        
        ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedItemId)
            .Prepend(placeholderOption);
    }

    private void LoadSizeTypes (string placeholder = "", string selectedItemId = "")
    {
        var sizeTypes = Enum.GetValues(typeof(SizeType))
            .Cast<SizeType>()
            .Select(t => {
                var attributes = t.GetType()
                    .GetMember(t.ToString())
                    .FirstOrDefault()?
                    .GetCustomAttributes(typeof(DisplayAttribute), false);
                
                var displayAttribute = attributes?.FirstOrDefault() as DisplayAttribute;

                return new SelectListItem
                {
                    Value = ((int)t).ToString(),
                    Text = displayAttribute != null ? displayAttribute.GetName() : t.ToString()
                };
            });

         var placeholderOption = new SelectListItem
        {
            Value = "",
            Text = placeholder
        };

        ViewBag.SizeTypes = new SelectList(sizeTypes, "Value", "Text", selectedItemId)
            .Prepend(placeholderOption);
    }

    // Valores calculados y constantes para gestionar los valores de Size

    private static int sizeTypesAmount = Enum.GetNames(typeof(SizeType)).Length;

    private static int numericStart = 32;
    private static int numericEnd = 60;
    private static int numericRange = numericEnd - numericStart + 1;

    private static int shoeStart = 35;
    private static int shoeEnd = 46;
    private static int shoeRange = shoeEnd - shoeStart + 1;

    private static string[] numericSizes = [ .. Enumerable.Range(numericStart, numericRange).Select(n => n.ToString()) ];
    private static string[] letterSizes = { "XS", "M", "L", "XL", "XXL" };
    private static string[] shoeSizes = [ .. Enumerable.Range(shoeStart, shoeRange).Select(n => n.ToString()) ];


    // typePlaceholder es el placeholder para cuando el SizeType no está
    //      seleccionado y el placeholder de Size debe mostrar que no hay 
    //      opciones para Size
    // selectedTypeId (string del int del enum) es el Id del SizeType
    //      seleccionado para indicar que lista de Size debe cargarse
    private void LoadSizes (
        string typePlaceholder = "", 
        string selectedTypeId = "", 
        string placeholder = "", 
        string selectedItemId = ""
        )
    {
        // Se crea un array con los arrays de valores válidos para Size
        // para cada SizeTipe.
        // Debe ser un array sencillopara facilitar su paso al entorno cliente.

        string[][] sizesLists = new string[sizeTypesAmount][];

        // Se coloca cada lista creada en su lugar del sizesList
        foreach (int type in Enum.GetValues<SizeType>())
        {
            sizesLists[type] = type switch
            {
                (int)SizeType.Numeric => numericSizes,
                (int)SizeType.Letter => letterSizes,
                (int)SizeType.Shoe => shoeSizes,
                _ => []
            };
        }
        
        // Se intenta conviertir selectedTypeId a int en selectedType
        // y averiguar si está en rango para tener una lista de tallas
        bool validSizeType = int.TryParse(selectedTypeId, out int selectedType) 
            & selectedType >= 0 
            & selectedType < sizesLists.Length;

        // Se elige la lista de Sizes que va cargada de entrada
        // acorde a selectedType
        string[] sizes = validSizeType
            ? sizesLists[selectedType] 
            : [];

        // Se crea el placeholder acorde
        var placeholderOption = new SelectListItem
        {
            Value = "",
            Text = validSizeType 
                ? placeholder
                : typePlaceholder 
        };

        // Se crea la lista a partir del lista array correcta,
        // si la talla es correcta se pasa la talla
        // y se le pone el placeholder
        ViewBag.Sizes = new SelectList(sizes, sizes.Contains(selectedItemId) ? selectedItemId : "")
            .Prepend(placeholderOption);

        // Se cargan las lista y los placeholder en la ViewBag para que 
        // el JavaScript pueda generarlas en el cliente
        ViewBag.SizesLists = sizesLists;
        ViewBag.NoSizeTypePlaceholder = typePlaceholder;
        ViewBag.SizePlaceholder = placeholder;

    }

    private void LoadColors (string placeholder = "", string selectedItemId = "")
    {
        var colors = Enum.GetValues(typeof(ClothingColor))
            .Cast<ClothingColor>()
            .Select(c => {
                var attributes = c.GetType()
                    .GetMember(c.ToString())
                    .FirstOrDefault()?
                    .GetCustomAttributes(typeof(DisplayAttribute), false);
                
                var displayAttribute = attributes?.FirstOrDefault() as DisplayAttribute;

                return new SelectListItem
                {
                    Value = ((int)c).ToString(),
                    Text = displayAttribute != null ? displayAttribute.GetName() : c.ToString()
                };
            })
            .OrderBy(c => c.Text);

        var placeholderOption = new SelectListItem
        {
            Value = "",
            Text = placeholder
        };

        ViewBag.Colors = new SelectList(colors, "Value", "Text", selectedItemId)
            .Prepend(placeholderOption);
    }

    private void LoadMaterials (string placeholder = "", string selectedItemId = "")
    {
        var materials = Enum.GetValues(typeof(ClothingMaterial))
            .Cast<ClothingMaterial>()
            .Select(m => {
                var attributes = m.GetType()
                    .GetMember(m.ToString())
                    .FirstOrDefault()?
                    .GetCustomAttributes(typeof(DisplayAttribute), false);
                
                var displayAttribute = attributes?.FirstOrDefault() as DisplayAttribute;

                return new SelectListItem
                {
                    Value = ((int)m).ToString(),
                    Text = displayAttribute != null ? displayAttribute.GetName() : m.ToString()
                };
            })
            .OrderBy(m => m.Text);

        var placeholderOption = new SelectListItem
        {
            Value = "",
            Text = placeholder
        };

        ViewBag.Materials = new SelectList(materials, "Value", "Text", selectedItemId)
            .Prepend(placeholderOption);
    }

    private void LoadConditions (string placeholder = "", string selectedItemId = "")
    {
        var conditions = Enum.GetValues(typeof(ItemCondition))
            .Cast<ItemCondition>()
            .Select(c => {
                var attributes = c.GetType()
                    .GetMember(c.ToString())
                    .FirstOrDefault()?
                    .GetCustomAttributes(typeof(DisplayAttribute), false);
                
                var displayAttribute = attributes?.FirstOrDefault() as DisplayAttribute;

                return new SelectListItem
                {
                    Value = ((int)c).ToString(),
                    Text = displayAttribute != null ? displayAttribute.GetName() : c.ToString()
                };
            });
        // No se ordena por el Text, para que conserve el orden de mejor a peor estado

        var placeholderOption = new SelectListItem
        {
            Value = "",
            Text = placeholder
        };

        ViewBag.Conditions = new SelectList(conditions, "Value", "Text", selectedItemId)
            .Prepend(placeholderOption);
    }

    private void LoadStatus (string placeholder = "", string selectedItemId = "")
    {
        var status = Enum.GetValues(typeof(ItemStatus))
            .Cast<ItemStatus>()
            .Select(s => {
                var attributes = s.GetType()
                    .GetMember(s.ToString())
                    .FirstOrDefault()?
                    .GetCustomAttributes(typeof(DisplayAttribute), false);
                
                var displayAttribute = attributes?.FirstOrDefault() as DisplayAttribute;

                return new SelectListItem
                {
                    Value = ((int)s).ToString(),
                    Text = displayAttribute != null ? displayAttribute.GetName() : s.ToString()
                };
            });
        // No se ordena por Text, para que conserve el orden del ciclo de vida

        var placeholderOption = new SelectListItem
        {
            Value = "",
            Text = placeholder
        };

        ViewBag.Status = new SelectList(status, "Value", "Text", selectedItemId)
            .Prepend(placeholderOption);
    }

    private void LoadDonations (string placeholder = "", string selectedItemId = "")
    {
        var donations = context.Donations
            .Include(d => d.Location)
            .OrderByDescending(d => d.DonatedAt)
            .ThenBy(d => d.Location!.Name)
            .Select(d => new
                {
                    Value = d.Id,
                    Text = $"{d.DonorName} ({d.Location!.Name} {d.DonatedAt.ToString("dd-MM-yyyy")})"
                })
            .ToList();

        var placeholderOption = new SelectListItem
        {
            Value = "",
            Text = placeholder
        };

        ViewBag.Donations = new SelectList(donations, "Value", "Text", selectedItemId)
            .Prepend(placeholderOption);
    }

    private void LoadLocations (string placeholder = "", string selectedItemId = "")
    {
        var locations = context.Locations
            .Where(l => l.IsActive)
            .OrderBy(l => l.Name)
            .ToList();

        var placeholderOption = new SelectListItem
        {
            Value = "",
            Text = placeholder
        };

        ViewBag.Locations = new SelectList(locations, "Id", "Name", selectedItemId)
            .Prepend(placeholderOption);
    }

}
