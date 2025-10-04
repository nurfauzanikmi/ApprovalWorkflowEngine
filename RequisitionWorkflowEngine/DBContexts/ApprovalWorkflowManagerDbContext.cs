using Microsoft.EntityFrameworkCore;
using RequisitionWorkflowEngine.Models;
using RequisitionWorkflowEngine.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace RequisitionWorkflowEngine.DBContexts
{
    public class ApprovalWorkflowManagerDbContext<TRequisition> : DbContext where TRequisition : RequisitionDetail
    {
        public DbSet<TRequisition> RequisitionDetails { get; set; }
        public DbSet<ApprovalHistory<TRequisition>> ApprovalHistories { get; set; }

        private readonly ApprovalStoreOptions _storeOptions;

        public ApprovalWorkflowManagerDbContext(DbContextOptions<ApprovalWorkflowManagerDbContext<TRequisition>> dbContextOptions,
            ApprovalStoreOptions storeOptions) : base(dbContextOptions)
        {
            _storeOptions = storeOptions;
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ConfigureApprovalContext<TRequisition>(_storeOptions);
            base.OnModelCreating(modelBuilder);
        }
    }
}
