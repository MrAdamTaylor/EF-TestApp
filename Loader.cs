using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_TestApp
{
    public static class Loader
    {
        // Возвращает абсолютный путь к файлу из папки Output (bin/…/Data/…)
        private static string ResolvePath(string relativePath)
        {
            // Относительно папки, где лежит .exe/.dll
            var baseDir = AppContext.BaseDirectory;
            return Path.Combine(baseDir, relativePath);
        }

        public static List<Department> LoadDepartments(string relativeCsvPath = "Data/departments.csv")
        {
            var path = ResolvePath(relativeCsvPath);
            if (!File.Exists(path))
                throw new FileNotFoundException($"Не найден файл департаментов: {path}");

            var lines = File.ReadAllLines(path);
            var result = new List<Department>();

            // пропускаем заголовок
            foreach (var line in lines.Skip(1))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Split(',');
                if (parts.Length < 2) continue;

                var dept = new Department
                {
                    DepartmentId = int.Parse(parts[0].Trim()),
                    Name = parts[1].Trim()
                };
                result.Add(dept);
            }
            return result;
        }

        public static List<Person> LoadPersons(string relativeCsvPath = "Data/persons.csv")
        {
            var path = ResolvePath(relativeCsvPath);
            if (!File.Exists(path))
                throw new FileNotFoundException($"Не найден файл людей: {path}");

            var lines = File.ReadAllLines(path);
            var result = new List<Person>();

            foreach (var line in lines.Skip(1))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;

                var parts = line.Split(',');
                if (parts.Length < 5) continue;

                var p = new Person
                {
                    Id = int.Parse(parts[0].Trim()),
                    Name = parts[1].Trim(),
                    Surname = parts[2].Trim(),
                    Age = int.Parse(parts[3].Trim()),
                    DepartmentId = int.Parse(parts[4].Trim())
                };
                result.Add(p);
            }
            return result;
        }

        /// <summary>
        /// Idемпотентная загрузка: добавляет только отсутствующие записи (по первичным ключам).
        /// </summary>
        public static void ImportIntoDb(Context db, IEnumerable<Department> depts, IEnumerable<Person> persons)
        {
            // Департаменты: добавляем те, которых нет
            var existingDeptIds = db.Departments.Select(d => d.DepartmentId).ToHashSet();
            var newDepts = depts.Where(d => !existingDeptIds.Contains(d.DepartmentId)).ToList();
            if (newDepts.Count > 0)
                db.Departments.AddRange(newDepts);

            db.SaveChanges();

            // Перепроверим существующие департаменты (на случай, если CSV меняет имя)
            // (опционально) можно обновлять имя при совпадении ключа:
            // foreach (var d in depts) { var e = db.Departments.Find(d.DepartmentId); if (e!=null) e.Name = d.Name; }

            // Люди: добавляем только тех, кого нет
            var existingPersonIds = db.Persons.Select(p => p.Id).ToHashSet();
            var newPersons = persons.Where(p => !existingPersonIds.Contains(p.Id)).ToList();
            if (newPersons.Count > 0)
                db.Persons.AddRange(newPersons);

            db.SaveChanges();
        }
    }
}
