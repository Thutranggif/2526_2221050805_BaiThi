using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
namespace _2526_2221050805_BaiThi.Models.Entities
{
    public class LopHoc
    {
        [Key]
        public string? MaLop{get; set;}
        public string?  TenLop {get; set;} 
    }
}