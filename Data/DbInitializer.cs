using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using G1AspNet.Models;
using G1AspNet.Enums;
using System.Globalization;

namespace G1AspNet.Data;

/// <summary>Recrea la base de datos desde las entidades y prepara roles y cuentas demo.</summary>
public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        // Proyecto de clase sin migraciones: la base se borra y se vuelve a crear
        // desde las entidades en cada arranque (como create-drop con H2 en Spring).
        await context.Database.EnsureDeletedAsync();
        await context.Database.EnsureCreatedAsync();

        var configuration = services.GetRequiredService<IConfiguration>();
        if (!configuration.GetValue("SeedData:Enabled", true))
        {
            return;
        }

        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        await EnsureRoleAsync(roleManager, RoleNames.User);
        await EnsureRoleAsync(roleManager, RoleNames.Admin);

        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        await EnsureUserAsync(
            userManager,
            username: "admin",
            email: "admin@g1.local",
            displayName: "Ezequiel Ochoa",
            password: "Admin123!",
            role: RoleNames.Admin);
        await EnsureUserAsync(
            userManager,
            username: "user",
            email: "user@g1.local",
            displayName: "Mirian Neira",
            password: "User123!",
            role: RoleNames.User);
        await EnsureUserAsync(
            userManager,
            username: "user2",
            email: "user2@g1.local",
            displayName: "María García",
            password: "User123!",
            role: RoleNames.User);
        await EnsureUserAsync(
            userManager,
            username: "user3",
            email: "user3@g1.local",
            displayName: "Carlos López",
            password: "User123!",
            role: RoleNames.User);
        await EnsureUserAsync(
            userManager,
            username: "user4",
            email: "user4@g1.local",
            displayName: "Laura Martínez",
            password: "User123!",
            role: RoleNames.User);

        // -----------------------------------------
        // 1. CATEGORÍAS
        // -----------------------------------------

        if (!await context.Categories.AnyAsync())
        {
            context.Categories.AddRange(
                new Category
                {
                    Name = "Pantalones",
                    Description = "Pantalones de vestir y formales para entrevistas y trabajo de oficina.",
                    // ImageFileName = "/images/categories/Pantalones_categoria.png"
                    ImageFileName = "/images/dataBaseImages/pantalones.webp"
                },
                new Category
                {
                    Name = "Camisas",
                    Description = "Camisas de manga larga o corta, clásicas y de vestir.",
                    // ImageFileName = "/images/categories/Camisa_categoria.png"
                    ImageFileName = "/images/dataBaseImages/camisas.webp"
                },
                new Category
                {
                    Name = "Camisetas",
                    Description = "Camisetas básicas de manga corta para el día a día.",
                    // ImageFileName = "/images/categories/Camiseta_categoria.png"
                    ImageFileName = "/images/dataBaseImages/camisetas.webp"
                },
                new Category
                {
                    Name = "Polos",
                    Description = "Polos de estilo profesional informal, ideales para entornos de oficina relajados.",
                    // ImageFileName = "/images/categories/Polo_categoria.png"
                    ImageFileName = "/images/dataBaseImages/polos.webp"
                },
                new Category
                {
                    Name = "Americanas",
                    Description = "Americanas y chaquetas de traje para entrevistas, reuniones y ocasiones formales.",
                    // ImageFileName = "/images/categories/Americana_categoria.png"
                    ImageFileName = "/images/dataBaseImages/americanas.webp"
                },
                new Category
                {
                    Name = "Calzado",
                    Description = "Zapatos formales y de vestir en buen estado.",
                    // ImageFileName = "/images/categories/Calzado_categoria.png"
                    ImageFileName = "/images/dataBaseImages/calzado.webp"
                },
                new Category
                {
                    Name = "Accesorios",
                    Description = "Complementos como cinturones, corbatas y bufandas para completar el conjunto.",
                    // ImageFileName = "/images/categories/Accesorios_categoria.png"
                    ImageFileName = "/images/dataBaseImages/accesorios.webp"
                }
            );
            await context.SaveChangesAsync();
        }

        // -----------------------------------------
        // 2. UBICACIONES
        // -----------------------------------------

        if (!await context.Locations.AnyAsync())
        {
            context.Locations.AddRange(
                new Location
                {
                    Name = "Oficina Madrid",
                    Address = "Calle Principe de Vergara 108",
                    City = "Madrid",
                    PostalCode = "28001",
                    Phone = "917004920",
                    OpeningHours = "Lunes a jueves: 09:00-18:00, Viernes de 09:00-16:00",
                    IsActive = true
                },
                new Location
                {
                    Name = "Oficina Barcelona",
                    Address = "Carrer de Mallorca 200",
                    City = "Barcelona",
                    PostalCode = "08008",
                    Phone = "930123456",
                    OpeningHours = "Lunes a viernes: 09:00-14:00",
                    IsActive = true
                },
                new Location
                {
                    Name = "Oficina Valencia",
                    Address = "Calle Colón 30",
                    City = "Valencia",
                    PostalCode = "46004",
                    Phone = "960123456",
                    OpeningHours = "Lunes a viernes: 09:00-14:00",
                    IsActive = true
                }
            );

            await context.SaveChangesAsync();
        }

        // -----------------------------------------
        // 3. DONACIONES
        // -----------------------------------------

        if (!await context.Donations.AnyAsync())
        {
            var madrid = await context.Locations.SingleAsync(l => l.Name == "Oficina Madrid");
            var barcelona = await context.Locations.SingleAsync(l => l.Name == "Oficina Barcelona");
            var valencia = await context.Locations.SingleAsync(l => l.Name == "Oficina Valencia");

            context.Donations.AddRange(
                new Donation
                {
                    DonorName = "Maria del Olmo",
                    DonorEmail = "Dolmo@example.com",
                    DonatedAt = new DateTime(2026, 2, 2),
                    Notes = "Donación de ropa poco utilizada",
                    Location = barcelona
                },
                new Donation
                {
                    DonorName = "Alan Sastre",
                    DonorEmail = "alan.sastre@example.com",
                    DonatedAt = new DateTime(2026, 3, 3),
                    Notes = "Ropa de oficina en buen estado",
                    Location = valencia
                },
                new Donation
                {
                    DonorName = "Elena Del Bosque",
                    DonorEmail = "elena.delbosque@example.com",
                    DonatedAt = new DateTime(2026, 1, 1),
                    Notes = "Donación de ropa formal",
                    Location = madrid
                },
                new Donation
                {
                    DonorName = "María García",
                    DonorEmail = "maria.garcia@example.com",
                    DonatedAt = new DateTime(2026, 4, 4),
                    Notes = "Ropa de oficina, revisar",
                    Location = madrid
                },
                new Donation
                {
                    DonorName = "Lucía Cuesta",
                    DonorEmail = "lucia.cuesta@example.com",
                    DonatedAt = new DateTime(2026, 5, 5),
                    Notes = "Dona ropa variada, hay prendas que no valen, llevarlas a Cruz Roja",
                    Location = barcelona
                },
                new Donation
                {
                    DonorName = "Armando Segura",
                    DonorEmail = "armando.segura@example.com",
                    DonatedAt = new DateTime(2026, 6, 6),
                    Notes = "Ropa en perfecto estado",
                    Location = valencia
                },
                new Donation
                {
                    DonorName = "Dolores Barriga",
                    DonorEmail = "dolores.barriga@example.com",
                    DonatedAt = new DateTime(2026, 7, 7),
                    Notes = "Casi todo en perfecto estado, una chaqueta hay que mandarla a remendar",
                    Location = madrid
                },
                new Donation
                {
                    DonorName = "Elsa Paterna",
                    DonorEmail = "elsa.paterna@example.com",
                    DonatedAt = new DateTime(2026, 8, 8),
                    Notes = "Ropa principalmente blanca y azul, toda recién salida de la lavandería, directa al armario",
                    Location = barcelona
                },
                new Donation
                {
                    DonorName = "Mario Netas",
                    DonorEmail = "mario.netas@example.com",
                    DonatedAt = new DateTime(2026, 9, 9),
                    Notes = "Ropa en perfecto estado, se le ha colado un traje de muñeco, llamar para devolvérselo",
                    Location = valencia
                },
                new Donation
                {
                    DonorName = "Susana Ortega",
                    DonorEmail = "susana.ortega@example.com",
                    DonatedAt = new DateTime(2026, 10, 10),
                    Notes = "Ropa bastante gastada, revisar",
                    Location = madrid
                },
                new Donation
                {
                    DonorName = "Clara Montes",
                    DonorEmail = "clara.montes@example.com",
                    DonatedAt = new DateTime(2026, 11, 2),
                    Notes = "Ropa formal de mujer, en muy buen estado.",
                    Location = madrid
                },
                new Donation
                {
                    DonorName = "Roberto Vidal",
                    DonorEmail = "roberto.vidal@example.com",
                    DonatedAt = new DateTime(2026, 11, 5),
                    Notes = "Trajes y camisas para entrevistas de trabajo.",
                    Location = barcelona
                },
                new Donation
                {
                    DonorName = "Laura Campos",
                    DonorEmail = "laura.campos@example.com",
                    DonatedAt = new DateTime(2026, 11, 10),
                    Notes = "Prendas variadas de oficina.",
                    Location = valencia
                },
                new Donation
                {
                    DonorName = "Daniel Romero",
                    DonorEmail = "daniel.romero@example.com",
                    DonatedAt = new DateTime(2026, 11, 15),
                    Notes = "Calzado formal y pantalones de vestir.",
                    Location = madrid
                },
                new Donation
                {
                    DonorName = "Marta Fuentes",
                    DonorEmail = "marta.fuentes@example.com",
                    DonatedAt = new DateTime(2026, 11, 20),
                    Notes = "Ropa de oficina revisada y lista para utilizar.",
                    Location = barcelona
                }
            );
            await context.SaveChangesAsync();
        }

        // -----------------------------------------
        // 4. PRENDAS
        // -----------------------------------------

        if (!await context.ClothingItems.AnyAsync())
        {
            var madrid = await context.Locations.SingleAsync(l => l.Name == "Oficina Madrid");
            var barcelona = await context.Locations.SingleAsync(l => l.Name == "Oficina Barcelona");
            var valencia = await context.Locations.SingleAsync(l => l.Name == "Oficina Valencia");

            var camisas = await context.Categories.SingleAsync(c => c.Name == "Camisas");
            var pantalones = await context.Categories.SingleAsync(c => c.Name == "Pantalones");
            var americanas = await context.Categories.SingleAsync(c => c.Name == "Americanas");
            var calzado = await context.Categories.SingleAsync(c => c.Name == "Calzado");
            var polos = await context.Categories.SingleAsync(c => c.Name == "Polos");
            var camisetas = await context.Categories.SingleAsync(c => c.Name == "Camisetas");
            var accesorios = await context.Categories.SingleAsync(c => c.Name == "Accesorios");

            var donacionMaria = await context.Donations.SingleAsync(d => d.DonorName == "Maria del Olmo");
            var donacionAlan = await context.Donations.SingleAsync(d => d.DonorName == "Alan Sastre");
            var donacionElena = await context.Donations.SingleAsync(d => d.DonorName == "Elena Del Bosque");
            var donacionMariaGracia = await context.Donations.SingleAsync(d => d.DonorName == "María García");
            var donacionLuz = await context.Donations.SingleAsync(d => d.DonorName == "Lucía Cuesta");
            var donacionArmando = await context.Donations.SingleAsync(d => d.DonorName == "Armando Segura");
            var donacionDolores = await context.Donations.SingleAsync(d => d.DonorName == "Dolores Barriga");
            var donacionElsa = await context.Donations.SingleAsync(d => d.DonorName == "Elsa Paterna");
            var donacionMario = await context.Donations.SingleAsync(d => d.DonorName == "Mario Netas");
            var donacionSusana = await context.Donations.SingleAsync(d => d.DonorName == "Susana Ortega");
            var donacionClara = await context.Donations.SingleAsync(d => d.DonorName == "Clara Montes");
            var donacionRoberto = await context.Donations.SingleAsync(d => d.DonorName == "Roberto Vidal");
            var donacionLaura = await context.Donations.SingleAsync(d => d.DonorName == "Laura Campos");
            var donacionDaniel = await context.Donations.SingleAsync(d => d.DonorName == "Daniel Romero");
            var donacionMarta = await context.Donations.SingleAsync(d => d.DonorName == "Marta Fuentes");

            context.ClothingItems.AddRange(
                new ClothingItem
                {
                    Name = "Camisa blanca",
                    Description = "Camisa formal de manga larga.",
                    Color = ClothingColor.White,
                    Material = ClothingMaterial.Cotton,
                    SizeType = SizeType.Letter,
                    Size = "M",
                    Condition = ItemCondition.LikeNew,
                    Status = ItemStatus.Available,
                    Category = camisas,
                    Location = barcelona,
                    Donation = donacionMaria,
                    ImageFileName = "/images/dataBaseImages/CamisaBlanca.jpeg"

                },
                new ClothingItem
                {
                    Name = "Camisa azul",
                    Description = "Camisa de vestir azul claro.",
                    Color = ClothingColor.Blue,
                    Material = ClothingMaterial.Cotton,
                    SizeType = SizeType.Letter,
                    Size = "L",
                    Condition = ItemCondition.Good,
                    Status = ItemStatus.Available,
                    Category = camisas,
                    Location = valencia,
                    Donation = donacionAlan,
                    ImageFileName = "/images/dataBaseImages/CamisaAzul.jpeg"
                },
                new ClothingItem
                {
                    Name = "Pantalón negro",
                    Description = "Pantalón de vestir clásico.",
                    Color = ClothingColor.Black,
                    Material = ClothingMaterial.Polyester,
                    SizeType = SizeType.Numeric,
                    Size = "42",
                    Condition = ItemCondition.LikeNew,
                    Status = ItemStatus.Available,
                    Category = pantalones,
                    Location = valencia,
                    Donation = donacionAlan,
                    ImageFileName = "/images/dataBaseImages/PantalónNegro.jpeg"
                },
                new ClothingItem
                {
                    Name = "Americana gris",
                    Description = "Americana de traje en buen estado.",
                    Color = ClothingColor.Grey,
                    Material = ClothingMaterial.Wool,
                    SizeType = SizeType.Letter,
                    Size = "M",
                    Condition = ItemCondition.LikeNew,
                    Status = ItemStatus.Available,
                    Category = americanas,
                    Location = madrid,
                    Donation = donacionMaria,
                    ImageFileName = "/images/dataBaseImages/AmericanaGris.jpeg"
                },
                new ClothingItem
                {
                    Name = "Zapatos negros",
                    Description = "Zapatos formales de piel.",
                    Color = ClothingColor.Black,
                    Material = ClothingMaterial.Leather,
                    SizeType = SizeType.Shoe,
                    Size = "42",
                    Condition = ItemCondition.Good,
                    Status = ItemStatus.Available,
                    Category = calzado,
                    Location = madrid,
                    Donation = null,
                    ImageFileName = "/images/dataBaseImages/ZapatosNegros.jpeg"
                },
                new ClothingItem
                {
                    Name = "Camisa blanca de mujer",
                    Description = "Camisa formal de manga larga con cuello clásico.",
                    Color = ClothingColor.White,
                    Material = ClothingMaterial.Cotton,
                    SizeType = SizeType.Letter,
                    Size = "S",
                    Condition = ItemCondition.LikeNew,
                    Status = ItemStatus.Available,
                    Category = camisas,
                    Location = madrid,
                    Donation = donacionClara,
                    ImageFileName = "/images/dataBaseImages/CamisaBlancaDeMujer.jpeg"
                },
                new ClothingItem
                {
                    Name = "Pantalón azul marino",
                    Description = "Pantalón de vestir recto para oficina.",
                    Color = ClothingColor.Blue,
                    Material = ClothingMaterial.Polyester,
                    SizeType = SizeType.Numeric,
                    Size = "40",
                    Condition = ItemCondition.Good,
                    Status = ItemStatus.Available,
                    Category = pantalones,
                    Location = madrid,
                    Donation = donacionClara,
                    ImageFileName = "/images/dataBaseImages/PantalónAzulMarino.jpeg"
                },
                new ClothingItem
                {
                    Name = "Americana negra de Roberto",
                    Description = "Americana formal para entrevistas y reuniones.",
                    Color = ClothingColor.Black,
                    Material = ClothingMaterial.Wool,
                    SizeType = SizeType.Letter,
                    Size = "L",
                    Condition = ItemCondition.LikeNew,
                    Status = ItemStatus.Available,
                    Category = americanas,
                    Location = barcelona,
                    Donation = donacionRoberto,
                    ImageFileName = "/images/dataBaseImages/AmericanaNegraDeRoberto.jpeg"
                },
                new ClothingItem
                {
                    Name = "Camisa azul de vestir",
                    Description = "Camisa de vestir de manga larga.",
                    Color = ClothingColor.Blue,
                    Material = ClothingMaterial.Cotton,
                    SizeType = SizeType.Letter,
                    Size = "M",
                    Condition = ItemCondition.Good,
                    Status = ItemStatus.Available,
                    Category = camisas,
                    Location = barcelona,
                    Donation = donacionRoberto,
                    ImageFileName = "/images/dataBaseImages/CamisaAzulDeVestir.jpeg"
                },
                new ClothingItem
                {
                    Name = "Polo blanco",
                    Description = "Polo de manga corta para un estilo profesional informal.",
                    Color = ClothingColor.White,
                    Material = ClothingMaterial.Cotton,
                    SizeType = SizeType.Letter,
                    Size = "M",
                    Condition = ItemCondition.LikeNew,
                    Status = ItemStatus.Available,
                    Category = polos,
                    Location = valencia,
                    Donation = donacionLaura,
                    ImageFileName = "/images/dataBaseImages/PoloBlanco.jpeg"
                },
                new ClothingItem
                {
                    Name = "Camiseta gris",
                    Description = "Camiseta básica de manga corta.",
                    Color = ClothingColor.Grey,
                    Material = ClothingMaterial.Cotton,
                    SizeType = SizeType.Letter,
                    Size = "L",
                    Condition = ItemCondition.Good,
                    Status = ItemStatus.Available,
                    Category = camisetas,
                    Location = valencia,
                    Donation = donacionLaura,
                    ImageFileName = "/images/dataBaseImages/CamisetaGris.jpeg"
                },
                new ClothingItem
                {
                    Name = "Pantalón negro de vestir",
                    Description = "Pantalón formal de corte clásico.",
                    Color = ClothingColor.Black,
                    Material = ClothingMaterial.Polyester,
                    SizeType = SizeType.Numeric,
                    Size = "44",
                    Condition = ItemCondition.LikeNew,
                    Status = ItemStatus.Available,
                    Category = pantalones,
                    Location = madrid,
                    Donation = donacionDaniel,
                    ImageFileName = "/images/dataBaseImages/PantalónNegroDeVestir.jpeg"
                },
                new ClothingItem
                {
                    Name = "Zapatos marrones",
                    Description = "Calzado formal para ocasiones profesionales.",
                    Color = ClothingColor.Brown,
                    Material = ClothingMaterial.Leather,
                    SizeType = SizeType.Shoe,
                    Size = "43",
                    Condition = ItemCondition.Good,
                    Status = ItemStatus.Available,
                    Category = calzado,
                    Location = madrid,
                    Donation = donacionDaniel,
                    ImageFileName = "/images/dataBaseImages/ZapatosMarrones.jpeg"                    
                },
                new ClothingItem
                {
                    Name = "Camisa blanca clásica de Marta",
                    Description = "Camisa formal de algodón con botones.",
                    Color = ClothingColor.White,
                    Material = ClothingMaterial.Cotton,
                    SizeType = SizeType.Letter,
                    Size = "XL",
                    Condition = ItemCondition.Good,
                    Status = ItemStatus.Available,
                    Category = camisas,
                    Location = barcelona,
                    Donation = donacionMarta,
                    ImageFileName = "/images/dataBaseImages/CamisaBlancaClásicaDeMarta.jpeg"
                },
                new ClothingItem
                {
                    Name = "Americana gris oscuro",
                    Description = "Americana de corte moderno para oficina.",
                    Color = ClothingColor.Grey,
                    Material = ClothingMaterial.Wool,
                    SizeType = SizeType.Letter,
                    Size = "M",
                    Condition = ItemCondition.Good,
                    Status = ItemStatus.Available,
                    Category = americanas,
                    Location = barcelona,
                    Donation = donacionMarta,
                    ImageFileName = "/images/dataBaseImages/AmericanaGrisOscuro.jpeg"
                },
                new ClothingItem
                {
                    Name = "Camisa azul marino de Elena",
                    Description = "Camisa formal de manga larga.",
                    Color = ClothingColor.Blue,
                    Material = ClothingMaterial.Cotton,
                    SizeType = SizeType.Letter,
                    Size = "M",
                    Condition = ItemCondition.Good,
                    Status = ItemStatus.Available,
                    Category = camisas,
                    Location = madrid,
                    Donation = donacionElena,
                    ImageFileName = "/images/dataBaseImages/CamisaAzulMarinoDeElena.jpeg"
                },
                new ClothingItem
                {
                    Name = "Pantalón gris",
                    Description = "Pantalón de vestir de corte recto.",
                    Color = ClothingColor.Grey,
                    Material = ClothingMaterial.Polyester,
                    SizeType = SizeType.Numeric,
                    Size = "40",
                    Condition = ItemCondition.Good,
                    Status = ItemStatus.Available,
                    Category = pantalones,
                    Location = madrid,
                    Donation = donacionMariaGracia,
                    ImageFileName = "/images/dataBaseImages/PantalónGris.jpeg"
                },
                new ClothingItem
                {
                    Name = "Americana azul",
                    Description = "Americana formal para entrevistas.",
                    Color = ClothingColor.Blue,
                    Material = ClothingMaterial.Wool,
                    SizeType = SizeType.Letter,
                    Size = "L",
                    Condition = ItemCondition.LikeNew,
                    Status = ItemStatus.Available,
                    Category = americanas,
                    Location = barcelona,
                    Donation = donacionLuz,
                    ImageFileName = "/images/dataBaseImages/AmericanaAzul.jpeg"
                },
                new ClothingItem
                {
                    Name = "Zapatos de vestir",
                    Description = "Zapatos formales de piel.",
                    Color = ClothingColor.Black,
                    Material = ClothingMaterial.Leather,
                    SizeType = SizeType.Shoe,
                    Size = "43",
                    Condition = ItemCondition.Good,
                    Status = ItemStatus.Available,
                    Category = calzado,
                    Location = valencia,
                    Donation = donacionArmando,
                    ImageFileName = "/images/dataBaseImages/ZapatosDeVestir.jpeg"
                },
                new ClothingItem
                {
                    Name = "Camisa blanca clásica de Dolores",
                    Description = "Camisa de vestir de algodón.",
                    Color = ClothingColor.White,
                    Material = ClothingMaterial.Cotton,
                    SizeType = SizeType.Letter,
                    Size = "XL",
                    Condition = ItemCondition.Good,
                    Status = ItemStatus.Available,
                    Category = camisas,
                    Location = madrid,
                    Donation = donacionDolores,
                    ImageFileName = "/images/dataBaseImages/CamisaBlancaClásicaDeDolores.jpeg"
                },
                new ClothingItem
                {
                    Name = "Pantalón azul",
                    Description = "Pantalón formal para oficina.",
                    Color = ClothingColor.Blue,
                    Material = ClothingMaterial.Polyester,
                    SizeType = SizeType.Numeric,
                    Size = "42",
                    Condition = ItemCondition.LikeNew,
                    Status = ItemStatus.Available,
                    Category = pantalones,
                    Location = barcelona,
                    Donation = donacionElsa,
                    ImageFileName = "/images/dataBaseImages/PantalónAzul.jpeg"
                },
                new ClothingItem
                {
                    Name = "Americana negra de Mario",
                    Description = "Americana de traje en buen estado.",
                    Color = ClothingColor.Black,
                    Material = ClothingMaterial.Wool,
                    SizeType = SizeType.Letter,
                    Size = "M",
                    Condition = ItemCondition.Good,
                    Status = ItemStatus.Available,
                    Category = americanas,
                    Location = valencia,
                    Donation = donacionMario,
                    ImageFileName = "/images/dataBaseImages/AmericanaNegraDeMario.jpeg"
                },
                new ClothingItem
                {
                    Name = "Camisa gris",
                    Description = "Camisa formal de manga larga.",
                    Color = ClothingColor.Grey,
                    Material = ClothingMaterial.Cotton,
                    SizeType = SizeType.Letter,
                    Size = "L",
                    Condition = ItemCondition.Good,
                    Status = ItemStatus.Available,
                    Category = camisas,
                    Location = madrid,
                    Donation = donacionSusana,
                    ImageFileName = "/images/dataBaseImages/CamisaGris.jpeg"
                },

                // ---- Accesorios ----
                new ClothingItem
                {
                    Name = "Cinturón de cuero negro",
                    Description = "Cinturón de vestir de piel con hebilla plateada.",
                    Color = ClothingColor.Black,
                    Material = ClothingMaterial.Leather,
                    SizeType = SizeType.Numeric,
                    Size = "95",
                    Condition = ItemCondition.Good,
                    Status = ItemStatus.Available,
                    Category = accesorios,
                    Location = madrid,
                    Donation = donacionDaniel,
                    ImageFileName = "/images/dataBaseImages/CinturónDeCueroNegro.jpeg"
                },
                new ClothingItem
                {
                    Name = "Corbata azul",
                    Description = "Corbata lisa para entrevistas y reuniones formales.",
                    Color = ClothingColor.Blue,
                    Material = ClothingMaterial.Polyester,
                    SizeType = SizeType.Letter,
                    Size = "M",
                    Condition = ItemCondition.LikeNew,
                    Status = ItemStatus.Available,
                    Category = accesorios,
                    Location = barcelona,
                    Donation = donacionRoberto,
                    ImageFileName = "/images/dataBaseImages/CorbataAzul.jpeg"
                },
                new ClothingItem
                {
                    Name = "Bufanda gris de lana",
                    Description = "Bufanda de lana suave, perfecta para el invierno.",
                    Color = ClothingColor.Grey,
                    Material = ClothingMaterial.Wool,
                    SizeType = SizeType.Letter,
                    Size = "M",
                    Condition = ItemCondition.Good,
                    Status = ItemStatus.Available,
                    Category = accesorios,
                    Location = valencia,
                    Donation = donacionLaura,
                    ImageFileName = "/images/dataBaseImages/BufandaGrisDeLana.jpeg"
                }
            );

            await context.SaveChangesAsync();
        }

        // -----------------------------------------
        // 5. RESERVAS
        // -----------------------------------------
        // Fechas relativas a hoy para que siempre haya reservas vencidas
        // (para probar Expire()) y vigentes, sin importar cuándo se arranque la app.

        if (!await context.Reservations.AnyAsync())
        {
            var hoy = DateTime.Today;

            var demoUser = await userManager.FindByNameAsync("user");
            var demoUser2 = await userManager.FindByNameAsync("user2");
            var demoUser3 = await userManager.FindByNameAsync("user3");
            var demoUser4 = await userManager.FindByNameAsync("user4");

            var camisaBlanca = await context.ClothingItems.SingleAsync(i => i.Name == "Camisa blanca");
            var pantalonNegro = await context.ClothingItems.SingleAsync(i => i.Name == "Pantalón negro");
            var americanaGris = await context.ClothingItems.SingleAsync(i => i.Name == "Americana gris");
            var poloBlanco = await context.ClothingItems.SingleAsync(i => i.Name == "Polo blanco");
            var americanaNegra = await context.ClothingItems.SingleAsync(i => i.Name == "Americana negra de Roberto");
            var camisetaGris = await context.ClothingItems.SingleAsync(i => i.Name == "Camiseta gris");
            var camisaAzulMarino = await context.ClothingItems.SingleAsync(i => i.Name == "Camisa azul marino de Elena");
            var pantalonGris = await context.ClothingItems.SingleAsync(i => i.Name == "Pantalón gris");
            var zapatosVestir = await context.ClothingItems.SingleAsync(i => i.Name == "Zapatos de vestir");

            poloBlanco.Status = ItemStatus.Reserved;
            americanaNegra.Status = ItemStatus.Reserved;
            camisetaGris.Status = ItemStatus.Delivered;
            camisaBlanca.Status = ItemStatus.Reserved;
            pantalonNegro.Status = ItemStatus.Reserved;
            americanaGris.Status = ItemStatus.Delivered;
            camisaAzulMarino.Status = ItemStatus.Reserved;
            pantalonGris.Status = ItemStatus.Reserved;
            zapatosVestir.Status = ItemStatus.Delivered;

            if (demoUser != null)
            {
                context.Reservations.AddRange(
                    // VENCIDA (Pending)
                    new Reservation
                    {
                        ApplicationUserId = demoUser.Id,
                        ClothingItem = camisaBlanca,
                        Status = ReservationStatus.Pending,
                        CreatedAt = hoy.AddDays(-12),
                        PickupDate = hoy.AddDays(-8),
                        ExpiresAt = hoy.AddDays(-1),
                        Notes = "Reserva para una entrevista de trabajo."
                    },
                    // VIGENTE (Confirmed)
                    new Reservation
                    {
                        ApplicationUserId = demoUser.Id,
                        ClothingItem = pantalonNegro,
                        Status = ReservationStatus.Confirmed,
                        CreatedAt = hoy.AddDays(-3),
                        PickupDate = hoy.AddDays(2),
                        ExpiresAt = hoy.AddDays(5),
                        Notes = "Conjunto para una entrevista presencial."
                    },
                    // RECOGIDA (no debe expirar)
                    new Reservation
                    {
                        ApplicationUserId = demoUser.Id,
                        ClothingItem = americanaGris,
                        Status = ReservationStatus.PickedUp,
                        CreatedAt = hoy.AddDays(-50),
                        PickupDate = hoy.AddDays(-45),
                        ExpiresAt = hoy.AddDays(-38),
                        Notes = "Prenda recogida en la oficina."
                    },
                    // VIGENTE (Pending)
                    new Reservation
                    {
                        ApplicationUserId = demoUser.Id,
                        ClothingItem = poloBlanco,
                        Status = ReservationStatus.Pending,
                        CreatedAt = hoy.AddDays(-2),
                        PickupDate = hoy.AddDays(3),
                        ExpiresAt = hoy.AddDays(7),
                        Notes = "Reserva para una entrevista de trabajo."
                    },
                    // VENCIDA (Confirmed)
                    new Reservation
                    {
                        ApplicationUserId = demoUser.Id,
                        ClothingItem = americanaNegra,
                        Status = ReservationStatus.Confirmed,
                        CreatedAt = hoy.AddDays(-10),
                        PickupDate = hoy.AddDays(-5),
                        ExpiresAt = hoy.AddDays(-2),
                        Notes = "Necesita la americana para una entrevista presencial."
                    },
                    // RECOGIDA (no debe expirar)
                    new Reservation
                    {
                        ApplicationUserId = demoUser.Id,
                        ClothingItem = camisetaGris,
                        Status = ReservationStatus.PickedUp,
                        CreatedAt = hoy.AddDays(-25),
                        PickupDate = hoy.AddDays(-23),
                        ExpiresAt = hoy.AddDays(-16),
                        Notes = "Prenda recogida para una entrevista."
                    }
                );
            }

            if (demoUser2 != null)
            {
                // VIGENTE (Pending)
                context.Reservations.Add(new Reservation
                {
                    ApplicationUserId = demoUser2.Id,
                    ClothingItem = camisaAzulMarino,
                    Status = ReservationStatus.Pending,
                    CreatedAt = hoy.AddDays(-4),
                    PickupDate = hoy.AddDays(4),
                    ExpiresAt = hoy.AddDays(6),
                    Notes = "Reserva para una entrevista de trabajo."
                });
            }

            if (demoUser3 != null)
            {
                // VENCIDA hoy (Confirmed): cubre el caso "<=" de Expire()
                context.Reservations.Add(new Reservation
                {
                    ApplicationUserId = demoUser3.Id,
                    ClothingItem = pantalonGris,
                    Status = ReservationStatus.Confirmed,
                    CreatedAt = hoy.AddDays(-9),
                    PickupDate = hoy.AddDays(-4),
                    ExpiresAt = hoy,
                    Notes = "Reserva para una reunión profesional."
                });
            }

            if (demoUser4 != null)
            {
                // RECOGIDA (no debe expirar)
                context.Reservations.Add(new Reservation
                {
                    ApplicationUserId = demoUser4.Id,
                    ClothingItem = zapatosVestir,
                    Status = ReservationStatus.PickedUp,
                    CreatedAt = hoy.AddDays(-18),
                    PickupDate = hoy.AddDays(-16),
                    ExpiresAt = hoy.AddDays(-9),
                    Notes = "Calzado recogido para una entrevista."
                });
            }

            await context.SaveChangesAsync();
        }

        Console.WriteLine("Datos de demostración comprobados.");
    }

    private static async Task EnsureRoleAsync(RoleManager<IdentityRole> roleManager, string roleName)
    {
        if (!await roleManager.RoleExistsAsync(roleName))
        {
            var result = await roleManager.CreateAsync(new IdentityRole(roleName));
            if (!result.Succeeded)
            {
                throw new InvalidOperationException($"No se pudo crear el rol {roleName}.");
            }
        }
    }

    private static async Task EnsureUserAsync(
        UserManager<ApplicationUser> userManager,
        string username,
        string email,
        string displayName,
        string password,
        string role)
    {
        var user = await userManager.FindByNameAsync(username);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = username,
                Email = email,
                DisplayName = displayName,
                EmailConfirmed = true,
                IsActive = true
            };
            var createResult = await userManager.CreateAsync(user, password);
            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException($"No se pudo crear el usuario demo {username}.");
            }
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            var roleResult = await userManager.AddToRoleAsync(user, role);
            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException($"No se pudo asignar el rol {role} a {username}.");
            }
        }
    }

    // const string DBImagesPath = "/images/dataBaseImages/";
    // private static string? ClothingItemFilePath(string clothingItemName)
    // {
    //     if (string.IsNullOrWhiteSpace(clothingItemName))
    //     {
    //         return null;
    //     }

    //     return $"{DBImagesPath}{CultureInfo.CurrentCulture.TextInfo.ToTitleCase(clothingItemName.ToLower()).Replace(" ", "")}.jpeg";
    // }
}