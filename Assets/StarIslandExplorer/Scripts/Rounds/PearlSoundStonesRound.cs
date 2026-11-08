using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Round 1 (l1_r1) "Pearl Sound Stones": listen, then drag pearls into the sound slots right to left.
/// Positions are normalized to the round's full-screen art layers.
/// </summary>
public sealed class PearlSoundStonesRound : RoundView
{
    const int SlotCount = 3;
    const int PearlCount = 5;
    static readonly Color FilledSlotTint = new Color(.22f, .62f, .82f, .22f);
    static readonly Color UsedPearlTint = new Color(.5f, .45f, .4f, .6f);

    protected override void Build()
    {
        Ui.Layer("Round1SoundPanelLayer", Stage, "Art/round1_sound_panel_layer");
        Ui.Layer("Round1EmptyPearlTrayLayer", Stage, "Art/round1_empty_pearl_tray_layer");
        Ui.HitArea("Round1PlaySound", Stage, new Vector2(.20f, .40f), new Vector2(.31f, .60f),
            () => Host.PlayAudio(Item.IsApproved ? Item.Raw.audio : null, 0), squash: false);

        var board = new DragBoard(Ui, Ctx.Canvas);
        board.SlotFilled += (slot, token) => Host.RecordInteraction("pearl placed");
        var advance = Ui.HitArea("Round1Continue", Stage,
            new Vector2(.82f, .12f), new Vector2(.95f, .22f), () => Host.SubmitAnswer(-1, null));
        Ui.Art("Round1ContinueArt", advance.transform, "Art/shared_confirm_button", Vector2.zero, Vector2.one, false);
        var caption = Ui.ArabicFitText("متابعة", advance.transform, 16, 30, Color.white,
            new Vector2(.12f, .16f), new Vector2(.88f, .84f));
        advance.interactable = false;
        caption.color = new Color(1f, 1f, 1f, .45f);
        board.SlotChanged += () =>
        {
            bool filled = true;
            foreach (var slot in board.Slots) filled &= !slot.IsEmpty;
            advance.interactable = filled;
            caption.color = filled ? Color.white : new Color(1f, 1f, 1f, .45f);
        };
        // Right to left: slot 0 is the rightmost.
        for (int i = 0; i < SlotCount; i++)
            board.AddSlot("Round1SoundSlot_" + i, Stage, new Vector2(.67f - i * .15f, .36f), new Vector2(.79f - i * .15f, .65f), FilledSlotTint);

        var tray = Resources.Load<Texture2D>("Art/round1_pearl_tray_layer");
        if (tray == null) return;
        var rects = new List<(Vector2 min, Vector2 max)>();
        for (int i = 0; i < PearlCount; i++)
        {
            var min = new Vector2(.255f + i * .103f, .11f);
            rects.Add((min, new Vector2(min.x + .09f, .26f)));
        }
        var sprites = ArtCrop.RoundedPieces(tray, rects, .35f);

        for (int i = 0; i < PearlCount; i++)
        {
            var (min, max) = rects[i];
            var used = Ui.Art("Round1PearlUsed_" + i, Stage, sprites[i], min, max, false);
            used.color = UsedPearlTint;
            board.AddToken("Round1Pearl_" + i, Stage, sprites[i], min, max, token =>
            {
                token.visibleAtRest = true;
                token.tapToPlace = true;
                token.restPlaceholder = used.gameObject;
            });
        }
    }
}
