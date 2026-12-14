using System.Collections;
using System.IO;
using Aethernia.Hd2d.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Aethernia.Hd2d.Tests
{
    public sealed class PreviewTests
    {
        const string Output = "Logs/HD2DPreview01";
        const string Models = "Assets/LocalOnly/Tripo/";
        const int Width = 1600, Height = 900;

        [UnityTest]
        public IEnumerator IsolatedURPSceneRespondsToKeyboardAndRendersBothStyles()
        {
            Assert.That(EditorSceneManager.OpenScene(PreviewAuthor.ScenePath).IsValid(), Is.True);
            yield return new EnterPlayMode();
            var c = Object.FindAnyObjectByType<PreviewController>();
            Assert.That(c, Is.Not.Null);
            Assert.That(c.View.orthographic, Is.True);
            var initial = c.Hero.transform.position;
            Assert.That(c.Front.Length, Is.EqualTo(5));
            foreach (var sprite in c.Front)
            {
                Assert.That(sprite.texture.width, Is.EqualTo(44));
                Assert.That(sprite.texture.height, Is.EqualTo(54));
                Assert.That(sprite.texture.filterMode, Is.EqualTo(FilterMode.Point));
                Assert.That(sprite.texture.mipmapCount, Is.EqualTo(1));
            }
            var update = InputSystem.settings.updateMode;
            var focus = InputSystem.settings.editorInputBehaviorInPlayMode;
            var bg = InputSystem.settings.backgroundBehavior;
            var keyboard = InputSystem.AddDevice<Keyboard>();
            var rate = Time.captureFramerate;
            try
            {
                InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
                InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
                InputSystem.settings.updateMode = InputSettings.UpdateMode.ProcessEventsManually;
                Time.captureFramerate = 30;
                Set(keyboard,Key.E);
                yield return null;
                Assert.That(c.Dialogue.activeSelf, Is.False, "Dialogue cannot open at spawn.");
                Set(keyboard);
                yield return null;

                var projection = Vector3.ProjectOnPlane(c.View.transform.forward,Vector3.up).normalized;
                var right = Vector3.ProjectOnPlane(c.View.transform.right,Vector3.up).normalized;
                Set(keyboard,Key.W);
                var frameChanged = false;
                for(var n=0;n<12;n++)
                {
                    yield return null;
                    frameChanged |= c.HeroArt.sprite != c.Back[0] && System.Array.IndexOf(c.Back,c.HeroArt.sprite)>0;
                }
                Assert.That(Vector3.Dot(c.Hero.transform.position-initial,projection), Is.GreaterThan(.7f), "W moves forward relative to camera.");
                Assert.That(frameChanged, Is.True, "A back-facing walk frame was displayed.");
                var beforeSide = c.Hero.transform.position;
                Set(keyboard,Key.D);
                for(var n=0;n<6;n++) yield return null;
                Assert.That(Vector3.Dot(c.Hero.transform.position-beforeSide,right), Is.GreaterThan(.25f));
                beforeSide = c.Hero.transform.position;
                Set(keyboard,Key.A);
                for(var n=0;n<6;n++) yield return null;
                Assert.That(Vector3.Dot(c.Hero.transform.position-beforeSide,right), Is.LessThan(-.25f));
                beforeSide = c.Hero.transform.position;
                Set(keyboard,Key.S);
                for(var n=0;n<6;n++) yield return null;
                Assert.That(Vector3.Dot(c.Hero.transform.position-beforeSide,projection), Is.LessThan(-.25f));
                Set(keyboard);
                Warp(c.Hero,c.Local.position + new Vector3(-.9f,.03f,-.75f));
                yield return null;
                Set(keyboard,Key.E);
                yield return null;
                Assert.That(c.Dialogue.activeSelf, Is.True, "E opens nearby dialogue.");
                var stay = c.Hero.transform.position;
                Set(keyboard,Key.D);
                for(var n=0;n<4;n++) yield return null;
                Assert.That(Vector3.ProjectOnPlane(c.Hero.transform.position-stay,Vector3.up).sqrMagnitude,Is.LessThan(.0025f));
                Capture(c.View,"03-dialogo-hd2d.png");
                Set(keyboard,Key.Escape);
                yield return null;
                Assert.That(c.Dialogue.activeSelf, Is.False, "Escape closes dialogue.");
                Set(keyboard);

                Warp(c.Hero, new Vector3(7.05f,.025f,-4.5f));
                Set(keyboard,Key.D);
                for(var n=0;n<18;n++) yield return null;
                Assert.That(c.Hero.transform.position.x,Is.InRange(7.1f,7.55f), "Character collider is contained in the 15m square.");
                Set(keyboard);
                var house = GameObject.Find("Casa de piedra y tejas");
                Assert.That(house, Is.Not.Null);
                var box = house.GetComponent<BoxCollider>();
                Assert.That(box.size, Is.EqualTo(new Vector3(4.5f,2.65f,4.5f)));
                Warp(c.Hero,house.transform.TransformPoint(new Vector3(0,.025f,-2.98f)));
                Set(keyboard,Key.W);
                for(var n=0;n<17;n++) yield return null;
                Assert.That(house.transform.InverseTransformPoint(c.Hero.transform.position).z, Is.InRange(-2.75f,-2.24f), "The cottage blocks walking through its front wall.");
                Set(keyboard);
                Warp(c.Hero,initial);
                yield return null;
                c.HeroArt.sprite=c.Front[0];
                c.HeroArt.transform.localScale=Vector3.one;
                c.LocalArt.sprite=c.Villager[0];
                Capture(c.View,"02-hd2d.png");

                var warrior = Reference("WarriorHuman", c.Hero.transform, c.View);
                var local = Reference("VillagerWoman",c.Local,c.View);
                c.HeroArt.enabled = c.LocalArt.enabled = false;
                yield return null;
                Capture(c.View,"01-referencia-3d.png");
                Object.Destroy(warrior);
                Object.Destroy(local);
                c.HeroArt.enabled = c.LocalArt.enabled = true;
                Assert.That(new FileInfo(Path.Combine(Output,"02-hd2d.png")).Length, Is.GreaterThan(25000));
            }
            finally
            {
                InputSystem.RemoveDevice(keyboard);
                InputSystem.settings.updateMode = update;
                InputSystem.settings.editorInputBehaviorInPlayMode = focus;
                InputSystem.settings.backgroundBehavior = bg;
                Time.captureFramerate = rate;
            }
            yield return new ExitPlayMode();
        }

        static void Warp(CharacterController hero, Vector3 point)
        {
            hero.enabled=false;
            hero.transform.position=point;
            hero.enabled=true;
            Physics.SyncTransforms();
        }
        static GameObject Reference(string name, Transform where, Camera view)
        {
            var visual=AssetDatabase.LoadAssetAtPath<GameObject>(Models+name+"/"+name+"_Visual.prefab");
            Assert.That(visual,Is.Not.Null);
            return Object.Instantiate(visual,where.position,Quaternion.Euler(0,view.transform.eulerAngles.y+180,0));
        }
        static void Set(Keyboard keyboard, params Key[] keys)
        {
            InputSystem.QueueStateEvent(keyboard,new KeyboardState(keys));
            InputSystem.Update();
        }
        static void Capture(Camera view,string name)
        {
            Directory.CreateDirectory(Output);
            var original = view.targetTexture;
            var originalActive = RenderTexture.active;
            var ui = Object.FindAnyObjectByType<Canvas>();
            var target = RenderTexture.GetTemporary(Width,Height,24, RenderTextureFormat.ARGB32);
            var buffer = new Texture2D(Width,Height,TextureFormat.RGB24,false);
            try
            {
                view.targetTexture=target;
                if(ui.TryGetComponent<CanvasScaler>(out var scaler))
                {
                    scaler.uiScaleMode=CanvasScaler.ScaleMode.ConstantPixelSize;
                    scaler.scaleFactor=1;
                    ui.scaleFactor=1;
                }
                Canvas.ForceUpdateCanvases();
                RenderPipeline.SubmitRenderRequest(view,new UniversalRenderPipeline.SingleCameraRequest{destination=target});
                RenderTexture.active=target;
                buffer.ReadPixels(new Rect(0,0,Width,Height),0,0);
                buffer.Apply();
                File.WriteAllBytes(Path.Combine(Output,name),buffer.EncodeToPNG());
            }
            finally
            {
                view.targetTexture=original;
                RenderTexture.active=originalActive;
                RenderTexture.ReleaseTemporary(target);
                Object.DestroyImmediate(buffer);
            }
        }
    }
}
