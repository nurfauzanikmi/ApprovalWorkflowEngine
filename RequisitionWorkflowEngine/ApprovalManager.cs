using RequisitionWorkflowEngine.Configuration;
using RequisitionWorkflowEngine.Enum;
using RequisitionWorkflowEngine.Exceptions;
using RequisitionWorkflowEngine.Interface;
using RequisitionWorkflowEngine.Models;

namespace RequisitionWorkflowEngine
{
    public abstract class ApprovalManager<TRequisition> where TRequisition : RequisitionDetail
    {
        public IApprovalStore<TRequisition> ApprovalStore { get; }
        public IUserIdentityContext UserIdentityContext { get; }
        public ApprovalConfiguration<TRequisition> ApprovalConfiguration { get; }
        private User User { get; }

        public ApprovalManager(IApprovalStore<TRequisition> approvalStore, IUserIdentityContext userIdentityContext, ApprovalConfiguration<TRequisition> configuration)
        {
            this.ApprovalStore = approvalStore;
            this.UserIdentityContext = userIdentityContext;
            this.ApprovalConfiguration = configuration;
            this.User = new User(UserIdentityContext.GetUserIdentity(), UserIdentityContext.GetUserLevel());

        }

        //to provide overwrite method 
        public virtual bool AllowedToPerformReview()
        {
            return true; //¯\_(ツ)_/¯
        }

        public async Task<TRequisition> GetRequisitionByCodeAsync(string requisitionCode)
        {
            return await ApprovalStore.FindRequisitionByRequisitionCodeAsync(requisitionCode);
        }

        public async Task<RequisitionEditResult<TRequisition>> GetRequisitionForEditByCodeAsync(string requisitionCode)
        {
            RequisitionEditResult<TRequisition> result = new RequisitionEditResult<TRequisition>(new InvalidRequisitionStatusException("Requisition Not Found"));

            var requisition = await ApprovalStore.FindRequisitionByRequisitionCodeAsync(requisitionCode);
            if (requisition != null)
            {
                (var isEditMode, var latestHistroy) = await GetIsLockedAndEditHistory(requisitionCode);
                if (isEditMode && latestHistroy?.EditedBy != User.Username)
                {
                    result = new RequisitionEditResult<TRequisition>(new InvalidRequisitionStatusException("Requisition is locked under edit mode by" + latestHistroy.EditedBy));
                    result.SetEditDetails(latestHistroy);

                    return result;
                }
                else if (latestHistroy?.EditedBy == User.Username && isEditMode)
                {
                    result = new RequisitionEditResult<TRequisition>(requisition, latestHistroy);
                    return result;
                }

                var newEditHistory = new RequisitionEditHistory(requisitionCode, UserIdentityContext.GetUserIdentity());
                await ApprovalStore.NewRequisitionEditHistoryAsync(newEditHistory);
                await ApprovalStore.SaveRequisitionEditHistoryAsync();
                result = new RequisitionEditResult<TRequisition>(requisition, newEditHistory);

            }

            return result;
        }

        public async Task<IReadOnlyList<ApprovalHistory<TRequisition>>> GetRequisitionHistoryByCodeAsync(string requisitionCode)
        {
            return await ApprovalStore.FindHistoryByCodeAsync(requisitionCode);
        }

        public async Task<TRequisition> AddRequisition(TRequisition requisition)
        {
            requisition.InitialiseMetadata(UserIdentityContext.GetUserIdentity(), this.ApprovalConfiguration.MaxLevelRequired);
            return await ApprovalStore.NewRequisitionAsync(requisition);
        }

