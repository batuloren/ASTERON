using System.Collections.Concurrent;
using Microsoft.AspNetCore.Components.Server.Circuits;

namespace Asteron.WebUI.Auth;

public class TabSessionTracker : CircuitHandler
{
    // Aktif açık sekme/circuit sayısını veya durumunu tutar
    private readonly ConcurrentDictionary<string, bool> _activeCircuits = new();

    public override Task OnCircuitOpenedAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        _activeCircuits[circuit.Id] = true;
        return Task.CompletedTask;
    }

    public override Task OnCircuitClosedAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        // Sekme kapandığında veya circuit sonlandığında düşmüş olarak işaretle
        _activeCircuits.TryRemove(circuit.Id, out _);
        return Task.CompletedTask;
    }

    public bool IsCircuitActive(string circuitId) => _activeCircuits.ContainsKey(circuitId);
}