namespace ERP.MasterData.Domain.Common;

public enum PartyType { Organization = 1, Person = 2 }
public enum PartyStatus { Active = 1, Inactive = 2 }
public enum RoleType { Customer = 1, Supplier = 2 }
public enum RoleStatus { Enabled = 1, Disabled = 2 }

public enum AddressType { Registered = 1, Office = 2, Billing = 3, Shipping = 4, RemitTo = 5 }
public enum ContactPointType { Email = 1, Phone = 2, Website = 3 }
public enum ContactPointUsage { General = 1, Sales = 2, Purchasing = 3, Billing = 4, Support = 5 }
public enum PartyIdentifierType { TaxId = 1, Vat = 2, CompanyRegistration = 3, NationalId = 4, Other = 5 }

public enum RelationshipType { ContactFor = 1, ParentOrganization = 2, BillTo = 3, ShipTo = 4, RemitTo = 5 }

public enum ItemType { Stocked = 1, NonStock = 2, Service = 3 }
public enum ItemStatus { Active = 1, Inactive = 2 }
public enum ItemIdentifierType { Gtin = 1, Barcode = 2, ManufacturerPartNumber = 3, Other = 4 }

public enum DimensionType { Count = 1, Length = 2, Mass = 3, Area = 4, Volume = 5, Time = 6 }
public enum ActiveStatus { Active = 1, Inactive = 2 }
public enum ConversionStatus { Active = 1, Retired = 2 }

public enum AttributeDataType { Text = 1, Number = 2, Boolean = 3, Date = 4, Lookup = 5 }

public enum AttachmentOwnerType { BusinessPartner = 1, Item = 2 }

public enum ImportEntityKind { BusinessPartner = 1, Item = 2 }
public enum ImportBatchStatus { Uploaded = 1, Validated = 2, Committed = 3, Cancelled = 4, Failed = 5 }
public enum ImportRowOutcome { Created = 1, Updated = 2, Skipped = 3, Failed = 4 }

public enum ChangeKind { Created = 1, Updated = 2, Deleted = 3 }
