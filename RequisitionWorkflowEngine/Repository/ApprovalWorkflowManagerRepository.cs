using Microsoft.EntityFrameworkCore;
using RequisitionWorkflowEngine.DBContexts;
using RequisitionWorkflowEngine.Interface;
using RequisitionWorkflowEngine.Models;

namespace RequisitionWorkflowEngine.Repository
{
    public class ApprovalWorkflowManagerRepository<TRequisition> : IApprovalStore<TRequisition> where TRequisition : RequisitionDetail
    {
        public readonly IApprovalWorkflowManagerDbContext<TRequisition> dbContext;

        public ApprovalWorkflowManagerRepository(IApprovalWorkflowManagerDbContext<TRequisition> dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<TRequisition> UpdateRequisitionAsync(TRequisition requisition)
        {
            this.dbContext.RequisitionDetails.Update(requisition);
            await this.SaveRequisitionDetailsAsync();
            return requisition;
        }

        public async Task<IReadOnlyList<ApprovalHistory<TRequisition>>> FindHistoryByCodeAsync(string requisitionCode)
        {
            var query = await this.dbContext.ApprovalHistories.Where(x => x.RequisitionCode.Equals(requisitionCode)).ToListAsync();
            return query;
        }

        public async Task<RequisitionEditHistory> FindLatestRequisitionEditHistoryByCodeAsync(string requisitionCode)
        {
            var query = await this.dbContext.RequisitionEditHistories.Where(x => x.RequisitionCode.Equals(requisitionCode)).OrderByDescending(y => y.EditStartDate).FirstOrDefaultAsync();
            return query;
        }

        public async Task<TRequisition> FindRequisitionByRequisitionCodeAsync(string requisitionCode)
        {
            var query = await this.dbContext.RequisitionDetails.Where(x => x.RequisitionCode.Equals(requisitionCode)).FirstOrDefaultAsync();
            return query;
        }
        //public async Task<TRequisition> FindRequisitionBySupplyRequisitionCodeAsync(string requisitionCode)
        //{
        //    var query = await this.dbContext.SupplyPartnerWalletRequisitions.Where(x => x.RequisitionCode.Equals(requisitionCode)).FirstOrDefaultAsync();
        //    return query;
        //}

        //public async Task<TRequisition> FindRequisitionBySalesRequisitionCodeAsync(string requisitionCode)
        //{
        //    var query = await this.dbContext.SalesPartnerWalletRequisitions.Where(x => x.RequisitionCode.Equals(requisitionCode)).FirstOrDefaultAsync();
        //    return query;
        //}

        public async Task<IReadOnlyList<RequisitionEditHistory>> FindRequisitionEditHistoryByCodeAsync(string requisitionCode)
        {
            var query = await this.dbContext.RequisitionEditHistories.Where(x => x.RequisitionCode.Equals(requisitionCode)).ToListAsync();
            return query;
        }

        public async Task<ApprovalHistory<TRequisition>> NewApprovalHistoryAsync(ApprovalHistory<TRequisition> approvalHistory)
        {
            this.dbContext.ApprovalHistories.Add(approvalHistory);
            await this.SaveHistoryAsync();
            return approvalHistory;
        }

        public async Task<ApprovalHistory<TRequisition>> RemoveApprovalHistoryAsync(ApprovalHistory<TRequisition> approvalHistory)
        {
            this.dbContext.ApprovalHistories.Remove(approvalHistory);
            await this.SaveHistoryAsync();
            return approvalHistory;
        }


        public async Task<TRequisition> NewRequisitionAsync(TRequisition requisition)
        {
            this.dbContext.RequisitionDetails.Add(requisition);
            await this.SaveRequisitionDetailsAsync();
            return requisition;
        }

        public async Task<RequisitionEditHistory> NewRequisitionEditHistoryAsync(RequisitionEditHistory editHistory)
        {
            this.dbContext.RequisitionEditHistories.Add(editHistory);
            await this.SaveRequisitionEditHistoryAsync();
            return editHistory;
        }

        public async Task SaveHistoryAsync()
        {
            await this.dbContext.SaveChangesAsync();
        }

        public async Task SaveRequisitionDetailsAsync()
        {
            await this.dbContext.SaveChangesAsync();
        }

        public async Task SaveRequisitionEditHistoryAsync()
        {
            await this.dbContext.SaveChangesAsync();
        }

        public async Task<RequisitionEditHistory> UpdateRequisitionEditHistoryAsync(RequisitionEditHistory editHistory)
        {
            this.dbContext.RequisitionEditHistories.Update(editHistory);
            await this.SaveRequisitionEditHistoryAsync();
            return editHistory;
        }

        public async Task<IReadOnlyList<string>> FindRequisitionEditedByHistoryAsync(string requisitionCode)
        {
            var query = await this.dbContext.RequisitionEditHistories.Where(x => x.RequisitionCode.Equals(requisitionCode) && x.ChangesMade == true).Select(x => x.EditedBy).Distinct().ToListAsync();
            return query;
        }
    }
}
