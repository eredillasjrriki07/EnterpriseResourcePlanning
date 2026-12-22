namespace MasterData.Contracts.Permissions;

public static class MasterDataPermissions
{
    // ---------- Business partners ----------
    public const string BusinessPartnersView = "master-data.business-partners.view";
    public const string BusinessPartnersCreate = "master-data.business-partners.create";
    public const string BusinessPartnersUpdate = "master-data.business-partners.update";
    public const string BusinessPartnersDeactivate = "master-data.business-partners.deactivate";
    public const string BusinessPartnersReactivate = "master-data.business-partners.reactivate";
    public const string BusinessPartnersMerge = "master-data.business-partners.merge";
    public const string BusinessPartnersImport = "master-data.business-partners.import";
    public const string BusinessPartnersExport = "master-data.business-partners.export";

    // ---------- Customer role ----------
    public const string CustomersView = "master-data.customers.view";
    public const string CustomersCreate = "master-data.customers.create";
    public const string CustomersUpdate = "master-data.customers.update";
    public const string CustomersDeactivate = "master-data.customers.deactivate";
    public const string CustomersReactivate = "master-data.customers.reactivate";

    // ---------- Supplier role ----------
    public const string SuppliersView = "master-data.suppliers.view";
    public const string SuppliersCreate = "master-data.suppliers.create";
    public const string SuppliersUpdate = "master-data.suppliers.update";
    public const string SuppliersDeactivate = "master-data.suppliers.deactivate";
    public const string SuppliersReactivate = "master-data.suppliers.reactivate";

    // ---------- Addresses and contacts ----------
    public const string AddressesView = "master-data.addresses.view";
    public const string AddressesCreate = "master-data.addresses.create";
    public const string AddressesUpdate = "master-data.addresses.update";
    public const string AddressesDeactivate = "master-data.addresses.deactivate";
    public const string AddressesReactivate = "master-data.addresses.reactivate";
    public const string ContactsView = "master-data.contacts.view";
    public const string ContactsCreate = "master-data.contacts.create";
    public const string ContactsUpdate = "master-data.contacts.update";
    public const string ContactsDeactivate = "master-data.contacts.deactivate";
    public const string ContactsReactivate = "master-data.contacts.reactivate";

    // ---------- Items ----------
    public const string ItemsView = "master-data.items.view";
    public const string ItemsCreate = "master-data.items.create";
    public const string ItemsUpdate = "master-data.items.update";
    public const string ItemsDeactivate = "master-data.items.deactivate";
    public const string ItemsReactivate = "master-data.items.reactivate";
    public const string ItemsImport = "master-data.items.import";
    public const string ItemsExport = "master-data.items.export";

    // ---------- Item categories ----------
    public const string ItemCategoriesView = "master-data.item-categories.view";
    public const string ItemCategoriesCreate = "master-data.item-categories.create";
    public const string ItemCategoriesUpdate = "master-data.item-categories.update";
    public const string ItemCategoriesDeactivate = "master-data.item-categories.deactivate";
    public const string ItemCategoriesReactivate = "master-data.item-categories.reactivate";
    public const string ItemCategoriesImport = "master-data.item-categories.import";
    public const string ItemCategoriesExport = "master-data.item-categories.export";

    // ---------- Units of measure ----------
    public const string UnitsOfMeasureView = "master-data.units-of-measure.view";
    public const string UnitsOfMeasureCreate = "master-data.units-of-measure.create";
    public const string UnitsOfMeasureUpdate = "master-data.units-of-measure.update";
    public const string UnitsOfMeasureDeactivate = "master-data.units-of-measure.deactivate";
    public const string UnitsOfMeasureReactivate = "master-data.units-of-measure.reactivate";
    public const string UnitsOfMeasureImport = "master-data.units-of-measure.import";
    public const string UnitsOfMeasureExport = "master-data.units-of-measure.export";

    // ---------- Supporting capabilities ----------
    public const string AttachmentsView = "master-data.attachments.view";
    public const string AttachmentsManage = "master-data.attachments.manage";
    public const string ImportsView = "master-data.imports.view";
    public const string ImportsCommit = "master-data.imports.commit";
    public const string ExportsView = "master-data.exports.view";
    public const string AuditView = "master-data.audit.view";
    public const string DuplicatesView = "master-data.duplicates.view";
    public const string DuplicatesResolve = "master-data.duplicates.resolve";
    public const string DataQualityView = "master-data.data-quality.view";
}
