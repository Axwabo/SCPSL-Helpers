using CustomPlayerEffects;
using InventorySystem.Items.MarshmallowMan;
using InventorySystem.Items.Usables.Scp244.Hypothermia;

namespace Axwabo.Helpers.PlayerInfo.Effect;

/// <summary>
/// A base class for storing information about a <see cref="StatusEffectBase"/>.
/// </summary>
/// <seealso cref="StandardEffectInfo"/>
public abstract class EffectInfoBase
{

    /// <summary>
    /// Creates a base object for storing information about an effect.
    /// </summary>
    /// <param name="isEnabled">Whether the effect is enabled.</param>
    /// <param name="duration">The duration of the effect.</param>
    /// <param name="intensity">The intensity of the effect.</param>
    protected EffectInfoBase(bool isEnabled, float duration, byte intensity)
    {
        IsEnabled = isEnabled;
        Duration = duration;
        Intensity = intensity;
    }

    /// <summary>Whether the effect is enabled.</summary>
    public bool IsEnabled { get; set; }

    /// <summary>The remaining time of the effect.</summary>
    public float Duration { get; set; }

    /// <summary>The intensity of the effect.</summary>
    public byte Intensity { get; set; }

    /// <summary>
    /// Applies the information to the effect on the given <paramref name="player"/>.
    /// </summary>
    /// <param name="player">The player to apply the effect to.</param>
    public abstract void ApplyTo(Player player);

    /// <summary>
    /// Gets the information about a <see cref="StatusEffectBase"/>.
    /// </summary>
    /// <param name="effect">The effect to get the information from.</param>
    /// <returns>The information about the effect.</returns>
    public static EffectInfoBase FromEffect(StatusEffectBase effect) => effect switch
    {
        Hypothermia h => (HypothermiaInfo) h,
        _ => (StandardEffectInfo) effect
    };

    /// <summary>
    /// Converts a <see cref="StatusEffectBase"/> enumerable to an <see cref="EffectInfoBase"/> list.
    /// </summary>
    /// <param name="effects">The effects to convert.</param>
    /// <returns>The list of converted effects.</returns>
    public static List<EffectInfoBase> EffectsToList(IEnumerable<StatusEffectBase> effects) => effects?.Select(FromEffect).ToList();

