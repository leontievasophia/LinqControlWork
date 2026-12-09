using LinqControlWork.Library;
using LinqControlWork.Shop;
using LinqControlWork.University;
using LinqControlWork.Clinic;

Console.OutputEncoding = System.Text.Encoding.UTF8;

//// Варіант 1. Бібліотека
//using var library = new LibraryContext();

//Console.WriteLine("БІБЛІОТЕКА");
//Console.WriteLine($"Підключення: {library.Database.CanConnect()}");
//Console.WriteLine($"Авторів: {library.Authors.Count()}");
//Console.WriteLine($"Книг: {library.Books.Count()}");
//Console.WriteLine($"Видач книг: {library.Loans.Count()}");

//Console.WriteLine();

//// Варіант 2. Інтернет-магазин
//using var shop = new ShopContext();

//Console.WriteLine("ІНТЕРНЕТ-МАГАЗИН");
//Console.WriteLine($"Підключення: {shop.Database.CanConnect()}");
//Console.WriteLine($"Покупців: {shop.Customers.Count()}");
//Console.WriteLine($"Товарів: {shop.Products.Count()}");
//Console.WriteLine($"Замовлень: {shop.Orders.Count()}");
//Console.WriteLine($"Позицій замовлень: {shop.OrderItems.Count()}");

//Console.WriteLine();

//// Варіант 3. Університет
//using var university = new UniversityContext();

//Console.WriteLine("УНІВЕРСИТЕТ");
//Console.WriteLine($"Підключення: {university.Database.CanConnect()}");
//Console.WriteLine($"Студентів: {university.Students.Count()}");
//Console.WriteLine($"Курсів: {university.Courses.Count()}");
//Console.WriteLine($"Записів на курси: {university.Enrollments.Count()}");

//Console.WriteLine();

//// Варіант 4. Поліклініка
//using var clinic = new ClinicContext();

//Console.WriteLine("ПОЛІКЛІНІКА");
//Console.WriteLine($"Підключення: {clinic.Database.CanConnect()}");
//Console.WriteLine($"Лікарів: {clinic.Doctors.Count()}");
//Console.WriteLine($"Пацієнтів: {clinic.Patients.Count()}");
//Console.WriteLine($"Прийомів: {clinic.Appointments.Count()}");

//using var db = new LibraryContext();

//Task1(db);
//Task2(db);
//Task3(db, "Поезія", 250);
//Task5(db, 250, 3);
//Task9(db, "Поезія");

//static void Task1(LibraryContext db)
//{
//    var result = db.Books
//        .Where(b => b.Price > 300)
//        .ToList();

//    foreach (var book in result)
//    {
//        Console.WriteLine($"{book.Title} - {book.Price}");
//    }
//}

//static void Task2(LibraryContext db)
//{
//    var result = db.Authors
//        .Where(a => a.Country == "Україна")
//        .ToList();

//    foreach (var author in result)
//    {
//        Console.WriteLine($"{author.Name}-{author.Country}");
//    }
//}

//static void Task3(LibraryContext db, string genre, decimal minPrice)
//{
//    var result = db.Books
//        .Where(b => b.Price > minPrice && b.Genre == genre)
//        .ToList();
//    foreach (var book in result) 
//    {
//        Console.WriteLine($"{book.Title} {book.Price}");
//    }
//}

//static void Task5(LibraryContext db, decimal minPrice, int n)
//{
//    var result = db.Books
//        .Where(b => b.Price > minPrice)
//        .OrderByDescending(b => b.Price)
//        .Take(n)
//        .Select(b => new
//        {
//            b.Title,
//            b.Price
//        })
//        .ToList();

//    foreach (var book in result)
//    {
//        Console.WriteLine($"{book.Title} - {book.Price}");
//    }
//}

//static void Task9(LibraryContext db, string genre)
//{
//    var books = db.Books
//        .Where(b => b.Genre == genre);

//    if (!books.Any())
//    {
//        Console.WriteLine("Книг не знайдено");
//        return;
//    }