        public virtual async Task<RequisitionEditResult<TRequisition>> EditRequisition(TRequisition requisition)
        {
            if (requisition.IsComplete())
            {
                return new RequisitionEditResult<TRequisition>(new InvalidRequisitionStatusException("Requisition must be new or in progress"));
            }

            if (this.ApprovalConfiguration.IsLocked == true)
            {
                (var isEditMode, var latestHistroy) = await GetIsLockedAndEditHistory(requisition.RequisitionCode);
                if (isEditMode)
                {
                    if (latestHistroy.EditedBy.Equals(User.Username))
                    {
                        requisition.ModifyRequisition(UserIdentityContext.GetUserIdentity());

                        // For any Level 1 Approved Requisition - Once edited, the Requisition will be updated as Pending again.
                        (var isRequisitionDetailHistoryExist, var checkApprovalLevel, var checkL1Approver, var checkApprovalStatus) = await GetApprovalFinalStatusAsync(requisition.RequisitionCode);

                        // [27/10/2023] To-do later as frontend need to change also
                        // Editor cannot be same as L1 Approver
                        //if (checkL1Approver.Equals(User.Username))
                        //    return new RequisitionEditResult<TRequisition>(new InvalidPermissionException("You cannot edit this Requisition as it is approved by you"));

                        if (checkApprovalStatus == ApprovalStatus.Pending
                            && requisition.RequisitionStatus == RequisitionStatus.InProgress
                            && isRequisitionDetailHistoryExist
                            && checkApprovalLevel == 1)
                        {
                            await ResetEditedL1ApprovalFinalStatusAsync(requisition);
                        }

                        var result = await ApprovalStore.UpdateRequisitionAsync(requisition);
                        await ApprovalStore.SaveRequisitionDetailsAsync();
                        //latestHistroy.EditEndDate = DateTime.UtcNow;
                        latestHistroy.ChangesMade = true;
                        await ApprovalStore.UpdateRequisitionEditHistoryAsync(latestHistroy);
                        await ApprovalStore.SaveRequisitionEditHistoryAsync();

                        return new RequisitionEditResult<TRequisition>(requisition, null);
                    }
                    else
                    {
                        return new RequisitionEditResult<TRequisition>(new InvalidPermissionException("This Requisition is not locked by you"));
                    }
                }
                else
                {
                    return new RequisitionEditResult<TRequisition>(new InvalidPermissionException("This Requisition is not in Edit Mode or has been Timed Out for editing"));
                }
            }
            else
            {
                requisition.ModifyRequisition(UserIdentityContext.GetUserIdentity());
                var result = await ApprovalStore.UpdateRequisitionAsync(requisition);
                await ApprovalStore.SaveRequisitionDetailsAsync();
                return new RequisitionEditResult<TRequisition>(requisition, null);
            }
        }

