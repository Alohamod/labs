using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab7
{
    [Table("Product")]
    public class Product
    {
        [Key]
        [Column("Id")]
        public int Id { get; set; }
        [Column("Name")]
        public string Name { get; set; } = "";
        [Column("Price")]
        public decimal Price { get; set; }
        [Column("CategoryId")]
        public int CategoryID { get; set; }
        [ForeignKey(nameof(CategoryID))]
        public Category Category {get; set;} = null!;
    }
}
