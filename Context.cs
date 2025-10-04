using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_TestApp
{
    public class Context : DbContext
    {
        public DbSet<Person> Persons { get; set; }

        public DbSet<Department> Departments { get; set; }

        public Context() 
        {
            //Database.EnsureDeleted();
            Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connectionString = "server=localhost;user=root;password=Djzbg5H3mTY1G9M;database=db2";

            optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           /* // Заполняем таблицу Departments
            modelBuilder.Entity<Department>().HasData(
                new Department { DepartmentId = 1, Name = "IT" },
                new Department { DepartmentId = 2, Name = "HR" }
            );

            // Заполняем таблицу Persons
            modelBuilder.Entity<Person>().HasData(
                new Person
                {
                    Id = 1,
                    Name = "John",
                    Surname = "Doe",
                    Age = 30,
                    DepartmentId = 1  // Связь с IT отделом
                },
                new Person
                {
                    Id = 2,
                    Name = "Alice",
                    Surname = "Smith",
                    Age = 25,
                    DepartmentId = 2  // Связь с HR отделом
                }
            );*/
        }
    }
}
