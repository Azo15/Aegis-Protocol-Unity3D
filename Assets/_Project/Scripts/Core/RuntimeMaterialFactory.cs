using UnityEngine;

namespace AegisProtocol.Core
{
    /// <summary>Creates runtime materials from a Resources asset that keeps Built-in shaders in player builds.</summary>
    public static class RuntimeMaterialFactory
    {
        private const string StandardMaterialResource = "AegisStandard";
        private static Material standardTemplate;

        /// <summary>Clones the project's persistent Standard material and applies runtime colors.</summary>
        public static Material CreateStandard(Color color, Color? emission = null)
        {
            if (standardTemplate == null)
                standardTemplate = Resources.Load<Material>(StandardMaterialResource);

            Material material = standardTemplate != null
                ? new Material(standardTemplate)
                : CreateFromIncludedStandardShader();

            if (material == null)
            {
                Debug.LogError("Aegis Protocol could not load its included Standard shader material.");
                return null;
            }

            material.color = color;
            if (emission.HasValue && material.HasProperty("_EmissionColor"))
            {
                material.EnableKeyword("_EMISSION");
                material.SetColor("_EmissionColor", emission.Value);
            }

            return material;
        }

        /// <summary>Creates a line material, with the included Standard asset as a WebGL-safe fallback.</summary>
        public static Material CreateSpriteOrStandard(Color color)
        {
            Shader spriteShader = Shader.Find("Sprites/Default");
            Material material = spriteShader != null
                ? new Material(spriteShader)
                : CreateStandard(color);
            if (material != null)
                material.color = color;
            return material;
        }

        private static Material CreateFromIncludedStandardShader()
        {
            Shader standardShader = Shader.Find("Standard");
            return standardShader != null ? new Material(standardShader) : null;
        }
    }
}
