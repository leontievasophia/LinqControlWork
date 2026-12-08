using LinqControlWork.Library;
using LinqControlWork.Shop;
using LinqControlWork.University;
using LinqControlWork.Clinic;

Console.OutputEncoding = System.Text.Encoding.UTF8;

// Варіант 1. Бібліотека
using var library = new LibraryContext();

Console.WriteLine("БІБЛІОТЕКА");
Console.WriteLine($"Підключення: {library.Database.CanConnect()}");
Console.WriteLine($"Авторів: {library.Authors.Count()}");
Console.WriteLine($"Книг: {library.Books.Count()}");
Console.WriteLine($"Видач книг: {library.Loans.Count()}");

Console.WriteLine();

// Варіант 2. Інтернет-магазин
using var shop = new ShopContext();

Console.WriteLine("ІНТЕРНЕТ-МАГАЗИН");
Console.WriteLine($"Підключення: {shop.Database.CanConnect()}");
Console.WriteLine($"Покупців: {shop.Customers.Count()}");
Console.WriteLine($"Товарів: {shop.Products.Count()}");
Console.WriteLine($"Замовлень: {shop.Orders.Count()}");
Console.WriteLine($"Позицій замовлень: {shop.OrderItems.Count()}");

Console.WriteLine();

// Варіант 3. Університет
using var university = new UniversityContext();

Console.WriteLine("УНІВЕРСИТЕТ");
Console.WriteLine($"Підключення: {university.Database.CanConnect()}");
Console.WriteLine($"Студентів: {university.Students.Count()}");
Console.WriteLine($"Курсів: {university.Courses.Count()}");
Console.WriteLine($"Записів на курси: {university.Enrollments.Count()}");

Console.WriteLine();

// Варіант 4. Поліклініка
using var clinic = new ClinicContext();

Console.WriteLine("ПОЛІКЛІНІКА");
Console.WriteLine($"Підключення: {clinic.Database.CanConnect()}");
Console.WriteLine($"Лікарів: {clinic.Doctors.Count()}");
Console.WriteLine($"Пацієнтів: {clinic.Patients.Count()}");
Console.WriteLine($"Прийомів: {clinic.Appointments.Count()}");