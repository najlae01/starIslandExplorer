using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>A round's screen factory plus how the shell should look around it.</summary>
public sealed class RoundDefinition
{
    public readonly Func<RoundView> Create;
    public readonly RoundPresentation Presentation;

    public RoundDefinition(Func<RoundView> create, RoundPresentation presentation)
    {
        Create = create;
        Presentation = presentation ?? RoundPresentation.Default;
    }
}

/// <summary>
/// The blueprint's twelve round IDs mapped to independent layered screen compositions.
/// </summary>
public static class RoundCatalog
{
    public const string ValleyBackground = "Art/whispering_flowers_valley_background";
    public const string MountainBackground = "Art/star_mountain_lighthouse_background";

    static RoundPresentation At(string background) =>
        new RoundPresentation
        {
            Background = background, Progress = ProgressStyle.Lighthouse, OwnsControls = true,
            ShowSimsimSpeechPlaque = false,
            SimsimMin = new Vector2(.895f, .62f), SimsimMax = new Vector2(.995f, .835f)
        };

    static readonly Dictionary<string, RoundDefinition> Rounds = new Dictionary<string, RoundDefinition>
    {
        // Level 1: Luminous Sand Oasis
        ["l1_r1"] = new RoundDefinition(() => new PearlSoundStonesRound(), At(null)),
        ["l1_r2"] = new RoundDefinition(() => new BlendedTreasureChestRound(), At(null)),
        ["l1_r3"] = new RoundDefinition(() => new LastSoundShellRound(), At(null)),
        ["l1_r4"] = new RoundDefinition(() => new StarShapePathRound(), At(null)),

        // Level 2: Whispering Flowers Valley
        ["l2_r1"] = new RoundDefinition(() => new FlowerHeartMiddleSoundRound(), At(ValleyBackground)),
        ["l2_r2"] = new RoundDefinition(() => new PictureWordGardenRound(), At(ValleyBackground)),
        ["l2_r3"] = new RoundDefinition(() => new FriendlyAlienSoundsRound(), new RoundPresentation
        {
            Background = ValleyBackground,
            ShowShellSimsim = false,          // the round's own Simsim presents the sign
            Progress = ProgressStyle.Lighthouse,
            OwnsControls = true,
        }),
        ["l2_r4"] = new RoundDefinition(() => new LetterTrainRound(), At(ValleyBackground)),

        // Level 3: Star Mountain and the lighthouse
        ["l3_r1"] = new RoundDefinition(() => new LighthouseWordMirrorRound(), At(MountainBackground)),
        ["l3_r2"] = new RoundDefinition(() => new CloseStarEchoesRound(), At(MountainBackground)),
        ["l3_r3"] = new RoundDefinition(() => new LuminousLetterBridgeRound(), At(MountainBackground)),
        ["l3_r4"] = new RoundDefinition(() => new StoryPanelsRound(), At(MountainBackground)),
    };

    public static RoundDefinition For(BlueprintRound round)
    {
        if (round != null && round.id != null && Rounds.TryGetValue(round.id, out var definition))
            return definition;
        return new RoundDefinition(() => new PlaceholderChoiceRound("PLACEHOLDER"), RoundPresentation.Default);
    }
}
