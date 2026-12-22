using Identity.Contracts.Permissions;
using static MasterData.Contracts.Permissions.MasterDataPermissions;

namespace MasterData.Contracts.Permissions;

// The full catalog of spec 8.2. Identity collects it at startup and shows it in the role editor.
public sealed class MasterDataPermissionProvider : IPermissionProvider
{
    public IEnumerable<PermissionDeclaration> GetPermissions() =>
    [
        new(BusinessPartnersView, "Search and view business partners"),
        new(BusinessPartnersCreate, "Create business partners", Requires: [BusinessPartnersView]),
        new(BusinessPartnersUpdate, "Edit business partner details and identifiers", Requires: [BusinessPartnersView]),
        new(BusinessPartnersDeactivate, "Deactivate business partners", Requires: [BusinessPartnersView]),
        new(BusinessPartnersReactivate, "Reactivate business partners", Requires: [BusinessPartnersView]),
        new(BusinessPartnersMerge, "Preview and merge duplicate business partners", Requires: [BusinessPartnersView]),
        new(BusinessPartnersImport, "Import business partners", Requires: [ImportsView]),
        new(BusinessPartnersExport, "Export business partners", Requires: [BusinessPartnersView]),

        new(CustomersView, "View customers and customer profiles"),
        new(CustomersCreate, "Add the Customer role to a business partner", Requires: [CustomersView]),
        new(CustomersUpdate, "Edit customer profiles", Requires: [CustomersView]),
        new(CustomersDeactivate, "Disable the Customer role", Requires: [CustomersView]),
        new(CustomersReactivate, "Re-enable the Customer role", Requires: [CustomersView]),

        new(SuppliersView, "View suppliers and supplier profiles"),
        new(SuppliersCreate, "Add the Supplier role to a business partner", Requires: [SuppliersView]),
        new(SuppliersUpdate, "Edit supplier profiles and supplier item references", Requires: [SuppliersView]),
        new(SuppliersDeactivate, "Disable the Supplier role", Requires: [SuppliersView]),
        new(SuppliersReactivate, "Re-enable the Supplier role", Requires: [SuppliersView]),

        new(AddressesView, "View business partner addresses"),
        new(AddressesCreate, "Add addresses", Requires: [AddressesView]),
        new(AddressesUpdate, "Edit addresses", Requires: [AddressesView]),
        new(AddressesDeactivate, "Retire addresses", Requires: [AddressesView]),
        new(AddressesReactivate, "Reactivate addresses", Requires: [AddressesView]),

        new(ContactsView, "View contact details and relationships"),
        new(ContactsCreate, "Add contact details and link contact persons", Requires: [ContactsView]),
        new(ContactsUpdate, "Edit contact details and relationships", Requires: [ContactsView]),
        new(ContactsDeactivate, "Remove contact details and relationships", Requires: [ContactsView]),
        new(ContactsReactivate, "Reactivate contact details and relationships", Requires: [ContactsView]),

        new(ItemsView, "Search and view items, products and services"),
        new(ItemsCreate, "Create items", Requires: [ItemsView]),
        new(ItemsUpdate, "Edit item details, identifiers, units and attributes", Requires: [ItemsView]),
        new(ItemsDeactivate, "Deactivate items", Requires: [ItemsView]),
        new(ItemsReactivate, "Reactivate items", Requires: [ItemsView]),
        new(ItemsImport, "Import items", Requires: [ImportsView]),
        new(ItemsExport, "Export items", Requires: [ItemsView]),

        new(ItemCategoriesView, "View item categories and attributes"),
        new(ItemCategoriesCreate, "Create item categories and attributes", Requires: [ItemCategoriesView]),
        new(ItemCategoriesUpdate, "Edit the category hierarchy and attributes", Requires: [ItemCategoriesView]),
        new(ItemCategoriesDeactivate, "Deactivate item categories and attributes", Requires: [ItemCategoriesView]),
        new(ItemCategoriesReactivate, "Reactivate item categories and attributes", Requires: [ItemCategoriesView]),
        new(ItemCategoriesImport, "Import item categories", Requires: [ImportsView]),
        new(ItemCategoriesExport, "Export item categories", Requires: [ItemCategoriesView]),

        new(UnitsOfMeasureView, "View unit classes, units and conversions"),
        new(UnitsOfMeasureCreate, "Create unit classes, units and conversions", Requires: [UnitsOfMeasureView]),
        new(UnitsOfMeasureUpdate, "Edit unit classes, units and conversions", Requires: [UnitsOfMeasureView]),
        new(UnitsOfMeasureDeactivate, "Retire units and conversions", Requires: [UnitsOfMeasureView]),
        new(UnitsOfMeasureReactivate, "Reactivate units", Requires: [UnitsOfMeasureView]),
        new(UnitsOfMeasureImport, "Import units and conversions", Requires: [ImportsView]),
        new(UnitsOfMeasureExport, "Export units and conversions", Requires: [UnitsOfMeasureView]),

        new(AttachmentsView, "View and download supporting documents"),
        new(AttachmentsManage, "Upload, edit and remove supporting documents", Requires: [AttachmentsView]),
        new(ImportsView, "View import batches and row results"),
        new(ImportsCommit, "Commit a validated import batch", Requires: [ImportsView]),
        new(ExportsView, "View export jobs and outcomes"),
        new(AuditView, "Query the master data audit history"),
        new(DuplicatesView, "View possible duplicates"),
        new(DuplicatesResolve, "Resolve possible duplicates without merging", Requires: [DuplicatesView]),
        new(DataQualityView, "View validation issues and data quality summaries")
    ];
}
