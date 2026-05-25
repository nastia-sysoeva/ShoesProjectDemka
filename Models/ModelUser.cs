using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoesProjectDemka.Models
{
    public class ModelUser
    {

        public int RoleId { get; set; }
        public string Role { get; set; }
        public string Surname { get; set; }
        public string Name { get; set; }
        public string Patronymic { get; set; }

        public string FullName => $"{Surname} {Name} {Patronymic}";
    }
}
