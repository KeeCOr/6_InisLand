using UnityEngine;
namespace IL6
{
    public static class LobbyLayout
    {
        public static Rect Logo(float width,float height,bool main)=>main
            ?new Rect((width-480)/2,(height-620)/2,480,320)
            :new Rect((width-210)/2,16,210,140);
        public static Rect MainButton(float width,float height,int index)=>new Rect((width-320)/2,(height-620)/2+390+index*76,320,60);
        public static Rect Back(Rect panel)=>new Rect(panel.x+panel.width-156,panel.y+20,128,44);
        public static Rect Panel(float width,float height)=>new Rect((width-1000)/2,(height-460)/2+44,1000,460);
        public static Rect Slot(Rect panel,int index)=>new Rect(panel.x+24+index*320,panel.y+92,312,328);
        public static Rect Continue(Rect slot)=>new Rect(slot.x+20,slot.y+190,slot.width-40,48);
        public static Rect New(Rect slot)=>new Rect(slot.x+20,slot.y+250,slot.width-40,48);
    }
}
