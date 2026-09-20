using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Clinic_BuisnessLayer;

public class PatientOwnerOrAdminHandler
    : AuthorizationHandler<PatientOwnerOrAdminRequirement, int>
{
    // resource = PatientID المطلوب الوصول له
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PatientOwnerOrAdminRequirement requirement,
        int patientId)
    {
        if (context.User.IsInRole("Admin"))
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }

        if (!context.User.IsInRole("Patient"))
            return Task.CompletedTask;

        var userIdClaim = context.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdClaim, out int userId))
            return Task.CompletedTask;

        var user = clsUsers.Find(userId);
        if (user == null)
            return Task.CompletedTask;

        var patient = clsPatients.FindByPersonID(user.PersonID);
        if (patient != null && patient.PatientID == patientId)
            context.Succeed(requirement);

        return Task.CompletedTask;
    }
}