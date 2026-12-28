# DynamoDB DataModel benchmarks

[BenchmarkDotNet](https://github.com/dotnet/BenchmarkDotNet) benchmarks for the two high-level DynamoDB APIs:

- `DynamoDBContextBenchmarks`: the object persistence API (`DynamoDBContext`).
- `TableBenchmarks`: the document API (`Table`).

The HTTP layer answers from memory, so they measure the SDK's own work and need neither credentials
nor a table. Query and Scan responses hold 100 items.

```
dotnet run -c Release                              # everything
dotnet run -c Release -- --filter '*Context*'      # one class
```

Results are written to `BenchmarkDotNet.Artifacts/results`.
