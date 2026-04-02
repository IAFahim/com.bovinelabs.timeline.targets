using BovineLabs.Timeline.Authoring;
using System;
using System.ComponentModel;
using BovineLabs.Reaction.Data.Core;
using BovineLabs.Reaction.Authoring.Core;
using UnityEngine;
using UnityEngine.Timeline;

namespace BovineLabs.Timeline.Targets.Authoring
{
    [Serializable]
    [TrackClipType(typeof(TargetClip))]
    [TrackColor(0.8f, 0.1f, 0.3f)]
    [TrackBindingType(typeof(TargetsAuthoring))]
    [DisplayName("BovineLabs/Timeline/Gameplay/Target Selection")]
    public class TargetTrack : DOTSTrack
    {
        [Tooltip("What should Target be set to on Instantiation.")]
        public Target Target = Target.Target;

        protected override void Bake(BakingContext context)
        {
        }
    }
}
