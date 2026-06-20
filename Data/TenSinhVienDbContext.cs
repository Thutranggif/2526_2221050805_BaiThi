using _2526_2221050805_BaiThi.Controllers;
using Microsoft.EntityFrameworkCore;
using _2526_2221050805_BaiThi.Models.Entities;
namespace _2526_2221050805_BaiThi.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext>options)
        : base(options)
        public DbSet<SinhVien> sinhViens { get; set;}
    }
}