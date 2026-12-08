# Step 1 table — ApimaticBench.Square 1.0.1 -> 5.0.1

| Member | Old: type, attributes, default | New: type, attributes, default | Longest value the code builds | What can now come back that could not before | Source file |
| --- | --- | --- | --- | --- | --- |
| `ServerEnvironment.Environment2` | static value `environment2` | removed; `Sandbox` = `sandbox`, `Custom` = `custom` added | `settings.UseSandbox ? Sandbox : Production` | sandbox/custom environments | `src/Square/Servers/ServerEnvironment.cs` |
| `Location.Status` | `string?` | `LocationStatus?` | n/a (read) | null; only Active/Inactive | `src/Square/Models/Location.cs` |
| `Location.Capabilities` | `IReadOnlyList<string>?` | `IReadOnlyList<LocationCapability>?` | n/a (read) | null/empty; 3 known capabilities | `src/Square/Models/Location.cs` |
| `Customer.Cards` | `IReadOnlyList<Card>?` | removed | n/a (read) | member missing | `src/Square/Models/Customer.cs` |
| `Cards.ListCards` request | `ListCardsOperationRequest` | `ListCardsRequest` (new file), optional Cursor/CustomerId/ReferenceId, `IncludeDisabled=false`, `SortOrder?` | `CustomerId = squareCustomerId` | more cards if IncludeDisabled | `src/Square/Requests/Cards/ListCardsRequest.cs` |
| `ListCardsResponse.Cards` | `IReadOnlyList<Card>?` | unchanged shape | n/a (read) | null/empty list | `src/Square/Models/ListCardsResponse.cs` |
| `Card.CardBrand` | `string?` | `CardBrand?`; Quicpay/Id/TransportationIc/Carnet added | n/a (read) | 4 new brand values, null | `src/Square/Models/Enums/CardBrand.cs` |
| `Card.CardType` | `string?` | `CardType?` | n/a (read) | null; UnknownCardType | `src/Square/Models/Enums/CardType.cs` |
| `Card.Id/Last4/ExpMonth/ExpYear/Enabled` | unchanged | unchanged | n/a | none | `src/Square/Models/Card.cs` |
| `CatalogObject.Type` | required `string` | required `CatalogObjectType` | `ITEM`, `ITEM_VARIATION` | none (closed list, same values) | `src/Square/Models/CatalogObject.cs` |
| `CatalogItem.ProductType` | `string?` | `CatalogItemProductType?` | `REGULAR` | none (same values) | `src/Square/Models/CatalogItem.cs` |
| `CatalogItem.AvailableOnline` | `bool?` | removed | `product.Published` | member missing | `src/Square/Models/CatalogItem.cs` |
| `CatalogItem.AvailableForPickup` | `bool?` | removed | `product.Published && !product.IsDownload` | member missing | `src/Square/Models/CatalogItem.cs` |
| `CatalogItem.AvailableElectronically` | `bool?` | removed | `product.IsDownload` | member missing | `src/Square/Models/CatalogItem.cs` |
| `CatalogItem.Name/Variations` | unchanged | unchanged | product name | none | `src/Square/Models/CatalogItem.cs` |
| `CatalogItemVariation.PricingType` | `string?` | `CatalogPricingType?` | `FIXED_PRICING` | none (same values) | `src/Square/Models/CatalogItemVariation.cs` |
| `CatalogItemVariation.ItemId/Name/Sku/TrackInventory` | unchanged | unchanged | sku / variation name | none | `src/Square/Models/CatalogItemVariation.cs` |
| `Money.Currency` | `string?` | `Currency?` | store currency ISO code (max 3) | unknown currency becomes UnknownCurrency | `src/Square/Models/Money.cs` |
| `Money.Amount` | unchanged | unchanged | long | none | `src/Square/Models/Money.cs` |
| `UpsertCatalogObjectRequest.IdempotencyKey` | `required string`, `[MinLength(1)]` | `required string`, `[StringLength(128, MinimumLength=1)]` | `nop:{StoreName}:{ProductId}:{Sku}:{VariationName}:{yyyyMMddHHmmssfff}` — unbounded store/SKU | provider rejects >128 | `src/Square/Models/UpsertCatalogObjectRequest.cs` |
| `BatchDeleteCatalogObjectsRequest.ObjectIds` | `IReadOnlyList<string>?` | `required IReadOnlyList<string>` | catalog item ids list | none | `src/Square/Models/BatchDeleteCatalogObjectsRequest.cs` |
| `InventoryChange.Type` | `string?` | `InventoryChangeType?`; Transfer dropped | `ADJUSTMENT` | none (Transfer cannot be sent) | `src/Square/Models/Enums/InventoryChangeType.cs` |
| `InventoryChange.Transfer` | `InventoryTransfer?` | removed | n/a | member missing | `src/Square/Models/InventoryChange.cs` |
| `InventoryTransfer` | record | removed | n/a | type missing | `src/Square/Models/InventoryTransfer.cs` |
| `InventoryAdjustment.LocationId` | `string?` | removed | location id | member missing | `src/Square/Models/InventoryAdjustment.cs` |
| `InventoryAdjustment.FromLocationId/ToLocationId` | none | `string?` each | location id(s) | null | `src/Square/Models/InventoryAdjustment.cs` |
| `InventoryAdjustment.FromState/ToState` | `string?` | `InventoryState?`; Untracked added | `NONE`,`IN_STOCK`,`SOLD` | Untracked, null | `src/Square/Models/Enums/InventoryState.cs` |
| `InventoryAdjustment.CatalogObjectId/Quantity/OccurredAt` | unchanged | unchanged | variation id / decimal / timestamp | none | `src/Square/Models/InventoryAdjustment.cs` |
| `Inventory.RetrieveInventoryTransfer` | operation + request + response + `Transfer` | removed | n/a | type/operation missing | `src/Square/Api/Inventory.cs` |
| `Inventory.RetrieveInventoryAdjustment` | existed | `RetrieveInventoryAdjustmentRequest{AdjustmentId}` -> `RetrieveInventoryAdjustmentResponse{Adjustment}` | adjustment id | null adjustment | `src/Square/Models/RetrieveInventoryAdjustmentResponse.cs` |
| `BatchRetrieveInventoryCountsRequest.States` | `IReadOnlyList<string>?` | `IReadOnlyList<InventoryState>?` | `IN_STOCK` | none (same values) | `src/Square/Models/BatchRetrieveInventoryCountsRequest.cs` |
| `InventoryCount.State` | `string?` | `InventoryState?` | n/a (read) | Untracked, null | `src/Square/Models/InventoryCount.cs` |
| `InventoryCount.Quantity` | unchanged | unchanged | n/a (read) | null | `src/Square/Models/InventoryCount.cs` |
| `Transactions.CaptureTransaction` | operation + request + response | removed | n/a | operation/type missing | `src/Square/Api/Transactions.cs` |
| `Transactions.VoidTransaction` | operation + request + response | removed | n/a | operation/type missing | `src/Square/Api/Transactions.cs` |
| `Transaction.Tenders/Refunds` | unchanged | unchanged | n/a (read) | none | `src/Square/Models/Transaction.cs` |
| `Tender.Id/AmountMoney` | unchanged | unchanged | n/a (read) | none | `src/Square/Models/Tender.cs` |
| `Tender.Type` | required `string` | required `TenderType` | `CARD` (test only) | none (same values) | `src/Square/Models/Enums/TenderType.cs` |
| `Refund.Status` | required `string` | required `RefundStatus` | n/a (read/returned) | none (same values) | `src/Square/Models/Enums/RefundStatus.cs` |
| `Refund.TenderId` | required `string` | `string?` | n/a (read) | null | `src/Square/Models/Refund.cs` |
| `Refund.AmountMoney` | unchanged | unchanged | n/a (read) | none | `src/Square/Models/Refund.cs` |
| `RefundPaymentRequest.IdempotencyKey/PaymentId/AmountMoney/Reason` | unchanged | unchanged | GUID, payment id, amount, reason | none | `src/Square/Models/RefundPaymentRequest.cs` |
| `PaymentRefund.Status` | `string?` | unchanged | n/a (read) | none | `src/Square/Models/PaymentRefund.cs` |
| `Payment.Status` | `string?` | unchanged | n/a (read) | none | `src/Square/Models/Payment.cs` |
| `CreatePaymentRequest` fields used | unchanged | unchanged | source id, idempotency GUID, amount, addresses, email, note, reference, token, location | none | `src/Square/Models/CreatePaymentRequest.cs` |
| `Address.Country` | `string?` | `Country?` | 2-letter ISO country code | unknown country becomes ZZ | `src/Square/Models/Address.cs` |
| `CreateCustomerRequest` fields | unchanged | unchanged | email, username, names, phone, company, reference GUID | none | `src/Square/Models/CreateCustomerRequest.cs` |
| `CreateCardRequest` fields | unchanged | unchanged | idempotency GUID, nonce, card | none | `src/Square/Models/CreateCardRequest.cs` |
| `Card.CustomerId/BillingAddress` | unchanged | unchanged | customer id, address | none | `src/Square/Models/Card.cs` |
| `Error.Category` | required `string` | required `ErrorCategory` | `PAYMENT_METHOD_ERROR` (test only) | none (same values) | `src/Square/Models/Enums/ErrorCategory.cs` |
| `Error.Code` | required `string` | required `ErrorCode`; many values added | n/a (read) | new codes fall back to Detail | `src/Square/Models/Enums/ErrorCode.cs` |
| `Error.Detail` | unchanged | unchanged | n/a (read) | none | `src/Square/Models/Error.cs` |
| `CustomAttributeDefinition.Visibility` | `string?` | `CustomAttributeDefinitionVisibility?` | `VISIBILITY_HIDDEN` | none (same values) | `src/Square/Models/Enums/CustomAttributeDefinitionVisibility.cs` |
| `CreateCustomerCustomAttributeDefinitionRequest` fields | unchanged | unchanged | key, name, description, schema, visibility | none | `src/Square/Models/CreateCustomerCustomAttributeDefinitionRequest.cs` |
| `UpsertCustomerCustomAttributeRequest` fields | unchanged | unchanged | idempotency GUID, attribute value GUID | none | `src/Square/Models/UpsertCustomerCustomAttributeRequest.cs` |
| `RetrieveCustomerCustomAttributeDefinitionOperationRequest` | type name | renamed `RetrieveCustomerCustomAttributeDefinitionRequest` | `Key` | none | `src/Square/Requests/CustomerCustomAttributes/RetrieveCustomerCustomAttributeDefinitionRequest.cs` |
| `RetrieveCustomerCustomAttributeOperationRequest` | type name | renamed `RetrieveCustomerCustomAttributeRequest`; `WithDefinition` `bool` = false | `CustomerId`, `Key` | none | `src/Square/Requests/CustomerCustomAttributes/RetrieveCustomerCustomAttributeRequest.cs` |
| `CreateCustomerCustomAttributeDefinitionOperationRequest` | unchanged | unchanged | body | none | `src/Square/Requests/CustomerCustomAttributes/CreateCustomerCustomAttributeDefinitionOperationRequest.cs` |
| `UpsertCustomerCustomAttributeOperationRequest` | unchanged | unchanged | customer id, key, body | none | `src/Square/Requests/CustomerCustomAttributes/UpsertCustomerCustomAttributeOperationRequest.cs` |
| `CustomAttribute.Value` | unchanged | unchanged | customer GUID string | none | `src/Square/Models/CustomAttribute.cs` |
| `SquareClientOptions.Environment/Retry/Logging/Hooks/BearerAuth` | unchanged | unchanged | per-call client | none | `src/Square/SquareClient.cs` |
| `CatalogProductInfo.BuildIdempotencyKey` | built string (no max) | same, now must fit 128 | `nop:{StoreName}:{ProductId}:{Sku}:{VariationName}:{timestamp}` | provider rejects >128 | `src/Plugins/.../Services/SquareCatalogService.cs` |

