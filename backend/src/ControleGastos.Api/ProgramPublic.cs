namespace ControleGastos.Api
{
    // Expose a public Program type so WebApplicationFactory<Program> in integration tests can reference it.
    // The real program is implemented via top-level statements in Program.cs; this partial class exists
    // solely to provide a public type for test factories.
    public partial class Program { }
}
