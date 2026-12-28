using BenchmarkDotNet.Running;

// With no arguments, run everything instead of showing BenchmarkDotNet's interactive menu.
BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args.Length == 0 ? ["--filter", "*"] : args);
