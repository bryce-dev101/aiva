using Aiva.Hub.Domain;
using Xunit;

namespace Aiva.Hub.UnitTests;

public sealed class DomainTests
{
    [Fact] public void Context_defaults_to_home_and_johannesburg() { var state = new ContextMode(); Assert.Equal(ContextModeKind.Home, state.Mode); Assert.Equal("Africa/Johannesburg", state.Timezone); }
    [Fact] public void Emotion_defaults_are_in_range() { var state = new EmotionState(); Assert.InRange(state.Warmth, 0, 1); Assert.InRange(state.Calmness, 0, 1); }
}