//    var count = books.Count();
//    var sum = books.Sum(b => b.Price);
//    var avg = books.Average(b => b.Price);
//    var min = books.Min(b => b.Price);
//    var max = books.Max(b => b.Price);

//    Console.WriteLine($"Кількість: {count}");
//    Console.WriteLine($"Сума: {sum}");
//    Console.WriteLine($"Середня ціна: {avg}");
//    Console.WriteLine($"Мінімальна ціна: {min}");
//    Console.WriteLine($"Максимальна ціна: {max}");
//}
////Для кожного жанру вивести його назву, кількість книг та середню ціну
//static void Task10(LibraryContext db)
//{
//    var result = db.Books
//        .GroupBy(b => b.Genre)
//        .Select(g => new
//        {
//            Genre = g.Key,
//            Count = g.Count(),
//            Avg = g.Average(b => b.Price)
//        })
//        .ToList();

//    foreach (var item in result)
//    {
//        Console.WriteLine($"{item.Genre} - {item.Count} - {item.Avg}");
//    }
//}
////Вивести жанри, у яких є не менше ніж n книг. Для кожного жанру вивести кількість та середню ціну. Відсортувати за спаданням середньої ціни.
//static void Task11(LibraryContext db, int n)
//{
//    var result = db.Books
//        .GroupBy(b => b.Genre)
//        .Where(g => g.Count() >= n)
//        .Select(g => new
//        {
//            Genre = g.Key,
//            Count = g.Count(),
//            Avg = g.Average(b => b.Price)
//        })
//        .OrderByDescending(g => g.Avg)
//        .ToList();

//    foreach (var item in result)
//    {
//        Console.WriteLine($"{item.Genre} - {item.Count} - {item.Avg}");
//    }
//}

////Вивести назву книги, її ціну, ім'я автора та його країну.
//static void Task12(LibraryContext db)
//{
//    var result = db.Books
//        .Join(
//            db.Authors,
//            b => b.AuthorId,
//            a => a.Id,
//            (b, a) => new
//            {
//                b.Title,
//                b.Price,
//                a.Name,
//                a.Country
//            })
//        .ToList();

//    foreach (var item in result)
//    {
//        Console.WriteLine($"{item.Title} - {item.Price} - {item.Name} - {item.Country}");
//    }
//}
////Вивести назви книг та імена авторів із заданої країни. Відсортувати книги за спаданням ціни.
//static void Task13(LibraryContext db, string country)
//{
//    var result = db.Books
//        .Join(
//            db.Authors,
//            b => b.AuthorId,
//            a => a.Id,
//            (b, a) => new
//            {
//                b.Title,
//                b.Price,
//                a.Name,
//                a.Country
//            })
//        .Where(x => x.Country == country)
//        .OrderByDescending(x => x.Price)
//        .ToList();

//    foreach (var item in result)
//    {
//        Console.WriteLine($"{item.Title} - {item.Name}");
//    }
//}

using var db = new ClinicContext();

Task1(db, "Кардіолог");
Task2(db, 1996);
Task3(db);
Task4(db);
Task5(db);
Task6(db);
Task7(db);

Task8(db, 100);

static void Task1(ClinicContext db, string specialty)
{
    var result = db.Doctors
        .Where(d => d.Specialty == specialty)
        .Select(d => new
        {
            d.Name,
            d.Specialty,
            PatientCount = db.Appointments
                .Where(a => a.DoctorId == d.Id)
                .Select(a => a.PatientId)
                .Distinct()
                .Count()
        })
        .OrderByDescending(d => d.PatientCount)
        .ThenBy(d => d.Name)
        .ToList();

    foreach (var item in result)
    {
        Console.WriteLine($"{item.Name} - {item.Specialty} - {item.PatientCount}");
    }
}

