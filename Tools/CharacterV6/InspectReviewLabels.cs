using System.Linq;using UnityEngine;using TMPro;
public static class CharacterV6InspectLabels{public static object Run(){return Object.FindObjectsByType<TextMeshPro>().Select(t=>new{t.text,p=t.transform.position.ToString("F2"),anchor=t.rectTransform.anchoredPosition3D.ToString("F2"),size=t.rectTransform.sizeDelta.ToString("F2"),t.fontSize,t.autoSizeTextContainer,t.enableAutoSizing}).ToArray();}}
