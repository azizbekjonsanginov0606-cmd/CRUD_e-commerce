using Domain.Models;
using Infrastructure.Services;
using Infrastructure.Interfaces;


IUser userService = new UserService();
ICategory categoryService = new CategoryService();
IProduct productService = new ProductService();
IOrder orderService = new OrderService();
IAnalyticsService analyticsService = new AnalyticsService();

while (true)
{
    Console.Clear();
    Console.WriteLine("╔══════════════════════════════════════╗");
    Console.WriteLine("║     МАҒОЗАИ ИНТЕРНЕТӢ (CRUD)         ║");
    Console.WriteLine("╠══════════════════════════════════════╣");
    Console.WriteLine("║  1. истифодабарандагон               ║");
    Console.WriteLine("║  2. категорияҳо                      ║");
    Console.WriteLine("║  3. маҳсулот                         ║");
    Console.WriteLine("║  4. фармоишҳо                        ║");
    Console.WriteLine("║  5. Таҳлил                           ║");
    Console.WriteLine("║  0. Баромад                          ║");
    Console.WriteLine("╚══════════════════════════════════════╝");
    Console.Write("\nБахшро интихоб кунед: ");

    var choice = Console.ReadLine();

    try
    {
        switch (choice)
        {
            case "1": UsersMenu(); break;
            case "2": CategoriesMenu(); break;
            case "3": ProductsMenu(); break;
            case "4": OrdersMenu(); break;
            case "5": AnalyticsMenu(); break;
            case "0": return;
            default: Console.WriteLine("Интихоби нодуруст!"); break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"\nХатогӣ: {ex.Message}");
    }

    Console.WriteLine("\nБарои идома додан тугмаи дилхоҳро пахш кунед...");
    Console.ReadKey();

    void UsersMenu()
    {
        Console.WriteLine("=== ИСТИФОДАБАРАНДАГОН ===");
        Console.WriteLine("1. Илова кардан");
        Console.WriteLine("2. Намоиши ҳама");
        Console.WriteLine("3. Ёфтан аз рӯи ID");
        Console.WriteLine("4. Навсозӣ кардан");
        Console.WriteLine("5. Нест кардан");
        Console.Write("Интихоб: ");

        switch (Console.ReadLine())
        {
            case "1":
                var user = new User();
                Console.Write("Ному насаб: "); user.FullName = Console.ReadLine()!;
                Console.Write("Email: "); user.Email = Console.ReadLine()!;
                Console.Write("Рақами телефон: "); user.Phone = Console.ReadLine()!;
                Console.Write("Суроға: "); user.Address = Console.ReadLine()!;
                userService.AddUser(user);
                break;

            case "2":
                var users = userService.GetAllUsers();
                foreach (var u in users)
                    Console.WriteLine($"{u.Id}: {u.FullName} | {u.Email} | {u.Phone}");
                break;

            case "3":
                Console.Write("ID: ");
                var found = userService.GetUserById(int.Parse(Console.ReadLine()!));
                if (found != null)
                    Console.WriteLine($"{found.Id}: {found.FullName}\n{found.Email}\n{found.Phone}\n{found.Address}");
                else
                    Console.WriteLine("Ёфт нашуд!");
                break;

            case "4":
                var upd = new User();
                Console.Write("ID: "); upd.Id = int.Parse(Console.ReadLine()!);
                Console.Write("Ному насаб: "); upd.FullName = Console.ReadLine()!;
                Console.Write("Email: "); upd.Email = Console.ReadLine()!;
                Console.Write("Рақами телефон: "); upd.Phone = Console.ReadLine()!;
                Console.Write("Суроға: "); upd.Address = Console.ReadLine()!;
                userService.UpdateUser(upd);
                break;

            case "5":
                Console.Write("ID барои нест кардан: ");
                userService.DeleteUser(int.Parse(Console.ReadLine()!));
                break;
        }
    }

    void CategoriesMenu()
    {
        Console.WriteLine("=== КАТЕГОРИЯҲО ===");
        Console.WriteLine("1. Илова кардан");
        Console.WriteLine("2. Намоиши ҳама");
        Console.WriteLine("3. Ёфтан аз рӯи ID");
        Console.WriteLine("4. Навсозӣ кардан");
        Console.WriteLine("5. Нест кардан");
        Console.Write("Интихоб: ");

        switch (Console.ReadLine())
        {
            case "1":
                var cat = new Category();
                Console.Write("Ном: "); cat.Name = Console.ReadLine()!;
                Console.Write("Фаъол (true/false): "); cat.IsActive = bool.Parse(Console.ReadLine()!);
                categoryService.AddCategory(cat);
                break;

            case "2":
                var cats = categoryService.GetAllCategorys();
                foreach (var c in cats)
                    Console.WriteLine($"{c.Id}: {c.Name} | Фаъол: {c.IsActive}");
                break;

            case "3":
                Console.Write("ID: ");
                var found = categoryService.GetCategoryById(int.Parse(Console.ReadLine()!));
                if (found != null)
                    Console.WriteLine($"{found.Id}: {found.Name}, Фаъол: {found.IsActive}");
                else
                    Console.WriteLine("Ёфт нашуд!");
                break;

            case "4":
                var upd = new Category();
                Console.Write("ID: "); upd.Id = int.Parse(Console.ReadLine()!);
                Console.Write("Ном: "); upd.Name = Console.ReadLine()!;
                Console.Write("Фаъол (true/false): "); upd.IsActive = bool.Parse(Console.ReadLine()!);
                categoryService.UpdateCategory(upd);
                break;

            case "5":
                Console.Write("ID барои нест кардан: ");
                categoryService.DeleteCategory(int.Parse(Console.ReadLine()!));
                break;
        }
    }

    void ProductsMenu()
    {
        Console.WriteLine("=== МАҲСУЛОТ ===");
        Console.WriteLine("1. Илова кардан");
        Console.WriteLine("2. Намоиши ҳама");
        Console.WriteLine("3. Ёфтан аз рӯи ID");
        Console.WriteLine("4. Навсозӣ кардан");
        Console.WriteLine("5. Нест кардан");
        Console.Write("Интихоб: ");

        switch (Console.ReadLine())
        {
            case "1":
                var prod = new Product();
                Console.Write("ID категория: "); prod.CategoryId = int.Parse(Console.ReadLine()!);
                Console.Write("Ном: "); prod.Name = Console.ReadLine()!;
                Console.Write("Тавсиф: "); prod.Description = Console.ReadLine()!;
                Console.Write("Нарх: "); prod.Price = decimal.Parse(Console.ReadLine()!);
                Console.Write("Миқдор: "); prod.Quantity = int.Parse(Console.ReadLine()!);
                productService.AddProduct(prod);
                break;

            case "2":
                var prods = productService.GetAllProducts();
                foreach (var p in prods)
                    Console.WriteLine($"{p.Id}: {p.Name} | Нарх: {p.Price:C} | Боқимонда: {p.Quantity}");
                break;

            case "3":
                Console.Write("ID: ");
                var found = productService.GetProductById(int.Parse(Console.ReadLine()!));
                if (found != null)
                    Console.WriteLine($"{found.Id}: {found.Name}\n{found.Description}\nНарх: {found.Price:C}\nБоқимонда: {found.Quantity}");
                else
                    Console.WriteLine("Ёфт нашуд!");
                break;

            case "4":
                var upd = new Product();
                Console.Write("ID: "); upd.Id = int.Parse(Console.ReadLine()!);
                Console.Write("ID категория: "); upd.CategoryId = int.Parse(Console.ReadLine()!);
                Console.Write("Ном: "); upd.Name = Console.ReadLine()!;
                Console.Write("Тавсиф: "); upd.Description = Console.ReadLine()!;
                Console.Write("Нарх: "); upd.Price = decimal.Parse(Console.ReadLine()!);
                Console.Write("Миқдор: "); upd.Quantity = int.Parse(Console.ReadLine()!);
                productService.UpdateProduct(upd);
                break;

            case "5":
                Console.Write("ID барои нест кардан: ");
                productService.DeleteProduct(int.Parse(Console.ReadLine()!));
                break;
        }
    }

    void OrdersMenu()
    {
        Console.WriteLine("=== ФАРМОИШҲО ===");
        Console.WriteLine("1. Эҷод кардани фармоиш");
        Console.WriteLine("2. Намоиши ҳама");
        Console.WriteLine("3. Ёфтан аз рӯи ID");
        Console.WriteLine("4. Навсозии ҳолат");
        Console.WriteLine("5. Нест кардан");
        Console.Write("Интихоб: ");

        switch (Console.ReadLine())
        {
            case "1":
                var order = new Order();
                Console.Write("ID истифодабаранда: ");
                order.UserId = int.Parse(Console.ReadLine()!);

                var items = new List<OrderItem>();
                Console.WriteLine("Маҳсулот илова кунед (барои анҷом 0 ворид кунед):");

                while (true)
                {
                    Console.Write("ID маҳсулот: ");
                    var prodId = int.Parse(Console.ReadLine()!);
                    if (prodId == 0) break;

                    Console.Write("Миқдор: ");
                    var qty = int.Parse(Console.ReadLine()!);

                    items.Add(new OrderItem { ProductId = prodId, Quantity = qty });
                }

                orderService.CreateOrder(order, items);
                break;

            case "2":
                var orders = orderService.GetAllOrders();
                foreach (var o in orders)
                    Console.WriteLine($"#{o.Id} | Истифодабаранда: {o.UserId} | Маблағ: {o.TotalAmount:C} | Ҳолат: {o.Status} | Санаи таъсис: {o.CreatedAt:dd.MM.yyyy}");
                break;

            case "3":
                Console.Write("ID: ");
                var found = orderService.GetOrderById(int.Parse(Console.ReadLine()!));
                if (found != null)
                    Console.WriteLine($"#{found.Id}\nИстифодабаранда: {found.UserId}\nМаблағ: {found.TotalAmount:C}\nҲолат: {found.Status}\nСанаи таъсис: {found.CreatedAt}\nСанаи таҳвил: {found.DeliveredAt}");
                else
                    Console.WriteLine("Ёфт нашуд!");
                break;

            case "4":
                Console.Write("ID фармоиш: ");
                var ordId = int.Parse(Console.ReadLine()!);
                Console.WriteLine("Ҳолатҳо: 0 - Интизорӣ, 1 - Дар роҳ, 2 - Таҳвил шуд");
                Console.Write("Ҳолати нав: ");
                var status = int.Parse(Console.ReadLine()!);
                orderService.UpdateOrderStatus(ordId, status);
                break;

            case "5":
                Console.Write("ID барои нест кардан: ");
                orderService.DeleteOrder(int.Parse(Console.ReadLine()!));
                break;
        }
    }

    void AnalyticsMenu()
    {
        Console.WriteLine("=== ТАҲЛИЛ ===");
        Console.WriteLine("1. 5 маҳсулоти серфурӯш");
        Console.WriteLine("2. Даромади умумӣ");
        Console.WriteLine("3. Истифодабарандагони беҳтарин аз рӯи шумораи фармоишҳо");
        Console.WriteLine("4. Категорияҳо аз рӯи даромад");
        Console.WriteLine("5. Маҳсулот бо захираи кам");
        Console.Write("Интихоб: ");

        switch (Console.ReadLine())
        {
            case "1": analyticsService.GetTop5Products(); break;
            case "2": analyticsService.GetTotalRevenue(); break;
            case "3": analyticsService.GetTopUsers(); break;
            case "4": analyticsService.GetTopCategories(); break;
            case "5": analyticsService.GetLowStockProducts(); break;
        }
    }
}