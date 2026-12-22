using ERP.MasterData.Domain.BusinessPartners;
using ERP.MasterData.Domain.Common;
using ERP.SharedKernel.Ids;
using ERP.SharedKernel.Time;
using MasterData.Domain.Common;
using MasterData.Domain.Errors;

namespace MasterData.Domain.BusinessPartners;

public sealed class BusinessPartner : MasterDataAggregateRoot
{
    private readonly List<PartnerRole> _roles = [];
    private readonly List<PartyAddress> _addresses = [];
    private readonly List<PartyContactPoint> _contactPoints = [];
    private readonly List<PartyIdentifier> _identifiers = [];

    public PartnerCode PartnerCode { get; private set; } = null!;
    public PartyType PartyType { get; private set; }
    public string LegalName { get; private set; } = null!;
    public string DisplayName { get; private set; } = null!;
    public PartyStatus Status { get; private set; }
    public string? Notes { get; private set; }
    public string? ExternalReference { get; private set; }

    public CustomerProfile? CustomerProfile { get; private set; }
    public SupplierProfile? SupplierProfile { get; private set; }

    private BusinessPartner() { }

    private BusinessPartner(PartnerCode code, PartyType type, string legalName, string displayName, string? notes, string? externalReference, DateTimeOffset now) : base(GuidV7.New(), now)
    {
        PartnerCode = code;
        PartyType = type;
        LegalName = legalName;
        DisplayName = displayName;
        Notes = notes;
        ExternalReference = externalReference;
        Status = PartyStatus.Active;
    }

    public IReadOnlyCollection<PartnerRole> Roles => _roles.AsReadOnly();
    public IReadOnlyCollection<PartyAddress> Addresses => _addresses.AsReadOnly();
    public IReadOnlyCollection<PartyContactPoint> ContactPoints => _contactPoints.AsReadOnly();
    public IReadOnlyCollection<PartyIdentifier> Identifiers => _identifiers.AsReadOnly();

    public bool HasEnabledRole(RoleType type) =>
        _roles.Any(r => r.RoleType == type && r.Status == RoleStatus.Enabled);

    // ------------------------------lifecycle----------------------------------

    public static BusinessPartner Create(PartnerCode code, PartyType type, string legalName, string? displayName, string? notes, string? externalReference, IClock clock)
    {
        var now = clock.UtcNow;
        var legal = Guard.Text(legalName, "Legal name", 250);
        var display = Guard.OptionalText(displayName, "Display name", 250) ?? legal;

        var partner = new BusinessPartner(
            code, 
            type, 
            legal, 
            display,
            Guard.OptionalText(notes, "Notes", 2000),
            Guard.OptionalText(externalReference, "External reference", 100),
            now
        );

        partner.Raise(new BusinessPartnerCreated(GuidV7.New(), now, partner.Id, code.Value, type));
        return partner;
    }

    public void UpdateDetails(string legalName, string? displayName, string? notes, string? externalReference, IClock clock)
    {
        EnsureActive();

        var legal = Guard.Text(legalName, "Legal name", 250);
        var display = Guard.OptionalText(displayName, "Display name", 250) ?? legal;
        var newNotes = Guard.OptionalText(notes, "Notes", 2000);
        var newRef = Guard.OptionalText(externalReference, "External reference", 100);

        var changed = new List<string>();
        if (LegalName != legal) changed.Add(nameof(LegalName));
        if (DisplayName != display) changed.Add(nameof(DisplayName));
        if (Notes != newNotes) changed.Add(nameof(Notes));
        if (ExternalReference != newRef) changed.Add(nameof(ExternalReference));
        if (changed.Count == 0) return;

        LegalName = legal;
        DisplayName = display;
        Notes = newNotes;
        ExternalReference = newRef;
        Touch(clock.UtcNow);
        Raise(new BusinessPartnerUpdated(GuidV7.New(), clock.UtcNow, Id, changed));
    }

    /// <param name="hasTransactionReferences">Answer from IMasterDataUsageCheck, resolved by the handler.</param>
    public void ChangeCode(PartnerCode newCode, bool hasTransactionReferences, IClock clock)
    {
        EnsureActive();
        if (newCode == PartnerCode) return;
        if (hasTransactionReferences) throw MasterDataErrors.PartnerCodeImmutable();

        PartnerCode = newCode;
        Touch(clock.UtcNow);
        Raise(new BusinessPartnerUpdated(GuidV7.New(), clock.UtcNow, Id, [nameof(PartnerCode)]));
    }

