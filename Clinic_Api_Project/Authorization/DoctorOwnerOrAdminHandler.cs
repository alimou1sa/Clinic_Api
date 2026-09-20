using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Clinic_BuisnessLayer;

public class DoctorOwnerOrAdminHandler
    : AuthorizationHandler<DoctorOwnerOrAdminRequirement, int>
{
   
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        DoctorOwnerOrAdminRequirement requirement,
        int doctorId)
    {
        if (context.User.IsInRole("Admin"))
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }

        if (!context.User.IsInRole("Doctor"))
            return Task.CompletedTask;

        var userIdClaim = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdClaim, out int userId))
            return Task.CompletedTask;

        var user = clsUsers.Find(userId);
        if (user == null)
            return Task.CompletedTask;

        var doctor = clsDoctor.FindByPersonID(user.PersonID);
        if (doctor != null && doctor.DoctorID == doctorId)
            context.Succeed(requirement);

        return Task.CompletedTask;
    }
}