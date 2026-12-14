using TMPro;
using UnityEngine;

namespace Aethernia
{
    public enum TypographyRole { Hud, Dialogue, Button, Notice, Heading, Title, Italic, Damage }

    public sealed class TypographyProfile : ScriptableObject
    {
        public TMP_FontAsset Body, Strong, Italic, Heading, Title;
        public Material HudMaterial, DialogueMaterial, ButtonMaterial, NoticeMaterial,
            HeadingMaterial, TitleMaterial, DamageMaterial;

        public void Apply(TMP_Text text, TypographyRole role)
        {
            var (font, material) = role switch
            {
                TypographyRole.Title => (Title, TitleMaterial),
                TypographyRole.Heading => (Heading, HeadingMaterial),
                TypographyRole.Dialogue => (Body, DialogueMaterial),
                TypographyRole.Button => (Strong, ButtonMaterial),
                TypographyRole.Notice => (Strong, NoticeMaterial),
                TypographyRole.Italic => (Italic, null),
                TypographyRole.Damage => (Strong, DamageMaterial),
                _ => (Body, HudMaterial)
            };
            if (font == null) return;
            text.font = font;
            text.fontSharedMaterial = material != null ? material : font.material;
            text.fontStyle = FontStyles.Normal;
            text.extraPadding = true;
        }
    }
}
