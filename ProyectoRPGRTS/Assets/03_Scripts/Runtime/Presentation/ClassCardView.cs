using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Aethernia
{
    public sealed class ClassCardView : MonoBehaviour
    {
        public bool UsePortrait;public Image Figure,Outline;public TMP_Text Title,Role,Selection;public Button Button;
        public void Bind(ClassPresentation art,System.Action select,TypographyProfile typography=null)
        {Figure.sprite=UsePortrait&&art.Portrait!=null?art.Portrait:art.Figure;Figure.preserveAspect=true;Title.text=art.Title;Role.text=art.Role;if(typography!=null){typography.Apply(Title,TypographyRole.Heading);Title.fontSize=20;Title.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,32);}typography?.Apply(Role,TypographyRole.Hud);typography?.Apply(Selection,TypographyRole.Button);Button.onClick.AddListener(()=>select());}
        public void Select(bool selected)
        {Outline.enabled=selected;Selection.text=selected?"SELECCIONADO":"ELEGIR CLASE";Selection.color=selected?new Color(.88f,.74f,.46f):new Color(.7f,.7f,.67f);}
    }
}
