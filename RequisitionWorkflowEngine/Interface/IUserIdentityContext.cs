namespace RequisitionWorkflowEngine.Interface
{
    public interface IUserIdentityContext
    {
        /// <summary>
        /// To user identity (username/userid etc) who perform the requisition action 
        /// </summary>
        /// <returns></returns>
        string GetUserIdentity();
        int GetUserLevel();
        Task<bool> IsSuperApprovalAsync();
    }
}