static void Task2(ClinicContext db, int year)
{
    var result = db.Patients
        .Where(p => p.BirthYear > year)
        .Select(p => new
        {
            p.Id,
            p.Name,
            VisitCount = db.Appointments
                .Count(a => a.PatientId == p.Id)
        })
        .ToDictionary(p => p.Id, p => new
        {
            p.Name,
            p.VisitCount
        });

    foreach (var item in result)
    {
        Console.WriteLine($"{item.Key} - {item.Value.Name} - {item.Value.VisitCount}");
    }
}

static void Task3(ClinicContext db)
{
    var result = db.Doctors
        .Select(d => new
        {
            d.Name,
            Sum = db.Appointments
                .Where(a => a.DoctorId == d.Id)
                .Sum(a => a.Cost),

            Avg = db.Appointments
                .Where(a => a.DoctorId == d.Id)
                .Average(a => a.Cost),

            Min = db.Appointments
                .Where(a => a.DoctorId == d.Id)
                .Min(a => a.Cost),

            Max = db.Appointments
                .Where(a => a.DoctorId == d.Id)
                .Max(a => a.Cost)
        })
        .ToList();

    foreach (var item in result)
    {
        Console.WriteLine(
            $"{item.Name}: Sum = {item.Sum}, " +
            $"Avg = {item.Avg}, Min = {item.Min}, Max = {item.Max}");
    }
}

static void Task4(ClinicContext db)
{
    var result = db.Doctors
        .Select(d => d.Name)
        .Concat(db.Patients.Select(p => p.Name))
        .OrderBy(name => name)
        .ToList();

    foreach (var item in result)
    {
        Console.WriteLine(item);
    }
}

static void Task5(ClinicContext db)
{
    var result = db.Patients
        .Select(p => new
        {
            p.Name,

            FirstVisit = db.Appointments
                .Where(a => a.PatientId == p.Id)
                .Min(a => (DateTime?)a.AppointmentDate),

            LastVisit = db.Appointments
                .Where(a => a.PatientId == p.Id)
                .Max(a => (DateTime?)a.AppointmentDate)
        })
        .ToList();

    foreach (var item in result)
    {
        Console.WriteLine(
            $"{item.Name}: {item.FirstVisit:dd.MM.yyyy} - {item.LastVisit:dd.MM.yyyy}");
    }
}

static void Task7(ClinicContext db)
{
    var visits = db.Appointments.Join(
        db.Doctors,
        a => a.DoctorId,
        d => d.Id,
        (a, d) => new
        {
            a.PatientId,
            d.Specialty
        });

    var result = db.Patients
        .Where(p =>
            visits.Any(v => v.PatientId == p.Id
                && v.Specialty == "терапевт")
            &&
            visits.Any(v => v.PatientId == p.Id
                && v.Specialty == "хірург")
            &&
            !visits.Any(v => v.PatientId == p.Id
                && v.Specialty == "офтальмолог"))
        .ToList();

    foreach (var item in result)
    {
        Console.WriteLine($"{item.Id} - {item.Name}");
    }
}

static void Task6(ClinicContext db)
{
    var result = db.Appointments
        .GroupBy(a => new
        {
            a.AppointmentDate.Year,
            a.AppointmentDate.Month
        })
        .Select(g => new
        {
            g.Key.Year,
            g.Key.Month,
            Count = g.Count(),
            Total = g.Sum(a => a.Cost)
        })
        .OrderByDescending(g => g.Total)
        .ToList();

    foreach (var item in result)
    {
        Console.WriteLine(
            $"{item.Month}.{item.Year}: " +
            $"Count = {item.Count}, Total = {item.Total:F2}");
    }
}

static void Task8(ClinicContext db, decimal P)
{
    var visits = db.Appointments
        .Where(a => a.Cost > P)
        .ToList();

    var sum = visits.Sum(a => a.Cost);

    var result = string.Join("; ", visits.Select(a =>
        $"Візит {a.Id}, {a.AppointmentDate:dd.MM.yyyy}, {a.Cost:F2}"));

    Console.WriteLine($"{result}; Сума: {sum:F2}");
}