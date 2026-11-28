using System;
using System.IO;
using UnityEditor;
using UnityEngine;
namespace IL6.EditorBuild
{
    public static class CompanionCohesion20261129Installer
    {
        private const string Root="art-source/characters/cohesion20261129";
        public static string WorldSource(string key)
        {string path=Root+"/"+key+"_world.png";return File.Exists(path)?path:null;}
        [Serializable] private class Manifest {public Role[] roles;}
        [Serializable] private class Role {public string key,world,combat;}
        [Serializable] private class Layout {public Cell[] cells;}
        [Serializable] private class Cell {public int x,y,width,height;}
        public static void InstallPilot()=>InstallRoles(false);
        public static void Install()=>InstallRoles(true);
        private static void InstallRoles(bool complete)
        {
            var manifest=JsonUtility.FromJson<Manifest>(File.ReadAllText(Root+"/manifest.json"));
            if(complete && manifest.roles.Length!=8)throw new InvalidDataException("All eight roles are required");
            AssetDatabase.Refresh();
            foreach(var role in manifest.roles)
            {
                if(!complete && role.key!="hunter")continue;
                WriteLayout(role.world);WriteLayout(role.combat);
                CompanionIdentityInstaller.InstallWorld(role.key,role.world);
                InstallCombat(role.key,role.combat);
            }
            AssetDatabase.SaveAssets();AssetDatabase.Refresh();
            Debug.Log("[CompanionCohesion20261129] Installed "+(complete?8:1)+" roles, idle/walk/action paths preserved");
        }
        private static void WriteLayout(string path)
        {
            // Use transparent gutters rather than cutting through feet at nominal thirds.
            var texture=new Texture2D(2,2,TextureFormat.RGBA32,false);texture.LoadImage(File.ReadAllBytes(path));
            var pixels=texture.GetPixels32();int w=texture.width,h=texture.height;
            int[] xs={0,Cut(pixels,w,h,true,1),Cut(pixels,w,h,true,2),w};
            int[] ys={0,Cut(pixels,w,h,false,1),Cut(pixels,w,h,false,2),h};
            var layout=new Layout{cells=new Cell[9]};
            for(int row=0;row<3;row++)for(int col=0;col<3;col++)
                layout.cells[row*3+col]=new Cell{x=xs[col],y=ys[row],width=xs[col+1]-xs[col],height=ys[row+1]-ys[row]};
            File.WriteAllText(Path.ChangeExtension(path,"layout.json"),JsonUtility.ToJson(layout,true));
            UnityEngine.Object.DestroyImmediate(texture);
        }
        private static int Cut(Color32[] pixels,int width,int height,bool vertical,int third)
        {
            int extent=vertical?width:height,nominal=extent*third/3,best=nominal,bestScore=int.MaxValue;
            for(int position=nominal-extent/12;position<=nominal+extent/12;position++)
            {
                int occupied=0;
                for(int i=0;i<(vertical?height:width);i++)
                {
                    int x=vertical?position:i,y=vertical?i:height-1-position;
                    if(pixels[y*width+x].a>127)occupied++;
                }
                int score=occupied*10000+Math.Abs(position-nominal);
                if(score<bestScore){bestScore=score;best=position;}
            }
            if(bestScore>=10000)throw new InvalidDataException("Pose crosses atlas gutter; inspect source before import");
            return best;
        }
        private static RectInt Bounds(Texture2D frame)
        {
            var pixels=frame.GetPixels32();int minX=frame.width,minY=frame.height,maxX=-1,maxY=-1;
            for(int y=0;y<frame.height;y++)for(int x=0;x<frame.width;x++)if(pixels[y*frame.width+x].a>127)
            {minX=Math.Min(minX,x);minY=Math.Min(minY,y);maxX=Math.Max(maxX,x);maxY=Math.Max(maxY,y);}
            if(maxY<minY)throw new InvalidDataException("Empty action frame");
            return new RectInt(minX,minY,maxX-minX+1,maxY-minY+1);
        }
        private static void InstallCombat(string key,string source)
        {
            var texture=new Texture2D(2,2,TextureFormat.RGBA32,false);texture.LoadImage(File.ReadAllBytes(source));
            var frames=WardrobeAtlasFrames.Load(texture,source);int size=frames[0].width;
            var bounds=new RectInt[9];for(int i=0;i<9;i++)bounds[i]=Bounds(frames[i]);
            int[] endHeights={bounds[2].height,bounds[5].height,bounds[8].height};Array.Sort(endHeights);
            float ppu=endHeights[1]*SpriteBank.CompanionScaleForRole(key).y/SpriteBank.CompanionVisualHeightForRole(key);
            var atlas=new Texture2D(size*3,size*3,TextureFormat.RGBA32,false);atlas.SetPixels32(new Color32[size*size*9]);
            var metadata=new SpriteMetaData[9];string[] directions={"side","front","back"},phases={"Start","Loop","End"};
            for(int row=0;row<3;row++)for(int col=0;col<3;col++)
            {
                int i=row*3+col;atlas.SetPixels(col*size,(2-row)*size,size,size,frames[i].GetPixels());
                metadata[i]=new SpriteMetaData{name="attack_"+directions[row]+"_"+phases[col],rect=new Rect(col*size,(2-row)*size,size,size),pivot=new Vector2(.5f,(float)bounds[i].yMin/size),alignment=(int)SpriteAlignment.Custom};
            }
            atlas.Apply();string path="Assets/Resources/Sprites/Characters/Combat20261103/"+key+".png";
            File.WriteAllBytes(path,atlas.EncodeToPNG());AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
            var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;
            importer.spriteImportMode=SpriteImportMode.Multiple;importer.spritePixelsPerUnit=ppu;importer.spritesheet=metadata;
            importer.filterMode=FilterMode.Bilinear;importer.mipmapEnabled=false;importer.alphaIsTransparency=true;
            importer.npotScale=TextureImporterNPOTScale.None;importer.wrapMode=TextureWrapMode.Clamp;
            importer.textureCompression=TextureImporterCompression.Uncompressed;importer.maxTextureSize=4096;
            importer.userData="IL6.CompanionCohesion20261129";importer.SaveAndReimport();
            foreach(var frame in frames)UnityEngine.Object.DestroyImmediate(frame);
            UnityEngine.Object.DestroyImmediate(atlas);UnityEngine.Object.DestroyImmediate(texture);
        }
    }
}
