using UnityEditor;

// Sets up every downloaded character and animation as a humanoid.
public class CharacterImport : AssetPostprocessor
{
    bool Ours => assetPath.StartsWith("Assets/Art/Characters/");

    void OnPreprocessModel()
    {
        if (Ours) ((ModelImporter)assetImporter).animationType = ModelImporterAnimationType.Human;
    }

    void OnPreprocessAnimation()
    {
        if (!Ours) return;
        var importer = (ModelImporter)assetImporter;
        var clips = importer.defaultClipAnimations;
        string name = System.IO.Path.GetFileNameWithoutExtension(assetPath);
        foreach (var clip in clips)
        {
            clip.name = name;                      // Mixamo calls every clip "mixamo.com"
            clip.loopTime = name == "Idle" || name == "Run";
        }
        importer.clipAnimations = clips;
    }
}