        public virtual async Task<ApprovalWorkflowResult> ApproveAsync(TRequisition requisition, string remarks = "")
        {
            if (requisition.IsComplete())
            {
                return new ApprovalWorkflowResult(new InvalidRequisitionStatusException("Requisition is already completed"));
                //throw new InvalidRequisitionStatusException();
            }

            if (this.ApprovalConfiguration.IsLocked == true)
            {
                (var isEditMode, var latestHistroy) = await GetIsLockedAndEditHistory(requisition.RequisitionCode);

                if (latestHistroy == null)
                {
                    return new ApprovalWorkflowResult(new InvalidRequisitionStatusException("Requisition is not locked before approving"));
                }

                if (isEditMode && (latestHistroy.EditedBy.Equals(User.Username)))
                {
                    var editedHistory = await ApprovalStore.FindRequisitionEditedByHistoryAsync(requisition.RequisitionCode);
                    if (requisition.CreatedBy.Equals(User.Username) && !await UserIdentityContext.IsSuperApprovalAsync() && editedHistory.Contains(User.Username))
                    {
                        return new ApprovalWorkflowResult(new InvalidPermissionException("Unable to approve own requisition"));
                    }
                    var approvalHistroyList = await GetRequisitionHistoryByCodeAsync(requisition.RequisitionCode);

                    var approvalHistory = new ApprovalHistory<TRequisition>(requisition, ApprovalStatus.Approved, User);
                    approvalHistory.Remarks = remarks;

                    if (ValidatePermission(requisition, approvalHistory))
                    {
                        latestHistroy.EditEndDate = DateTime.UtcNow;
                        await ApprovalStore.UpdateRequisitionEditHistoryAsync(latestHistroy);
                        await ApprovalStore.SaveRequisitionEditHistoryAsync();

                        await this.ApprovalStore.SaveRequisitionDetailsAsync();

                        if (this.ApprovalConfiguration.AllowedToBypassLowerApprovalLevel)
                        {
                            int approvedLevel = (approvalHistroyList.Count + 1);
                            if (approvalHistory.ApprovalLevel > approvedLevel && User.Level <= this.ApprovalConfiguration.MaxLevelRequired)
                            {
                                for (int x = approvedLevel; x < approvalHistory.ApprovalLevel; x++)
                                {
                                    var approvalHistoryLowLevel = new ApprovalHistory<TRequisition>(approvalHistory, x);
                                    await this.ApprovalStore.NewApprovalHistoryAsync(approvalHistoryLowLevel);

                                }
                            }
                        }

                        await this.ApprovalStore.NewApprovalHistoryAsync(approvalHistory);
                        return new ApprovalWorkflowResult(approvalHistory.ApprovalStatus, requisition.RequisitionStatus);
                    }
                    else
                    {
                        return new ApprovalWorkflowResult(new InvalidPermissionException("No Permission to perform this operation, Please Check Approval Level"));
                    }
                }
                else if (!isEditMode && (latestHistroy.EditedBy.Equals(User.Username)))
                {
                    latestHistroy.EditEndDate = DateTime.UtcNow;
                    await ApprovalStore.UpdateRequisitionEditHistoryAsync(latestHistroy);
                    await ApprovalStore.SaveRequisitionEditHistoryAsync();
                }
                else
                {
                    return new ApprovalWorkflowResult(new InvalidRequisitionStatusException("Requisition is currently edited by " + latestHistroy.EditedBy));
                }
            }
            else if (this.ApprovalConfiguration.IsLocked == false)
            {
                if (requisition.CreatedBy.Equals(User.Username) && !await UserIdentityContext.IsSuperApprovalAsync())
                {
                    return new ApprovalWorkflowResult(new InvalidPermissionException("Unable to approve own requisition"));
                }
                var newEditHistory = new RequisitionEditHistory(requisition.RequisitionCode, UserIdentityContext.GetUserIdentity());
                await ApprovalStore.NewRequisitionEditHistoryAsync(newEditHistory);
                await ApprovalStore.SaveRequisitionEditHistoryAsync();
                var approvalHistroyList = await GetRequisitionHistoryByCodeAsync(requisition.RequisitionCode);

                var approvalHistory = new ApprovalHistory<TRequisition>(requisition, ApprovalStatus.Approved, User);
                approvalHistory.Remarks = remarks;

                if (ValidatePermission(requisition, approvalHistory))
                {
                    await this.ApprovalStore.SaveRequisitionDetailsAsync();

                    if (this.ApprovalConfiguration.AllowedToBypassLowerApprovalLevel)
                    {
                        int approvedLevel = (approvalHistroyList.Count + 1);
                        if (approvalHistory.ApprovalLevel > approvedLevel && User.Level <= this.ApprovalConfiguration.MaxLevelRequired)
                        {
                            for (int x = approvedLevel; x < approvalHistory.ApprovalLevel; x++)
                            {
                                var approvalHistoryLowLevel = new ApprovalHistory<TRequisition>(approvalHistory, x);
                                await this.ApprovalStore.NewApprovalHistoryAsync(approvalHistoryLowLevel);

                            }
                        }
                    }

                    await this.ApprovalStore.NewApprovalHistoryAsync(approvalHistory);
                    return new ApprovalWorkflowResult(approvalHistory.ApprovalStatus, requisition.RequisitionStatus);
                }
            }
            return new ApprovalWorkflowResult(new InvalidPermissionException("Requisition lock error"));
        }

