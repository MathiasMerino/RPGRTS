using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Aethernia.Hd2d
{
    public sealed class PreviewController : MonoBehaviour
    {
        public Camera View;
        public CharacterController Hero;
        public Transform Local;
        public SpriteRenderer HeroArt, LocalArt;
        public Sprite[] Front, Back, Villager;
        public GameObject Dialogue;
        public TMP_Text Prompt;
        public const float TalkRange = 1.85f;
        private float stride;
        private bool back;
        private bool nearby;
        private bool lastFlip;

        private void Update()
        {
            var keyboard = Keyboard.current;
            var canTalk = (Local.position - Hero.transform.position).sqrMagnitude <= TalkRange * TalkRange;
            if (canTalk != nearby)
            {
                nearby = canTalk;
                Prompt.text = nearby ? "[E]  Hablar con la guardabosques" : "WASD  Moverse    ·    E  Hablar cerca de la guardabosques";
            }
            if (keyboard != null)
            {
                if (keyboard.escapeKey.wasPressedThisFrame) Dialogue.SetActive(false);
                else if (nearby && keyboard.eKey.wasPressedThisFrame) Dialogue.SetActive(true);
            }

            var input = keyboard == null || Dialogue.activeSelf ? Vector2.zero : new Vector2(
                (keyboard.dKey.isPressed ? 1 : 0) - (keyboard.aKey.isPressed ? 1 : 0),
                (keyboard.wKey.isPressed ? 1 : 0) - (keyboard.sKey.isPressed ? 1 : 0));
            var right = Vector3.ProjectOnPlane(View.transform.right, Vector3.up).normalized;
            var forward = Vector3.ProjectOnPlane(View.transform.forward, Vector3.up).normalized;
            var oldPosition = Hero.transform.position;
            Hero.Move((right * input.normalized.x * 2.8f + forward * input.normalized.y * 2.8f + Vector3.down * 4) * Time.deltaTime);
            var distance = Vector3.ProjectOnPlane(Hero.transform.position - oldPosition, Vector3.up).magnitude;
            if (input.sqrMagnitude > 0 && distance > .00001f)
            {
                stride += distance;
                if (input.y != 0) back = input.y > 0;
                if (input.x != 0) lastFlip = input.x < 0;
            }
            else stride = 0;
            var frames = back ? Back : Front;
            HeroArt.sprite = stride == 0 ? frames[0] : frames[1 + Mathf.FloorToInt(stride * 7) % (frames.Length - 1)];
            if ((HeroArt.transform.localScale.x < 0) != lastFlip)
                HeroArt.transform.localScale = new Vector3(lastFlip ? -1 : 1,1,1);
            LocalArt.sprite = Villager[(int)(Time.time * 1.5f) % Villager.Length];
        }
    }
}
