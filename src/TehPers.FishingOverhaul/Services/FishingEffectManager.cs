using System;
using TehPers.Core.Api.DI;
using TehPers.FishingOverhaul.Api;
using TehPers.FishingOverhaul.Api.Content;
using TehPers.FishingOverhaul.Api.Effects;
using StardewModdingAPI.Utilities;

namespace TehPers.FishingOverhaul.Services
{
    internal class FishingEffectManager
    {
        public ConditionsCalculator ConditionsCalculator { get; }
        public FishingEffectEntry Entry { get; }
        public IFishingEffect Effect { get; }
        private readonly PerScreen<bool> _Enabled = new PerScreen<bool>();
        public bool Enabled
        {
            get => _Enabled.Value;
            private set => _Enabled.Value = value;
        }

        public FishingEffectManager(
            IGlobalKernel kernel,
            ConditionsCalculator conditionsCalculator,
            FishingEffectEntry entry
        )
        {
            this.ConditionsCalculator = conditionsCalculator
                ?? throw new ArgumentNullException(nameof(conditionsCalculator));
            this.Entry = entry ?? throw new ArgumentNullException(nameof(entry));
            this.Effect = this.Entry.CreateEffect(kernel);
        }

        public bool? UpdateEnabled(FishingInfo fishingInfo)
        {
            switch (this.Enabled)
            {
                case false when this.ConditionsCalculator.IsAvailable(fishingInfo):
                    this.Enabled = true;
                    return true;
                case true when !this.ConditionsCalculator.IsAvailable(fishingInfo):
                    this.Enabled = false;
                    return false;
                default:
                    return null;
            }
        }
    }
}
