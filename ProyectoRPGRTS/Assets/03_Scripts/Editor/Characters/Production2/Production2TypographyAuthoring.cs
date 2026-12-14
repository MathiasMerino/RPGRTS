using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace Aethernia.Editor.Characters
{
    public static class Production2TypographyAuthoring
    {
        public const string ProfilePath = "Assets/24_Typography/Production2 Typography.asset";
        private const string Sdf = "Assets/24_Typography/SDF/";

        public static void Integrate()
        {
            var scene = EditorSceneManager.OpenScene(Production2Builder.ScenePath);
            var profile = AssetDatabase.LoadAssetAtPath<TypographyProfile>(ProfilePath);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<TypographyProfile>();
                profile.Body = Asset<TMP_FontAsset>("Aethernia Body SDF.asset");
                profile.Strong = Asset<TMP_FontAsset>("Aethernia Body Strong SDF.asset");
                profile.Italic = Asset<TMP_FontAsset>("Aethernia Body Italic SDF.asset");
                profile.Heading = Asset<TMP_FontAsset>("Aethernia Heading SDF.asset");
                profile.Title = Asset<TMP_FontAsset>("Aethernia Title SDF.asset");
                profile.HudMaterial = Asset<Material>("Aethernia Body SDF - HUD.mat");
                profile.DialogueMaterial = Asset<Material>("Aethernia Body SDF - Dialogo.mat");
                profile.ButtonMaterial = Asset<Material>("Aethernia Body Strong SDF - Boton.mat");
                profile.NoticeMaterial = Asset<Material>("Aethernia Body Strong SDF - Aviso.mat");
                profile.DamageMaterial = Asset<Material>("Aethernia Body Strong SDF - Dano.mat");
                profile.HeadingMaterial = Asset<Material>("Aethernia Heading SDF - Subtitulo.mat");
                profile.TitleMaterial = Asset<Material>("Aethernia Title SDF - Titulo Oro.mat");
                AssetDatabase.CreateAsset(profile, ProfilePath);
                AssetDatabase.SaveAssets();
            }
            T[] Find<T>() where T : Component => scene.GetRootGameObjects()
                .SelectMany(g => g.GetComponentsInChildren<T>(true)).ToArray();
            var front = Find<DemoFrontEnd>().Single();
            var hud = Find<VerticalSliceHud>().Single();
            Bind(front, nameof(DemoFrontEnd.Typography), profile);
            Bind(front, nameof(DemoFrontEnd.Font), profile.Body);
            var cargo = Find<LostCargoView>().Single();
            hud.CompactView.WindowTitle.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, 40);
            var adapters = Find<LegacySdfPresenter>();
            foreach (var view in adapters)
            {
                var role = view.Source == hud.CompactView.WindowTitle ? TypographyRole.Heading
                    : view.Source.GetComponentInParent<Button>(true) != null ? TypographyRole.Button
                    : view.Source == hud.CompactView.Feedback ? TypographyRole.Notice
                    : view.Source == cargo.DialogueText ? TypographyRole.Dialogue : TypographyRole.Hud;
                profile.Apply(view.Target, role);
                PrefabUtility.RecordPrefabInstancePropertyModifications(view.Target);
            }
            foreach (var presenter in Find<CombatFeedbackPresenter>()) Bind(presenter, "typography", profile);
            foreach (var canvas in Find<Canvas>())
            {
                canvas.pixelPerfect = false;
                PrefabUtility.RecordPrefabInstancePropertyModifications(canvas);
            }
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("P2_FAIL typography scene save");
            AssetDatabase.SaveAssets();
            scene = EditorSceneManager.OpenScene(Production2Builder.ScenePath);
            var savedFront = Find<DemoFrontEnd>().Single();
            using var feedback = new SerializedObject(Find<CombatFeedbackPresenter>().Single());
            if (savedFront.Typography == null || savedFront.Font != savedFront.Typography.Body
                || feedback.FindProperty("typography").objectReferenceValue != savedFront.Typography)
                throw new InvalidOperationException("P2_FAIL typography references did not persist");
            Debug.Log("P2_TYPOGRAPHY bound " + adapters.Length + " legacy labels; " + scene.path);
        }

        private static void Bind(Component component, string property, UnityEngine.Object asset)
        {
            using var serialized = new SerializedObject(component);
            serialized.FindProperty(property).objectReferenceValue = asset;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.RecordPrefabInstancePropertyModifications(component);
        }

        private static T Asset<T>(string name) where T : UnityEngine.Object =>
            AssetDatabase.LoadAssetAtPath<T>(Sdf + name) ?? throw new InvalidOperationException("P2_FAIL missing typography " + name);
    }
}