    /// <summary>The "is it in use?" gate belongs to the handler (IMasterDataUsageCheck).</summary>
    public void Deactivate(IClock clock)
    {
        if (Status == PartyStatus.Inactive) throw MasterDataErrors.PartnerAlreadyInactive();
        Status = PartyStatus.Inactive;
        Touch(clock.UtcNow);
        Raise(new BusinessPartnerDeactivated(GuidV7.New(), clock.UtcNow, Id));
    }

    public void Reactivate(IClock clock)
    {
        if (Status == PartyStatus.Active) throw MasterDataErrors.PartnerAlreadyActive();
        Status = PartyStatus.Active;
        Touch(clock.UtcNow);
        Raise(new BusinessPartnerReactivated(GuidV7.New(), clock.UtcNow, Id));
    }

    // ---------------------------roles and profiles------------------------------------- 

    public void AddRole(RoleType type, IClock clock)
    {
        EnsureActive();
        var now = clock.UtcNow;
        var existing = _roles.FirstOrDefault(r => r.RoleType == type);

        if (existing is null) _roles.Add(PartnerRole.Create(Id, type, now));
        else if (existing.Status == RoleStatus.Enabled) throw MasterDataErrors.RoleAlreadyEnabled();
        else existing.Enable(now);

        if (type == RoleType.Customer) CustomerProfile ??= CustomerProfile.Create(Id);
        if (type == RoleType.Supplier) SupplierProfile ??= SupplierProfile.Create(Id);

        Touch(now);
        Raise(new BusinessPartnerRoleAdded(GuidV7.New(), now, Id, type));
    }

    /// <summary>Disables the role. The history and profile are kept so re-enabling restores the defaults.</summary>
    public void DisableRole(RoleType type, IClock clock)
    {
        EnsureActive();
        var role = _roles.FirstOrDefault(r => r.RoleType == type) ?? throw MasterDataErrors.RoleNotFound();
        if (role.Status == RoleStatus.Disabled) throw MasterDataErrors.RoleNotEnabled();

        role.Disable(clock.UtcNow);
        Touch(clock.UtcNow);
        Raise(new BusinessPartnerRoleRemoved(GuidV7.New(), clock.UtcNow, Id, type));
    }

    public void UpdateCustomerProfile(Guid? defaultBillToAddressId, Guid? defaultShipToAddressId, string? segment, IClock clock)
    {
        EnsureActive();
        if (!HasEnabledRole(RoleType.Customer)) throw MasterDataErrors.RoleRequired(nameof(RoleType.Customer));
        EnsureOwnAddress(defaultBillToAddressId);
        EnsureOwnAddress(defaultShipToAddressId);

        CustomerProfile!.Update(defaultBillToAddressId, defaultShipToAddressId, segment);
        Touch(clock.UtcNow);
        Raise(new BusinessPartnerUpdated(GuidV7.New(), clock.UtcNow, Id, [nameof(CustomerProfile)]));
    }

    public void UpdateSupplierProfile(Guid? defaultRemitToAddressId, Guid? defaultOrderAddressId, string? classification, IClock clock)
    {
        EnsureActive();
        if (!HasEnabledRole(RoleType.Supplier)) throw MasterDataErrors.RoleRequired(nameof(RoleType.Supplier));
        EnsureOwnAddress(defaultRemitToAddressId);
        EnsureOwnAddress(defaultOrderAddressId);

        SupplierProfile!.Update(defaultRemitToAddressId, defaultOrderAddressId, classification);
        Touch(clock.UtcNow);
        Raise(new BusinessPartnerUpdated(GuidV7.New(), clock.UtcNow, Id, [nameof(SupplierProfile)]));
    }

    // ---------------------------addresses------------------------------------- 

    public Guid AddAddress(AddressData data, IClock clock)
    {
        EnsureActive();
        var address = PartyAddress.Create(Id, data);

        // The first address of a type becomes the default for that type.
        if (!_addresses.Any(a => a.Type == address.Type)) address.IsDefault = true;
        if (address.IsDefault) ClearDefaults(address.Type, except: address.Id);

        _addresses.Add(address);
        Touch(clock.UtcNow);
        Raise(new PartyAddressChanged(GuidV7.New(), clock.UtcNow, Id, address.Id, ChangeKind.Created));
        return address.Id;
    }

    public void UpdateAddress(Guid addressId, AddressData data, IClock clock)
    {
        EnsureActive();
        var address = _addresses.FirstOrDefault(a => a.Id == addressId) ?? throw MasterDataErrors.AddressNotFound();

        address.Update(data);
        if (address.IsDefault) ClearDefaults(address.Type, except: address.Id);

        Touch(clock.UtcNow);
        Raise(new PartyAddressChanged(GuidV7.New(), clock.UtcNow, Id, addressId, ChangeKind.Updated));
    }

