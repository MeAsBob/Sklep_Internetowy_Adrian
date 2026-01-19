using System.ComponentModel.DataAnnotations;

namespace Sklep_Internetowy_Adrian.Models
{
    public class Category
    {
        public int Id { get; set; }

        [Required, StringLength(60)]
        public string Name { get; set; } = "";
    }
}
