using System;
using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
namespace ClipboardExtensionClean {
 internal static class BrandedNotification {
  [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]struct Data {
   internal uint Size;internal IntPtr Window;internal uint Id,Flags,Callback;internal IntPtr Icon;
   [MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)]internal string Tip;
   internal uint State,StateMask;
   [MarshalAs(UnmanagedType.ByValTStr,SizeConst=256)]internal string Info;
   internal uint Timeout;
   [MarshalAs(UnmanagedType.ByValTStr,SizeConst=64)]internal string Title;
   internal uint InfoFlags;internal Guid Guid;internal IntPtr BalloonIcon;
  }
  [DllImport("shell32.dll",CharSet=CharSet.Unicode)]static extern bool Shell_NotifyIcon(uint message,ref Data data);
  static FieldInfo Field(string name){return typeof(NotifyIcon).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic)??typeof(NotifyIcon).GetField("_"+name,BindingFlags.Instance|BindingFlags.NonPublic);}
  internal static bool Show(NotifyIcon tray,Icon icon,string title,string text){
   try {
    var window=(NativeWindow)Field("window").GetValue(tray);
    var data=new Data{Size=(uint)Marshal.SizeOf(typeof(Data)),Window=window.Handle,Id=Convert.ToUInt32(Field("id").GetValue(tray)),Flags=0x10,Info=text,Title=title,Timeout=3000,InfoFlags=0x24,BalloonIcon=icon.Handle};
    bool shown=Shell_NotifyIcon(1,ref data);Wire.Log("branded notification submitted="+shown);return shown;
   }catch(Exception error){Wire.Log("branded notification error: "+error.GetType().Name);return false;}
  }
 }
}
