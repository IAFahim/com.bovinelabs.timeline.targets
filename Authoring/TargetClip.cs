using BovineLabs.Timeline.Authoring;
using BovineLabs.Reaction.Data.Core;
using BovineLabs.Reaction;
using BovineLabs.Reaction.Core;
using BovineLabs.Timeline.Targets;
using Unity.Entities;
using UnityEngine;
using UnityEngine.Timeline;

namespace BovineLabs.Timeline.Targets.Authoring
{
    public class TargetClip : DOTSClip, ITimelineClipAsset
    {
        [Tooltip("What should Target be set to on Instantiation.")]
        public Target target = Target.Target;

        public override double duration => 1;
        public ClipCaps clipCaps => ClipCaps.Looping;

        public override void Bake(Entity clipEntity, BakingContext context)
        {
            context.Baker.AddComponent(clipEntity, new TargetAnimationComponent { Value = target });
            base.Bake(clipEntity, context);
        }
    }
}
