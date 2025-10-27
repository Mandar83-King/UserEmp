using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace UserEmp.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string FullName { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Phone]
        public string? Phone { get; set; }

        public ICollection<Employee>? Employees { get; set; }
    }
}
