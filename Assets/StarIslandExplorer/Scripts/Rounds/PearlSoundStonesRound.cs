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

    // Measured from the art, normalized (x from left, y from bottom).
    const float FirstPearlX = .2937f, PearlStepX = .1032f, PearlHalfWidth = .0526f, PearlMinY = .1052f, PearlMaxY = .2646f;
    const float FirstSocketX = .712f, SocketStepX = .151f, SocketHalfWidth = .063f, SocketMinY = .357f, SocketMaxY = .581f;

    // In the art's pixels for one crop (176 x 150): the pearl and the inside of its gold holder.
    const float CropWidth = 176f, CropHeight = 150f, PearlRadius = 63f, PearlCenterFromTop = 73f;

    protected override void Build()
    {
        Ui.Layer("Round1SoundPanelLayer", Stage, "Art/round1_sound_panel_layer");
        Ui.Layer("Round1EmptyPearlTrayLayer", Stage, "Art/round1_empty_pearl_tray_layer");
        Ui.HitArea("Round1PlaySound", Stage, new Vector2(.20f, .40f), new Vector2(.31f, .60f),
            () => Host.PlayAudio(Item.IsApproved ? Item.Raw.audio : null, 0), squash: false);

        // The blueprint shows the spoken word's picture with it, above the panel.
        Ui.Art("Round1WordFrame", Stage, "Art/shared_picture_card", new Vector2(.43f, .70f), new Vector2(.57f, .87f));
        string picture = Item.IsApproved ? Item.Raw.picture : null;
        if (UiKit.LoadSprite(picture) != null)
            Ui.Art("Round1WordPicture", Stage, picture, new Vector2(.46f, .73f), new Vector2(.54f, .84f));

        var board = new DragBoard(Ui, Ctx.Canvas);
        board.SlotFilled += (slot, token) => Host.RecordInteraction("pearl placed");
        // A word has 2 or 3 sounds, so one pearl is enough to answer; the count is what is checked.
        new LayeredRoundLayout(Ctx).ContinueWhenFilled(board, new Vector2(.82f, .12f), new Vector2(.95f, .22f),
            () => Host.SubmitAnswer(-1, Item.CheckSoundCount(board.FilledCount)), 1);
        // Right to left: slot 0 is the rightmost.
        for (int i = 0; i < SlotCount; i++)
        {
            float center = FirstSocketX - i * SocketStepX;
            board.AddSlot("Round1SoundSlot_" + i, Stage, new Vector2(center - SocketHalfWidth, SocketMinY), new Vector2(center + SocketHalfWidth, SocketMaxY));
        }

        var tray = Resources.Load<Texture2D>("Art/round1_pearl_tray_layer");
        if (tray == null) return;
        var rects = new List<(Vector2 min, Vector2 max)>();
        for (int i = 0; i < PearlCount; i++)
        {
            float center = FirstPearlX + i * PearlStepX;
            rects.Add((new Vector2(center - PearlHalfWidth, PearlMinY), new Vector2(center + PearlHalfWidth, PearlMaxY)));
        }
        var sprites = ArtCrop.Pieces(tray, rects, "pearl", PearlMask);

        for (int i = 0; i < PearlCount; i++)
        {
            var (min, max) = rects[i];
            var pearl = board.AddToken("Round1Pearl_" + i, Stage, sprites[i], min, max, token =>
            {
                token.visibleAtRest = true;
                token.tapToPlace = true;
                token.canRemoveFromSlot = true;
            });
            pearl.GetComponent<UnityEngine.UI.Image>().preserveAspect = true; // stays round in the larger socket
        }
    }

    // Keeps the pearl, the inside of its holder and the saturated gold petals; drops the pale stone.
    static float PearlMask(float x, float y, int width, int height, Color color)
    {
        float px = (x / width - .5f) * CropWidth;
        float py = (1f - y / height) * CropHeight;
        float pearl = Mathf.Clamp01(PearlRadius + .5f - Mathf.Sqrt(px * px + (py - PearlCenterFromTop) * (py - PearlCenterFromTop)));
        float holderX = px / 62f, holderY = (py - 100f) / 36f;
        float holder = holderX * holderX + holderY * holderY < 1f ? 1f : 0f;
        Color.RGBToHSV(color, out _, out float saturation, out _);
        float gold = py > 60f ? Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(.50f, .62f, saturation)) : 0f;
        return Mathf.Max(pearl, Mathf.Max(holder, gold));
    }
}
