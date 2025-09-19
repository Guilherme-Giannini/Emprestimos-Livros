using Microsoft.EntityFrameworkCore;
using EmprestimoLivros.Models;

namespace EmprestimoLivros.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        public DbSet<EmprestimosModel> Emprestimos { get; set; }
    }
}