        public virtual async Task<ApprovalWorkflowResult> RejectAsync(TRequisition requisition, string remarks = "")
        {
            if (requisition.IsComplete())
            {
                return new ApprovalWorkflowResult(new InvalidRequisitionStatusException("Requisition is already completed"));
                //throw new InvalidRequisitionStatusException();
            }
            if (this.ApprovalConfiguration.IsLocked == true)
            {
                (var isEditMode, var latestHistroy) = await GetIsLockedAndEditHistory(requisition.RequisitionCode);
                if (latestHistroy == null)
                {
                    return new ApprovalWorkflowResult(new InvalidRequisitionStatusException("Requisition is not locked before reject"));
                }
                if (isEditMode && (latestHistroy.EditedBy.Equals(User.Username)))
                {
                    if (!ApprovalConfiguration.CanRejectSelfRequisition)
                    {
                        var editedHistory = await ApprovalStore.FindRequisitionEditedByHistoryAsync(requisition.RequisitionCode);

                        if (requisition.CreatedBy.Equals(User.Username) && !await UserIdentityContext.IsSuperApprovalAsync() && editedHistory.Contains(User.Username))
                        {
                            return new ApprovalWorkflowResult(new InvalidPermissionException("Unable to reject own requisition"));
                        }
                    }

                    var approvalHistory = new ApprovalHistory<TRequisition>(requisition, ApprovalStatus.Rejected, User);
                    approvalHistory.Remarks = remarks;

                    var approvalHistroyList = await GetRequisitionHistoryByCodeAsync(requisition.RequisitionCode);

                    if (ValidatePermission(requisition, approvalHistory))
                    {
                        requisition.MarkComplete();
                        await this.ApprovalStore.SaveRequisitionDetailsAsync();

                        int approvedLevel = (approvalHistroyList.Count + 1);
                        if (approvalHistory.ApprovalLevel > approvedLevel && User.Level <= this.ApprovalConfiguration.MaxLevelRequired)
                        {
                            for (int x = approvedLevel; x < approvalHistory.ApprovalLevel; x++)
                            {
                                var approvalHistoryLowLevel = new ApprovalHistory<TRequisition>(approvalHistory, x);
                                await this.ApprovalStore.NewApprovalHistoryAsync(approvalHistoryLowLevel);

                            }
                        }

                        await this.ApprovalStore.NewApprovalHistoryAsync(approvalHistory);
                        return new ApprovalWorkflowResult(approvalHistory.ApprovalStatus, requisition.RequisitionStatus);

                    }
                    else
                    {
                        return new ApprovalWorkflowResult(new InvalidPermissionException("No Permission to perform this operation, Please Check Approval Level"));
                    }
                }
                else
                {
                    return new ApprovalWorkflowResult(new InvalidPermissionException("This Requisition is not in Edit Mode or has been Timed Out for editing"));
                }
            }
            else
            {
                if (!ApprovalConfiguration.CanRejectSelfRequisition)
                {
                    var editedHistory = await ApprovalStore.FindRequisitionEditedByHistoryAsync(requisition.RequisitionCode);

                    if (requisition.CreatedBy.Equals(User.Username) && !await UserIdentityContext.IsSuperApprovalAsync() && editedHistory.Contains(User.Username))
                    {
                        return new ApprovalWorkflowResult(new InvalidPermissionException("Unable to approve own requisition"));
                    }
                }
                var approvalHistory = new ApprovalHistory<TRequisition>(requisition, ApprovalStatus.Rejected, User);
                approvalHistory.Remarks = remarks;

                var approvalHistroyList = await GetRequisitionHistoryByCodeAsync(requisition.RequisitionCode);

                if (ValidatePermission(requisition, approvalHistory))
                {
                    requisition.MarkComplete();
                    await this.ApprovalStore.SaveRequisitionDetailsAsync();

                    int approvedLevel = (approvalHistroyList.Count + 1);
                    if (approvalHistory.ApprovalLevel > approvedLevel && User.Level <= this.ApprovalConfiguration.MaxLevelRequired)
                    {
                        for (int x = approvedLevel; x < approvalHistory.ApprovalLevel; x++)
                        {
                            var approvalHistoryLowLevel = new ApprovalHistory<TRequisition>(approvalHistory, x);
                            await this.ApprovalStore.NewApprovalHistoryAsync(approvalHistoryLowLevel);

                        }
                    }

                    await this.ApprovalStore.NewApprovalHistoryAsync(approvalHistory);
                    return new ApprovalWorkflowResult(approvalHistory.ApprovalStatus, requisition.RequisitionStatus);

                }
                else
                {
                    return new ApprovalWorkflowResult(new InvalidPermissionException("No Permission to perform this operation, Please Check Approval Level"));
                }
            }
        }

