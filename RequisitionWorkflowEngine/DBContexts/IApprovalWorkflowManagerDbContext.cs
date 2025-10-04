using Microsoft.EntityFrameworkCore;
using RequisitionWorkflowEngine.Models;

namespace RequisitionWorkflowEngine.DBContexts
{
    public interface IApprovalWorkflowManagerDbContext<TRequisition> : IDbContext where TRequisition : RequisitionDetail
    {
        public DbSet<TRequisition> RequisitionDetails { get; set; }
        public DbSet<ApprovalHistory<TRequisition>> ApprovalHistories { get; set; }
        public DbSet<RequisitionEditHistory> RequisitionEditHistories { get; set; }

    }

    public interface IDbContext : IDisposable
    {
        DbSet<TEntity> Set<TEntity>() where TEntity : class;

        Task<int> SaveChangesAsync();
    }
}
