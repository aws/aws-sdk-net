# DynamoDB benchmarks

[BenchmarkDotNet](https://github.com/dotnet/BenchmarkDotNet) benchmarks that compare the SDK's `DynamoDBContext`
with [EfficientDynamoDb](https://github.com/AllocZero/EfficientDynamoDb). They are EfficientDynamoDb's own
comparisons, with the same entity and values:

- `QueryBenchmark`: a Query that returns 10, 100 or 1000 items, as entities and through the low-level clients.
- `SaveBenchmark`: saving one item.

The responses are served from memory, so they need neither credentials nor a table.

```
dotnet run -c Release                           # everything
dotnet run -c Release -- --filter '*Save*'      # one class
```

Results are written to `BenchmarkDotNet.Artifacts/results`.
