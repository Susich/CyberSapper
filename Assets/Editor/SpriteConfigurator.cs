using UnityEngine;
using UnityEditor;
using System.IO;

namespace Minesweeper.Editor
{
    public class SpriteConfigurator : AssetPostprocessor
    {
        private void OnPreprocessTexture()
        {
            if (assetPath.StartsWith("Assets/Sprites/"))
            {
                TextureImporter importer = (TextureImporter)assetImporter;
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.mipmapEnabled = false;
                importer.filterMode = FilterMode.Bilinear;
                importer.alphaIsTransparency = true;

                string fileName = Path.GetFileNameWithoutExtension(assetPath);
                if (fileName == "panel_deck")
                {
                    importer.spriteBorder = new Vector4(28, 28, 28, 28);
                }
                else if (fileName.StartsWith("panel_"))
                {
                    importer.spriteBorder = new Vector4(24, 24, 24, 24);
                }
                else if (fileName.StartsWith("button_") || fileName == "tab_active" || fileName == "card_active" || fileName == "slot_counter")
                {
                    importer.spriteBorder = new Vector4(16, 16, 16, 16);
                }
                else if (fileName == "slot_inset")
                {
                    importer.spriteBorder = new Vector4(20, 20, 20, 20);
                }
                else if (fileName == "slot_mini")
                {
                    importer.spriteBorder = new Vector4(14, 14, 14, 14);
                }
            }
        }

        [MenuItem("Tools/Reimport Sprites")]
        public static void ReimportAllSprites()
        {
            string[] files = Directory.GetFiles("Assets/Sprites", "*.png");
            foreach (string file in files)
            {
                AssetDatabase.ImportAsset(file.Replace("\\", "/"), ImportAssetOptions.ForceUpdate);
            }
            Debug.Log("Reimported all sprites as 2D/UI Sprites with borders!");
        }
    }
}
