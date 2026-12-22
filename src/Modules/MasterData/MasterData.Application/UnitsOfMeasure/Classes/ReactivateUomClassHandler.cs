using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Audit;
using MasterData.Application.Common;
using MasterData.Domain.Common;

namespace MasterData.Application.UnitsOfMeasure.Classes;

public sealed class ReactivateUomClassHandler(IUomClassRepository classes, AuditTrail audit, IClock clock, IUnitOfWork uow)
{
    public async Task HandleAsync(Guid classId, CancellationToken ct)
    {
        var uomClass = await classes.GetByIdAsync(classId, ct)
            ?? throw ApplicationErrors.UomClassNotFound();

        if (uomClass.Status == ActiveStatus.Active)
            return;

        uomClass.Reactivate(clock);
        audit.Record("UomClassReactivated", AuditSubjects.UomClass, uomClass.Id);

        await uow.SaveChangesAsync(ct);
    }
}