    public void RemoveAddress(Guid addressId, IClock clock)
    {
        EnsureActive();
        var address = _addresses.FirstOrDefault(a => a.Id == addressId) ?? throw MasterDataErrors.AddressNotFound();

        if (CustomerProfile?.References(addressId) == true || SupplierProfile?.References(addressId) == true)
            throw MasterDataErrors.AddressInUse();

        _addresses.Remove(address);
        Touch(clock.UtcNow);
        Raise(new PartyAddressChanged(GuidV7.New(), clock.UtcNow, Id, addressId, ChangeKind.Deleted));
    }

    // ---------------------------------------------------------------- contact points

    public Guid AddContactPoint(ContactPointData data, IClock clock)
    {
        EnsureActive();
        var point = PartyContactPoint.Create(Id, data);
        if (point.IsPreferred) ClearPreferred(point.Type, point.Usage, except: point.Id);

        _contactPoints.Add(point);
        Touch(clock.UtcNow);
        Raise(new PartyContactChanged(GuidV7.New(), clock.UtcNow, Id, point.Id, ChangeKind.Created));
        return point.Id;
    }

    public void UpdateContactPoint(Guid contactPointId, ContactPointData data, IClock clock)
    {
        EnsureActive();
        var point = _contactPoints.FirstOrDefault(c => c.Id == contactPointId) ?? throw MasterDataErrors.ContactPointNotFound();

        point.Update(data);
        if (point.IsPreferred) ClearPreferred(point.Type, point.Usage, except: point.Id);

        Touch(clock.UtcNow);
        Raise(new PartyContactChanged(GuidV7.New(), clock.UtcNow, Id, contactPointId, ChangeKind.Updated));
    }

    public void RemoveContactPoint(Guid contactPointId, IClock clock)
    {
        EnsureActive();
        var point = _contactPoints.FirstOrDefault(c => c.Id == contactPointId) ?? throw MasterDataErrors.ContactPointNotFound();

        _contactPoints.Remove(point);
        Touch(clock.UtcNow);
        Raise(new PartyContactChanged(GuidV7.New(), clock.UtcNow, Id, contactPointId, ChangeKind.Deleted));
    }

    // ------------------------------identifiers---------------------------------- 

    public Guid AddIdentifier(IdentifierData data, IClock clock)
    {
        EnsureActive();
        if (_identifiers.Any(i => i.Matches(data))) throw MasterDataErrors.IdentifierDuplicate();

        var identifier = PartyIdentifier.Create(Id, data);
        _identifiers.Add(identifier);
        Touch(clock.UtcNow);
        Raise(new PartyIdentifierChanged(GuidV7.New(), clock.UtcNow, Id, identifier.Id, ChangeKind.Created));
        return identifier.Id;
    }

    public void UpdateIdentifier(Guid identifierId, IdentifierData data, IClock clock)
    {
        EnsureActive();
        var identifier = _identifiers.FirstOrDefault(i => i.Id == identifierId) ?? throw MasterDataErrors.IdentifierNotFound();
        if (_identifiers.Any(i => i.Id != identifierId && i.Matches(data))) throw MasterDataErrors.IdentifierDuplicate();

        identifier.Update(data);
        Touch(clock.UtcNow);
        Raise(new PartyIdentifierChanged(GuidV7.New(), clock.UtcNow, Id, identifierId, ChangeKind.Updated));
    }

    public void RemoveIdentifier(Guid identifierId, IClock clock)
    {
        EnsureActive();
        var identifier = _identifiers.FirstOrDefault(i => i.Id == identifierId) ?? throw MasterDataErrors.IdentifierNotFound();

        _identifiers.Remove(identifier);
        Touch(clock.UtcNow);
        Raise(new PartyIdentifierChanged(GuidV7.New(), clock.UtcNow, Id, identifierId, ChangeKind.Deleted));
    }

    // -----------------------------helpers----------------------------------- 

    internal void EnsureActive()
    {
        if (Status != PartyStatus.Active) throw MasterDataErrors.PartnerInactive();
    }

    private void EnsureOwnAddress(Guid? addressId)
    {
        if (addressId.HasValue && _addresses.All(a => a.Id != addressId.Value))
            throw MasterDataErrors.AddressNotFound();
    }

    private void ClearDefaults(AddressType type, Guid except)
    {
        foreach (var a in _addresses.Where(a => a.Type == type && a.Id != except)) a.IsDefault = false;
    }

    private void ClearPreferred(ContactPointType type, ContactPointUsage usage, Guid except)
    {
        foreach (var c in _contactPoints.Where(c => c.Type == type && c.Usage == usage && c.Id != except))
            c.IsPreferred = false;
    }
}