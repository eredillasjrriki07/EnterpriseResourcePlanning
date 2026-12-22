namespace MasterData.Contracts.Directories;

// Contract copies of the Domain enums, so other modules never see a Domain type.

public enum PartnerKind { Organization, Person }
public enum PartnerRoleKind { Customer, Supplier }
public enum PartnerAddressKind { Registered, Office, Billing, Shipping, RemitTo }
public enum ItemKind { Stocked, NonStock, Service }
