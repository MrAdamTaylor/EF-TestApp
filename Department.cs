using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF_TestApp
{
    [Table("Deps")]
    public class Department
    {
        public int DepartmentId { get; set; }

        public string Name { get; set; }

        public ICollection<Person> Persons { get; set; }
    }
}
