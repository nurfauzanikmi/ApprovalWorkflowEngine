using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RequisitionWorkflowEngine.Configuration;
using RequisitionWorkflowEngine.DBContexts;
using RequisitionWorkflowEngine.Interface;
using RequisitionWorkflowEngine.Models;
using RequisitionWorkflowEngine.Repository;

namespace RequisitionWorkflowEngine.DependencyInjection
{
    public static class ApprovalWorkflowManagerEFExtensions
    {

        public static ApprovalWorkflowEngineControlBuilder AddDbContext<TRequisition, TAppDbContext>(
            this ApprovalWorkflowEngineControlBuilder builder)
            where TAppDbContext : DbContext, IApprovalWorkflowManagerDbContext<TRequisition>
            where TRequisition : RequisitionDetail

        {
            //builder.UseApprovalStore<TRequisition, TAppDbContext>();

            //PLEASE ADD THE DBCONTEXT AT YR STARTUP CLASS DULU 

            // Register the service and implementation for the database context
            builder.Services.AddScoped<IApprovalWorkflowManagerDbContext<TRequisition>>(provider => provider.GetService<TAppDbContext>());
            builder.Services.AddScoped<IApprovalStore<TRequisition>, ApprovalWorkflowManagerRepository<TRequisition>>();

            return builder;
        }

        public static ApprovalWorkflowEngineControlBuilder AddDbContext<TRequisition, TAppDbContext>(
            this ApprovalWorkflowEngineControlBuilder builder, Action<IServiceProvider, DbContextOptionsBuilder> optionsAction = null)
            where TAppDbContext : DbContext, IApprovalWorkflowManagerDbContext<TRequisition>
            where TRequisition : RequisitionDetail
        {
            builder.Services.AddDbContext<TAppDbContext>(optionsAction);
            builder.AddDbContext<TRequisition, TAppDbContext>();
            return builder;
        }
    }
}
