using Xunit;

// Avoid parallel integration tests mutating the same in-memory store / host timing.
[assembly: CollectionBehavior(DisableTestParallelization = true)]