    /// <summary>
    /// Converts the <see cref="Type"/> of an <see cref="StatusEffectBase">effect object</see> to an <see cref="EffectType"/>.
    /// </summary>
    /// <param name="effect">The effect to get the type of.</param>
    /// <returns>The type of the effect.</returns>
    public static EffectType EffectInstanceToEffectType(StatusEffectBase effect) => effect switch
    {
        AmnesiaItems => EffectType.AmnesiaItems,
        AmnesiaVision => EffectType.AmnesiaVision,
        AnomalousRegeneration => EffectType.AnomalousRegeneration,
        AnomalousTarget => EffectType.AnomalousTarget,
        AntiScp207 => EffectType.AntiScp207,
        Asphyxiated => EffectType.Asphyxiated,
        BarbedWire => EffectType.BarbedWire,
        BecomingFlamingo => EffectType.BecomingFlamingo,
        Bleeding => EffectType.Bleeding,
        Blindness => EffectType.Blindness,
        Blurred => EffectType.Blurred,
        BodyshotReduction => EffectType.BodyshotReduction,
        Burned => EffectType.Burned,
        CardiacArrest => EffectType.CardiacArrest,
        Concussed => EffectType.Concussed,
        Corroding => EffectType.Corroding,
        DamageReduction => EffectType.DamageReduction,
        Deafened => EffectType.Deafened,
        Decontaminating => EffectType.Decontaminating,
        Disabled => EffectType.Disabled,
        Ensnared => EffectType.Ensnared,
        Exhausted => EffectType.Exhausted,
        Fade => EffectType.Fade,
        Flashed => EffectType.Flashed,
        FocusedVision => EffectType.FocusedVision,
        FogControl => EffectType.FogControl,
        Ghostly => EffectType.Ghostly,
        HeavyFooted => EffectType.HeavyFooted,
        Hemorrhage => EffectType.Hemorrhage,
        Hexed => EffectType.Hexed,
        Hypothermia => EffectType.Hypothermia,
        InsufficientLighting => EffectType.InsufficientLighting,
        Invigorated => EffectType.Invigorated,
        Invisible => EffectType.Invisible,
        Lightweight => EffectType.Lightweight,
        MarshmallowEffect => EffectType.MarshmallowEffect,
        Metal => EffectType.Metal,
        MouseLock => EffectType.MouseLock,
        MovementBoost => EffectType.MovementBoost,
        NightVision => EffectType.NightVision,
        OrangeCandy => EffectType.OrangeCandy,
        OrangeWitness => EffectType.OrangeWitness,
        PitDeath => EffectType.PitDeath,
        PocketCorroding => EffectType.PocketCorroding,
        Poisoned => EffectType.Poisoned,
        Prismatic => EffectType.Prismatic,
        RainbowTaste => EffectType.RainbowTaste,
        Scanned => EffectType.Scanned,
        Scp1344 => EffectType.Scp1344,
        Scp1344Detected => EffectType.Scp1344Detected,
        Scp1509Resurrected => EffectType.Scp1509Resurrected,
        Scp1576 => EffectType.Scp1576,
        Scp1853 => EffectType.Scp1853,
        Scp207 => EffectType.Scp207,
        Scp559Effect => EffectType.Scp559Effect,
        Scp956Target => EffectType.Scp956Target,
        SeveredEyes => EffectType.SeveredEyes,
        SeveredHands => EffectType.SeveredHands,
        SilentWalk => EffectType.SilentWalk,
        Sinkhole => EffectType.Sinkhole,
        SlowMetabolism => EffectType.SlowMetabolism,
        Slowness => EffectType.Slowness,
        Snowed => EffectType.Snowed,
        SoundtrackMute => EffectType.SoundtrackMute,
        SpawnProtected => EffectType.SpawnProtected,
        Spicy => EffectType.Spicy,
        Stained => EffectType.Stained,
        Strangled => EffectType.Strangled,
        SugarCrave => EffectType.SugarCrave,
        SugarHigh => EffectType.SugarHigh,
        SugarRush => EffectType.SugarRush,
        TemporaryBypass => EffectType.TemporaryBypass,
        Traumatized => EffectType.Traumatized,
        TraumatizedByEvil => EffectType.TraumatizedByEvil,
        Vitality => EffectType.Vitality,
        WhiteCandy => EffectType.WhiteCandy,
        _ => EffectType.None
    };

