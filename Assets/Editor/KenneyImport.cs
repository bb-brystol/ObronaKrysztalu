using UnityEditor;

[InitializeOnLoad]
public class KenneyImport : AssetPostprocessor
{
    static readonly string[] ReadableAssets =
    {
        "Assets/Art/Resources/Models/tile.fbx",
        "Assets/Art/Resources/Models/snow-tile.fbx",
        "Assets/Art/Resources/Models/Textures/colormap.png"
    };

    static KenneyImport()
    {
        EditorApplication.delayCall += FixReadable;
    }

    static void FixReadable()
    {
        foreach (string path in ReadableAssets)
        {
            AssetImporter importer = AssetImporter.GetAtPath(path);
            bool readable = true;
            if (importer is ModelImporter model) readable = model.isReadable;
            if (importer is TextureImporter texture) readable = texture.isReadable;
            if (!readable) AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        }
    }

    void OnPreprocessModel()
    {
        if (!assetPath.Contains("/Resources/Models/")) return;
        string file = System.IO.Path.GetFileNameWithoutExtension(assetPath);
        if (file == "tile" || file == "snow-tile")
        {
            ModelImporter importer = (ModelImporter)assetImporter;
            importer.isReadable = true;
        }
    }

    void OnPreprocessTexture()
    {
        if (!assetPath.Contains("/Resources/Models/Textures/")) return;
        TextureImporter importer = (TextureImporter)assetImporter;
        importer.isReadable = true;
    }
}
