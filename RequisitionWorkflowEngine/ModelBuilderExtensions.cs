using Microsoft.EntityFrameworkCore;
using RequisitionWorkflowEngine.Models;
using RequisitionWorkflowEngine.Options;

namespace RequisitionWorkflowEngine
{
    public static class ModelBuilderExtensions
    {
        public static void ConfigureApprovalContext<TRequisition>(this ModelBuilder modelBuilder, ApprovalStoreOptions storeOptions)
            where TRequisition : RequisitionDetail
        {
            if (!string.IsNullOrWhiteSpace(storeOptions.DefaultSchema))
            {
                modelBuilder.HasDefaultSchema(storeOptions.DefaultSchema);
            }

            string requistionClassName = typeof(TRequisition).Name;

            //System.Diagnostics.Debugger.Launch();
            modelBuilder.Entity<TRequisition>(requisition =>
            {
                requisition.ToTable(requistionClassName);

                requisition.HasKey(x => x.Id);
                requisition.HasIndex(x => x.RequisitionCode).IsUnique();
                requisition.Property(x => x.RequisitionCode).IsRequired();

            });

            modelBuilder.Entity<ApprovalHistory<TRequisition>>(approvalHistory =>
            {
                approvalHistory.ToTable(requistionClassName + "ApprovalHistory");
                approvalHistory.HasKey(x => x.Id);
            });
        }
    }
}