    /// <summary>
    /// Converts the <see cref="EffectType"/> to a <see cref="Type"/>.
    /// </summary>
    /// <param name="effectType">The effect type to convert.</param>
    /// <returns>The type of the effect.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the effect type is unknown.</exception>
    public static Type EffectTypeToSystemType(EffectType effectType) => effectType switch
    {
        EffectType.None => null,
        EffectType.AmnesiaItems => typeof(AmnesiaItems),
        EffectType.AmnesiaVision => typeof(AmnesiaVision),
        EffectType.AntiScp207 => typeof(AntiScp207),
        EffectType.Asphyxiated => typeof(Asphyxiated),
        EffectType.Bleeding => typeof(Bleeding),
#pragma warning disable CS0618
        EffectType.Blinded => typeof(Blurred),
#pragma warning restore CS0618
        EffectType.AnomalousRegeneration => typeof(AnomalousRegeneration),
        EffectType.AnomalousTarget => typeof(AnomalousTarget),
        EffectType.BecomingFlamingo => typeof(BecomingFlamingo),
        EffectType.Blindness => typeof(Blindness),
        EffectType.Blurred => typeof(Blurred),
        EffectType.BodyshotReduction => typeof(BodyshotReduction),
        EffectType.Burned => typeof(Burned),
        EffectType.CardiacArrest => typeof(CardiacArrest),
        EffectType.Concussed => typeof(Concussed),
        EffectType.Corroding => typeof(Corroding),
        EffectType.DamageReduction => typeof(DamageReduction),
        EffectType.Deafened => typeof(Deafened),
        EffectType.Decontaminating => typeof(Decontaminating),
        EffectType.Disabled => typeof(Disabled),
        EffectType.Ensnared => typeof(Ensnared),
        EffectType.Exhausted => typeof(Exhausted),
        EffectType.Fade => typeof(Fade),
        EffectType.Flashed => typeof(Flashed),
        EffectType.FocusedVision => typeof(FocusedVision),
        EffectType.FogControl => typeof(FogControl),
        EffectType.Ghostly => typeof(Ghostly),
        EffectType.HeavyFooted => typeof(HeavyFooted),
        EffectType.Hemorrhage => typeof(Hemorrhage),
        EffectType.Hypothermia => typeof(Hypothermia),
        EffectType.InsufficientLighting => typeof(InsufficientLighting),
        EffectType.Invigorated => typeof(Invigorated),
        EffectType.Invisible => typeof(Invisible),
        EffectType.Lightweight => typeof(Lightweight),
        EffectType.MarshmallowEffect => typeof(MarshmallowEffect),
        EffectType.Metal => typeof(Metal),
        EffectType.MovementBoost => typeof(MovementBoost),
        EffectType.NightVision => typeof(NightVision),
        EffectType.OrangeCandy => typeof(OrangeCandy),
        EffectType.OrangeWitness => typeof(OrangeWitness),
        EffectType.PitDeath => typeof(PitDeath),
        EffectType.PocketCorroding => typeof(PocketCorroding),
        EffectType.Poisoned => typeof(Poisoned),
        EffectType.Prismatic => typeof(Prismatic),
        EffectType.RainbowTaste => typeof(RainbowTaste),
        EffectType.Scanned => typeof(Scanned),
        EffectType.Scp1344 => typeof(Scp1344),
        EffectType.Scp1344Detected => typeof(Scp1344Detected),
        EffectType.Scp1509Resurrected => typeof(Scp1509Resurrected),
        EffectType.Scp1576 => typeof(Scp1576),
        EffectType.Scp1853 => typeof(Scp1853),
        EffectType.Scp207 => typeof(Scp207),
        EffectType.Scp559Effect => typeof(Scp559Effect),
        EffectType.Scp956Target => typeof(Scp956Target),
        EffectType.SeveredEyes => typeof(SeveredEyes),
        EffectType.SeveredHands => typeof(SeveredHands),
        EffectType.SilentWalk => typeof(SilentWalk),
        EffectType.Sinkhole => typeof(Sinkhole),
        EffectType.SlowMetabolism => typeof(SlowMetabolism),
        EffectType.Slowness => typeof(Slowness),
        EffectType.Snowed => typeof(Snowed),
        EffectType.SoundtrackMute => typeof(SoundtrackMute),
        EffectType.SpawnProtected => typeof(SpawnProtected),
        EffectType.Spicy => typeof(Spicy),
        EffectType.Stained => typeof(Stained),
        EffectType.Strangled => typeof(Strangled),
        EffectType.SugarCrave => typeof(SugarCrave),
        EffectType.SugarHigh => typeof(SugarHigh),
        EffectType.SugarRush => typeof(SugarRush),
        EffectType.TemporaryBypass => typeof(TemporaryBypass),
        EffectType.Traumatized => typeof(Traumatized),
        EffectType.TraumatizedByEvil => typeof(TraumatizedByEvil),
        EffectType.Vitality => typeof(Vitality),
        EffectType.WhiteCandy => typeof(WhiteCandy),
        EffectType.BarbedWire => typeof(BarbedWire),
        EffectType.Hexed => typeof(Hexed),
        EffectType.MouseLock => typeof(MouseLock),
        _ => throw new ArgumentOutOfRangeException(nameof(effectType), effectType, "Unknown effect type " + effectType)
    };

}
