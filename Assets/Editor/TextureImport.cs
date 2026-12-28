using UnityEditor;

// Tells Unity which of our textures are surface-bump (normal) maps.
public class TextureImport : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if (assetPath.StartsWith("Assets/Art/Textures/") && assetPath.Contains("_nor_gl_"))
            ((TextureImporter)assetImporter).textureType = TextureImporterType.NormalMap;
    }
}
