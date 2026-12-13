using System.Text;
using RimWorld.Planet;
using UnityEngine;

namespace FCP.Core;

public abstract class AirshipState : IExposable
{
    protected Airship airship;

    protected AirshipState(Airship airship)
    {
        this.airship = airship;
    }

    protected AirshipState() { }

    // Called after loading to restore the airship reference
    public virtual void PostLoadInit(Airship airship)
    {
        this.airship = airship;
    }

    public virtual void AppendInspectString(StringBuilder builder)
    {
        if (airship?.Route is { } route)
            builder.AppendLine("FCP_Airship_Route".Translate(route.DisplayLabel));
    }

    public virtual void AppendDebugInspectString(StringBuilder builder) { }

    [CanBeNull]
    internal virtual WorldObject Dock => null;

    public abstract Vector3 DrawPosition { get; }
    public virtual void Tick(int delta) { }
    public abstract void OnEnter();
    public virtual void OnExit() { }

    public virtual void ExposeData() { }
}
