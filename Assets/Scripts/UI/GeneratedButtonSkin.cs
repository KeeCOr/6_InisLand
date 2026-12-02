using UnityEngine;
namespace IL6
{
    public static class GeneratedButtonSkin
    {
        private static readonly Texture2D[] Textures=new Texture2D[3];
        public static Texture2D Texture(UiButtonRole role)
        {
            int index=(int)role;
            if(Textures[index]==null)Textures[index]=Resources.Load<Texture2D>("UI/NordicButtons20261129/"+role.ToString().ToLowerInvariant());
            return Textures[index];
        }
        public static bool Draw(Rect target,UiButtonRole role,bool usable,bool hover,bool pressed)
        {
            var texture=Texture(role);if(texture==null || target.width<=0 || target.height<=0)return false;
            if(pressed)target.y+=1;
            float pixels=texture.height*.28f;
            float u=pixels/texture.width,v=pixels/texture.height;
            float corner=Mathf.Min(14,Mathf.Min(target.width,target.height)*.28f);
            var old=GUI.color;
            GUI.color*=!usable?new Color(.58f,.63f,.68f,.85f):pressed?new Color(.78f,.84f,.88f,1):hover?new Color(1.12f,1.12f,1.08f,1):Color.white;
            for(int row=0;row<3;row++)for(int column=0;column<3;column++)
            {
                float x=column==0?target.x:column==1?target.x+corner:target.xMax-corner;
                float y=row==0?target.y:row==1?target.y+corner:target.yMax-corner;
                float width=column==1?target.width-2*corner:corner,height=row==1?target.height-2*corner:corner;
                float sx=column==0?0:column==1?u:1-u,sy=row==0?1-v:row==1?v:0;
                GUI.DrawTextureWithTexCoords(new Rect(x,y,width,height),texture,new Rect(sx,sy,column==1?1-2*u:u,row==1?1-2*v:v),true);
            }
            GUI.color=old;return true;
        }
    }
}
