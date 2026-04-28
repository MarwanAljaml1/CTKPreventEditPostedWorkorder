using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using System;
using System.Diagnostics;

namespace CTKPreventEditPostedWorkorder
{
    public class AllowOnlyPostedToClosed : IPlugin
    {
        public void Execute(IServiceProvider serviceProvider)
        {
            var context = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));
            var factory = (IOrganizationServiceFactory)serviceProvider.GetService(typeof(IOrganizationServiceFactory));
            var service = factory.CreateOrganizationService(context.UserId);

            if (!string.Equals(context.MessageName, "Update", StringComparison.OrdinalIgnoreCase))
                return;

            if (!string.Equals(context.PrimaryEntityName, "msdyn_workorder", StringComparison.OrdinalIgnoreCase))
                return;

            if (!(context.InputParameters.Contains("Target") && context.InputParameters["Target"] is Entity target))
                return;

            // 🔥 Get current (old) status from DB
            var existing = service.Retrieve(
                "msdyn_workorder",
                target.Id,
                new ColumnSet("msdyn_systemstatus")
            );

            if (!existing.Contains("msdyn_systemstatus"))
                return;

            var oldStatus = existing.GetAttributeValue<OptionSetValue>("msdyn_systemstatus")?.Value;

            int POSTED = 690970004;
            int Unscheduled = 690970000;
            int Scheduled = 690970001;  
            int InProgress = 690970002;  
            int Completed = 690970003;  


            // ============================================
            // 🚫 If status field NOT being updated → Block
            // ============================================
            //if (!target.Contains("msdyn_systemstatus"))
            //{
            //    throw new InvalidPluginExecutionException(
            //        "❌ This Work Order is already posted and cannot be edited. You may only change the status to Closed or Cancelled."
            //    );
            //}

            var newStatus = target.GetAttributeValue<OptionSetValue>("msdyn_systemstatus")?.Value;

            // ============================================
            // ✅ Allow ONLY Posted → Closed
            // ============================================

            if (oldStatus == POSTED)
            {
                if (newStatus == Unscheduled || newStatus == Scheduled || newStatus == InProgress || newStatus == Completed)
                    throw new InvalidPluginExecutionException(
                        "❌ This Work Order is already posted and cannot be edited. You may only change the status to Closed or Cancelled."
                    );
                
                else
                {
                    return; // ✅ Allowed
                }
            }
            
        }
    }
}
