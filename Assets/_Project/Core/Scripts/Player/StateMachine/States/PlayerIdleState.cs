namespace hazethedev.StateMachine
{
    public class PlayerIdleState : PlayerState
    {
        public PlayerIdleState(PlayerContext ctx, bool needsExitTime = false, bool isGhostState = false) : base(ctx, needsExitTime, isGhostState)
        {
        }
    }
}