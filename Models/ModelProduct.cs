using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoesProjectDemka.Models
{
    public class ModelProduct
    {

        public int Id { get; set; }
        public string Name { get; set; }

        public int CategoryId { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }

        public int ProducerId { get; set; }
        public string Producer { get; set; }

        public int SupplierId { get; set; }
        public string Supplier { get; set; }

        public decimal Price { get; set; }
        public int Discount { get; set; }
        public int InStock { get; set; }

        public string Unit { get; set; }
        public string PhotoName { get; set; }


        public string FullName => $"{Category} | {Name}";

        public Image GetImage()
        {
            var path = Path.Combine(Application.StartupPath, "Pictures", PhotoName);
            using var ms = new MemoryStream(File.ReadAllBytes(path));
            var image = Image.FromStream(ms);
            return image;
        }

        public decimal GetPriceWithDiscount()
        {
            var newPrice = Math.Round( Price - (Price * Discount / 100) , 2 );
            return newPrice;
        }

    }
}
