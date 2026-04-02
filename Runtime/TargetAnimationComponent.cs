using BovineLabs.Reaction.Data.Core;
using BovineLabs.Timeline.Data;
using Unity.Properties;

namespace BovineLabs.Timeline.Targets
{
    public struct TargetAnimationComponent : IAnimatedComponent<Target>
    {
        [CreateProperty] public Target Value { get; set; }
    }
}
