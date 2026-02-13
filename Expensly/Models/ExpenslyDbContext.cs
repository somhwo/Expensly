using Microsoft.EntityFrameworkCore;

namespace Expensly.Models
{
    public class ExpenslyDbContext : DbContext
    {
       public DbSet<Expense> Expenses { get; set; }

        public ExpenslyDbContext(DbContextOptions<ExpenslyDbContext> options)
            : base(options)
        {
            
        }
    }
}
