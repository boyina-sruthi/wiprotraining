using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace HRSIModel

{
    public class Department
    {
        [Key]
        public int DeptId { get; set; }
        public string DeptName { get; set; }

        // Navigation property
        public ICollection<Employee> Employees { get; set; }
    }

    public class Employee
    {
        [Key]
        public int EmpId { get; set; }
        public string EmpName { get; set; }

        // Foreign key
        public int DeptId { get; set; }

        // Navigation property
        [JsonIgnore]
        public Department? Department { get; set; }
    }

}
