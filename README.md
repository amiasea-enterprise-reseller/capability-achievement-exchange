# Capability Achievement Exchange

Capabilities produce achievements that are made available for further
processing by other capabilities. Emitters are domain workflow parts of a
larger, non-linear solution; entries can be reconciled rather than assuming
linear progression. Each capability's domain defines the structure of its
transient identities (for example, a listing or a product).

## Design decisions

- **Storage**: SQL Server. Achievements use a base table with concrete
  implementations per achievement type (EF inheritance mapping). No document
  database — nested objects are not the concern.
- **Migrations**: applied by a separate process (dedicated migration project
  and workflow resource, as with other capabilities).
- **Placement**: this is a capability. Other capabilities reference its
  Client project, not its data project — capability data stays proprietary.
- **Read API + UI**: may be defined separately for user interaction.

## Projects

Scaffolded after search-campaign, without features: Contract, Data,
Data.Migration, GQL.Client, Operation, Processing, Api, Ui, Worker, and the
four test projects — all under `Amiasea.Reseller.AchievementExchange.*`.
Implementation to follow.
