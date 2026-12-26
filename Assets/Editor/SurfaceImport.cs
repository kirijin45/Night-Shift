using UnityEditor;
public sealed class SurfaceImport : AssetPostprocessor {
 void OnPreprocessTexture(){
 if(assetPath=="Assets/Resources/Merch.png"){
 var artwork=(TextureImporter)assetImporter;
 artwork.maxTextureSize=4096;artwork.anisoLevel=6;artwork.mipmapEnabled=true;
 artwork.textureCompression=TextureImporterCompression.CompressedHQ;
 return;
 }
 if(!assetPath.StartsWith("Assets/Resources/Surfaces/"))return;
 var imp=(TextureImporter)assetImporter;
 imp.sRGBTexture=!assetPath.EndsWith("_Mask.png")&&!assetPath.EndsWith("_N.png");
 if(assetPath.EndsWith("_N.png"))imp.textureType=TextureImporterType.NormalMap;
 imp.anisoLevel=6;imp.mipmapEnabled=true;imp.textureCompression=TextureImporterCompression.CompressedHQ;
 }
}
