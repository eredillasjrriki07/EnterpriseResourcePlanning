using ERP.SharedKernel.Time;
using MasterData.Application.Abstractions;
using MasterData.Application.Audit;
using MasterData.Application.Common;

namespace MasterData.Application.UnitsOfMeasure.Classes;

public sealed class RenameUomClassHandler(IUomClassRepository classes, AuditTrail audit, IClock clock, IUnitOfWork uow)
{
    public async Task HandleAsync(Guid classId, RenameUomClassRequest input, CancellationToken ct)
    {
        var uomClass = await classes.GetByIdAsync(classId, ct)
            ?? throw ApplicationErrors.UomClassNotFound();

        classes.SetExpectedVersion(uomClass, input.Version);

        var before = uomClass.Name;
        uomClass.Rename(input.Name, clock);

        audit.Record("UomClassRenamed", AuditSubjects.UomClass, uomClass.Id,
            new { name = new { before, after = uomClass.Name } });

        await uow.SaveChangesAsync(ct);
    }
}
