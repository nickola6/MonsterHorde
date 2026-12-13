namespace MonsterHorde.Tests.EditMode
{
    /// <summary>
    /// Minimal marker type that can be created, referenced and deleted during the
    /// Agent System self-test cycle (Developer writes it, Reviewer verifies it).
    /// It deliberately contains no Unity API calls and no static state.
    /// </summary>
    public sealed class AgentSystemReadmeProbe
    {
        /// <summary>
        /// Returns the fixed marker line used by the Agent System self-test.
        /// </summary>
        /// <returns>The fixed marker line "Agent System readme probe".</returns>
        public string GetMarkerLine()
        {
            return "Agent System readme probe";
        }
    }
}
