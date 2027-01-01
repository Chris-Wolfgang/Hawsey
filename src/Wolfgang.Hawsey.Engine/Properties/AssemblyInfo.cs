using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Wolfgang.Hawsey.Engine.Tests.Unit")]

// The same unit tests, linked and run as a Native AOT binary, so they need the same internals.
[assembly: InternalsVisibleTo("Wolfgang.Hawsey.Engine.Tests.Aot")]

// The Coyote tests seed each deal from Coyote's own generator, so a failing schedule
// replays with the same cards.
[assembly: InternalsVisibleTo("Wolfgang.Hawsey.Engine.Tests.Concurrency")]

// The game page's bUnit tests use GameSession's internal constructor too (no AI pacing,
// seeded deal).
[assembly: InternalsVisibleTo("Wolfgang.Hawsey.UI.Shared.Tests.Unit")]

// GameSession's internal constructor (no AI pacing, seeded deal) lets the MAUI
// view-model tests drive whole games synchronously. That test project lives with the
// MAUI app on the dev/maui branch; the line stays here so merging main into dev/maui
// keeps it.
[assembly: InternalsVisibleTo("Wolfgang.Hawsey.UI.Maui.Tests.Unit")]
