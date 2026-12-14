using Mirror;
using UnityEngine;

public class DropperLever : Item
{
    [SyncVar(hook = nameof(OnPulledChanged))]
    private bool isPulled = false;

    // private Animator anim;

    // private void Awake()
    // {
    //     anim = GetComponentInChildren<Animator>();
    // }

    public override void OnStartServer()
    {
        base.OnStartServer();
        isPulled = false;
        SubscribeDropper();
    }

    public override void OnStopServer()
    {
        if (Dropper.instance != null)
        {
            Dropper.instance.OnDropFinished -= HandleDropFinished;
        }

        base.OnStopServer();
    }

    public override void OnStartClient()
    {
        base.OnStartClient();
        ApplyAnimation(isPulled);
    }

    [Server]
    private void SubscribeDropper()
    {
        if (Dropper.instance == null) return;
        Dropper.instance.OnDropFinished -= HandleDropFinished;
        Dropper.instance.OnDropFinished += HandleDropFinished;
    }

    private void ApplyAnimation(bool pulled)
    {
        // if (anim == null) return;
        // anim.SetBool("IsPulled", pulled);
    }

    private void OnPulledChanged(bool oldValue, bool newValue)
    {
        ApplyAnimation(newValue);
    }

    private bool CanPullLever()
    {
        if (isPulled) return false;
        if (Dropper.instance == null || string.IsNullOrEmpty(Dropper.instance.dropChain)) return false;
        return true;
    }

    public override void Picked(IHolder holder)
    {
        if (holder == null || !CanPullLever()) return;
        CmdPullLever();
    }

    public override void Touched(Player source)
    {
        if (source == null || !CanPullLever()) return;
        CmdPullLever();
    }

    [Command(requiresAuthority = false)]
    private void CmdPullLever()
    {
        if (isPulled || Dropper.instance == null) return;

        SubscribeDropper();
        if (!Dropper.instance.StartDrop()) return;

        isPulled = true;
    }

    [Server]
    private void HandleDropFinished()
    {
        isPulled = false;
    }
}
