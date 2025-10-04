using Microsoft.EntityFrameworkCore;

namespace RequisitionWorkflowEngine.Options
{
    public class ApprovalStoreOptions
    {
        public Action<DbContextOptionsBuilder> ConfigureDbContext { get; set; }
        public Action<IServiceProvider, DbContextOptionsBuilder> ResolveDbContextOptions { get; set; }
        public string DefaultSchema { get; set; } = null;
    }
}
