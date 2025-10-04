
using EF_TestApp;

Console.WriteLine("Hello, World!");

using (var db = new Context())
{
    if (db.Database.CanConnect())
    {
        Console.WriteLine(" Подключение успешно!");
    }
    else
    {
        Console.WriteLine(" Подключение не удалось.");
    }

    try
    {
        // 1) Загружаем CSV в память
        var departments = Loader.LoadDepartments("Data/departments.csv");
        var persons = Loader.LoadPersons("Data/persons.csv");

        // 2) Импортируем в БД (идемпотентно)
        Loader.ImportIntoDb(db, departments, persons);

        // 3) Пример запроса с подгрузкой навигации
        // Если используете EF Core с lazy-loading отключенным по умолчанию,
        // используйте Include:
        // var list = db.Persons.Include(p => p.Department).ToList();

        var list = db.Persons.ToList();
        Console.WriteLine($"Загружено сотрудников: {list.Count}");

        foreach (var p in list)
        {
            // Подтягиваем департамент вручную (можно и через Include)
            var dept = db.Departments.FirstOrDefault(d => d.DepartmentId == p.DepartmentId);
            Console.WriteLine($"{p.Id}: {p.Name} {p.Surname}, {p.Age} лет — Dept: {dept?.Name ?? "N/A"}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine("Ошибка при загрузке CSV: " + ex.Message);
    }
}