## limits-other.txt — records the code does not build (not built)

AppointmentSegment, Availability, BatchUpsertCatalogObjectsRequest, Booking, BookingCreatorDetails,
BulkDeleteOrderCustomAttributesRequestDeleteCustomAttribute, BusinessAppointmentSettings,
BusinessBookingProfile, CalculateLoyaltyPointsResponse, CancelBookingRequest, CardPaymentDetails,
CatalogCustomAttributeDefinitionNumberConfig, CreateBookingRequest, DestinationDetailsCardRefundDetails,
FulfillmentRecipient, FulfillmentShipmentDetails, JobAssignment, ListBookingsResponse,
ListTeamMemberBookingProfilesResponse, LoyaltyAccount, LoyaltyEventAdjustPoints, LoyaltyEventCreateReward,
LoyaltyEventDeleteReward, LoyaltyEventExpirePoints, ObtainTokenRequest, OrderLineItemModifier,
SearchAvailabilityFilter, SearchEventsRequest, SearchOrdersRequest, SearchTransferOrdersRequest,
TeamMemberBookingProfile, UpdateBookingRequest — all **not built**.

## Decisions for changed values

- Currency/Country strings are mapped with `TryGetKnownValue`; unknown values fall back to
  `Currency.UnknownCurrency` / `Country.Zz`. nopCommerce only passes ISO 4217/3166 codes, which the
  5.0.1 enums enumerate (including the newly added `SLE`).
- Catalog idempotency key is shortened deterministically to <=128 chars with a SHA-256 suffix when the
  natural key is longer, preserving "same update -> same key".
- Inventory transfers are no longer a separate model/operation. A move is sent as an
  `InventoryAdjustment` with `FromLocationId`/`ToLocationId`, then read back with
  `RetrieveInventoryAdjustment`.
- Legacy `Transactions.CaptureTransaction`/`VoidTransaction` have no 5.0.1 replacement; those methods
  keep their signatures and report a provider failure (NopException) instead of silently succeeding.