        public async Task<bool> IsRequisitionUnderEditMode(string requisitionCode)
        {
            var latestHistroy = await ApprovalStore.FindLatestRequisitionEditHistoryByCodeAsync(requisitionCode);
            if (latestHistroy != null)
            {
                if (DateTime.UtcNow.Subtract(latestHistroy.EditStartDate).TotalMinutes < ApprovalConfiguration.EditTimeOutInMinutes && !latestHistroy.EditEndDate.HasValue)
                {
                    return true;
                }
                else if (DateTime.UtcNow.Subtract(latestHistroy.EditStartDate).TotalMinutes > ApprovalConfiguration.EditTimeOutInMinutes && !latestHistroy.EditEndDate.HasValue)
                {
                    latestHistroy.EditEndDate = DateTime.UtcNow; //if 1.4.0 = DateTime.Now
                    await ApprovalStore.UpdateRequisitionEditHistoryAsync(latestHistroy);
                    await ApprovalStore.SaveRequisitionEditHistoryAsync();
                }
            }

            return false;
        }

        public async Task<bool> UnlockRequisitionEditMode(string requisitionCode)
        {
            (var isEditMode, var latestHistroy) = await GetIsLockedAndEditHistory(requisitionCode);
            if (isEditMode)
            {
                if (latestHistroy.EditedBy.Equals(User.Username))
                {

                    latestHistroy.EditEndDate = DateTime.UtcNow; //if 1.4.0 = DateTime.Now
                    await ApprovalStore.UpdateRequisitionEditHistoryAsync(latestHistroy);
                    await ApprovalStore.SaveRequisitionEditHistoryAsync();
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        private async Task<(bool, RequisitionEditHistory)> GetIsLockedAndEditHistory(string requisitionCode)
        {
            var latestHistroy = await ApprovalStore.FindLatestRequisitionEditHistoryByCodeAsync(requisitionCode);
            if (latestHistroy != null)
            {
                if (DateTime.UtcNow.Subtract(latestHistroy.EditStartDate).TotalMinutes < ApprovalConfiguration.EditTimeOutInMinutes && !latestHistroy.EditEndDate.HasValue)
                {
                    return (true, latestHistroy);
                }
            }

            return (false, null);
        }

        private bool ValidatePermission(TRequisition requisition, ApprovalHistory<TRequisition> approvalHistory)
        {
            if (!AllowedToPerformReview())
            {
                return false;
            }

            if (!this.ApprovalConfiguration.AllowedToBypassLowerApprovalLevel)
            {
                if (requisition.ApprovalLevel < approvalHistory.ApprovalLevel)
                {
                    return false;
                }
            }

            if (approvalHistory.ApprovalLevel >= this.ApprovalConfiguration.MaxLevelRequired)
            {
                requisition.MarkComplete(this.ApprovalConfiguration.MaxLevelRequired);
                return true;
            }

            if (requisition.ApprovalLevel <= approvalHistory.ApprovalLevel)
            {
                requisition.IncreaseApprovalLevel();
                requisition.MarkInProgress();
                return true;
            }

            // For Reject - Allow rejection if only if Requisition is Approved Level 1
            // Only applicable to 2 Level Required Approval
            if (approvalHistory.ApprovalLevel < this.ApprovalConfiguration.MaxLevelRequired
                && approvalHistory.ApprovalLevel < requisition.ApprovalLevel
                && requisition.RequisitionStatus == RequisitionStatus.InProgress
                && approvalHistory.ApprovalStatus == ApprovalStatus.Rejected)
            {
                requisition.MarkInProgress();
                return true;
            }

            return false;
        }

        public async Task<RequisitionEditResult<TRequisition>> PrepareRequisitionForEditByCodeAsync(string requisitionCode)
        {
            await IsRequisitionUnderEditMode(requisitionCode);
            var result = await GetRequisitionForEditByCodeAsync(requisitionCode);

            return result;
        }

        public async Task<(bool, int approvalLevel, string L1Approver, ApprovalStatus)> GetApprovalFinalStatusAsync(string requisitionCode)
        {
            //var requisitionDetail = await ApprovalStore.FindRequisitionByRequisitionCodeAsync(requisitionCode);
            var requisitionDetailHistories = await ApprovalStore.FindHistoryByCodeAsync(requisitionCode);
            int maxLevelApproval = ApprovalConfiguration.MaxLevelRequired;
            var approvalStatus = ApprovalStatus.Pending;

            if (requisitionDetailHistories.Count > 0)
            {
                var latestRequisitionDetailHistory = requisitionDetailHistories?.OrderByDescending(x => x.CreatedDate)?.First();

                var approvalLevel = latestRequisitionDetailHistory.ApprovalLevel;

                var L1Approver = latestRequisitionDetailHistory.ApproveBy;

                if (latestRequisitionDetailHistory != null)
                {
                    if (latestRequisitionDetailHistory.ApprovalStatus == ApprovalStatus.Rejected)
                    {
                        approvalStatus = ApprovalStatus.Rejected;
                    }
                    else if (latestRequisitionDetailHistory.ApprovalStatus == ApprovalStatus.Approved && latestRequisitionDetailHistory.ApprovalLevel >= maxLevelApproval)
                    {
                        approvalStatus = ApprovalStatus.Approved;
                    }
                }
                return (true, approvalLevel, L1Approver, approvalStatus);
            }

            return (false, 0, "", approvalStatus);
        }

        public async Task ResetEditedL1ApprovalFinalStatusAsync(TRequisition requisition)
        {
            var requisitionDetailHistories = await ApprovalStore.FindHistoryByCodeAsync(requisition.RequisitionCode);
            int maxLevelApproval = ApprovalConfiguration.MaxLevelRequired;

            var latestRequisitionDetailHistory = requisitionDetailHistories?.OrderByDescending(x => x.CreatedDate)?.First();

            // Delete record from Approval History (xxxRequisitionHistories)
            // As to reset the Approval to Pending L1 & L2
            if (latestRequisitionDetailHistory.ApprovalLevel == 1
                && latestRequisitionDetailHistory.ApprovalStatus == ApprovalStatus.Approved)
            {
                requisition.MarkInProgress();
                requisition.SetApprovalLevel(1);

                await this.ApprovalStore.RemoveApprovalHistoryAsync(latestRequisitionDetailHistory);

                //// Send Email
                //this.ApprovalConfiguration.MarkToSendNotification = true;
                //this.ApprovalConfiguration.L1ApproverUsername = latestRequisitionDetailHistory.ApproveBy;
            }
        }

        //public bool GetMarkToSendNotification()
        //{
        //    return this.ApprovalConfiguration.MarkToSendNotification;
        //}

        //public string GetL1ApproverUsername()
        //{
        //    return this.ApprovalConfiguration.L1ApproverUsername;
        //}
    }
}
