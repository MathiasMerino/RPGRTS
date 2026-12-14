using UnityEngine;
using UnityEngine.Rendering;

namespace Aethernia
{
    // Build only the render hierarchy so the preview never runs a prefab's physics or scripts.
    internal sealed class ConstructionPreview
    {
        private readonly GameObject root;
        private readonly Material material;

        public ConstructionPreview(GameObject prefab)
        {
            root = new GameObject("Vista previa de construcción");
            root.SetActive(false);
            var shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
            material = new Material(shader) { renderQueue = (int)RenderQueue.Transparent };
            material.SetOverrideTag("RenderType", "Transparent");
            material.SetFloat("_Surface", 1);
            material.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            material.SetFloat("_ZWrite", 0);
            material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            CopyVisuals(prefab.transform, root.transform);
        }

        private void CopyVisuals(Transform source, Transform destination)
        {
            destination.SetLocalPositionAndRotation(source.localPosition, source.localRotation);
            destination.localScale = source.localScale;
            if (source.TryGetComponent<MeshFilter>(out var filter) && filter.sharedMesh != null &&
                source.TryGetComponent<MeshRenderer>(out var renderer) && renderer.enabled)
            {
                destination.gameObject.AddComponent<MeshFilter>().sharedMesh = filter.sharedMesh;
                var visual = destination.gameObject.AddComponent<MeshRenderer>();
                var materials = new Material[filter.sharedMesh.subMeshCount];
                for (var i = 0; i < materials.Length; i++) materials[i] = material;
                visual.sharedMaterials = materials;
                visual.shadowCastingMode = ShadowCastingMode.Off;
                visual.receiveShadows = false;
                visual.lightProbeUsage = LightProbeUsage.Off;
            }
            foreach (Transform child in source)
            {
                if (!child.gameObject.activeSelf) continue;
                var copy = new GameObject(child.name).transform;
                copy.SetParent(destination, false);
                CopyVisuals(child, copy);
            }
        }

        public void Show(Vector3 position, bool valid)
        {
            root.transform.position = position + Vector3.up * .025f;
            material.SetColor("_BaseColor", valid ? new Color(.24f, .90f, .42f, .62f) : new Color(1f, .27f, .20f, .66f));
            root.SetActive(true);
        }

        public void Hide() => root.SetActive(false);

        public void Dispose()
        {
            if(root!=null){root.SetActive(false);Object.Destroy(root);}
            if(material!=null)Object.Destroy(material);
        }
    }
}