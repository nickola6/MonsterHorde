using System.IO;
using UnityEditor;
using UnityEngine;

internal static class UiPrefabExporter
{
    public static void Export(GameObject source, string prefabPath)
    {
        string folder = Path.GetDirectoryName(prefabPath);

        if (Directory.Exists(folder) == false)
            Directory.CreateDirectory(folder);

        AssetDatabase.DeleteAsset(prefabPath);
        PrefabUtility.SaveAsPrefabAsset(source, prefabPath, out bool saved);

        if (saved == false)
            throw new System.InvalidOperationException("UiPrefabExporter: не удалось сохранить префаб " + prefabPath);
    }
}
