using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ESAD_CS_R72_M_08_Core_D016_RepoFactory.Models.ViewModel
{
    public class ProductVM
    {
        public int Id { get; set; }
        [Required, StringLength(50)]
        public string Name { get; set; } = string.Empty;
        [Required, Column(TypeName = "Money")]
        public decimal Price { get; set; }

        [Required, Column(TypeName = "Money")]
        public decimal Discount { get; set; }

        public decimal CurrentPrice { get { return Price * (1 - Discount); } }
    }
}
