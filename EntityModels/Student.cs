using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityModels
{
    internal class Employee
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public String EmailId { get; set; }

        [Required]
        public string Designation { get; set; }

        [Required]
        public string Salary { get; set; }

        [Required]
        public string Gender { get; set; }

        [Required]
        public Int32? CityId { get; set; }

        public City City { get; set; }

        [Display(Name = "Hobby")]
        public string Hobbies { get; set; }

        public string Image { get; set; }

        [NotMapped]
        public IFormFile imageFile { get; set; }

        [NotMapped]
        public List<string> SelectedHobbies { get; set; } = new List<string>();

    }
}
