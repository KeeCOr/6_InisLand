using UnityEditor;
namespace IL6.EditorBuild
{
    public static class NordicButtonInstaller
    {
        public static void Install()
        {
            foreach(string name in new[]{"primary","secondary","destructive"})
            {
                string path="Assets/Resources/UI/NordicButtons20261129/"+name+".png";
                AssetDatabase.ImportAsset(path);
                var importer=(TextureImporter)AssetImporter.GetAtPath(path);
                importer.textureType=TextureImporterType.Default;importer.alphaIsTransparency=true;
                importer.mipmapEnabled=false;importer.wrapMode=UnityEngine.TextureWrapMode.Clamp;
                importer.filterMode=UnityEngine.FilterMode.Bilinear;importer.maxTextureSize=2048;
                importer.textureCompression=TextureImporterCompression.Uncompressed;importer.SaveAndReimport();
            }
        }
    }
}
