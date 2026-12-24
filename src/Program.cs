using System;
using System.Drawing;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Reflection;
using System.Windows.Forms;
using Microsoft.Win32;
[assembly:AssemblyTitle("Matrix Rain Screensaver")]
[assembly:AssemblyVersion("1.0.0.0")]
[assembly:AssemblyFileVersion("1.0.0.0")]
namespace MatrixRainScreensaver {
    public sealed class Preferences {
        public int Speed=18, Size=24, Spacing=110, Brightness=75, Trail=20, Theme=0;
        const string Key=@"Software\AfterSix\MatrixRainScreensaver";
        public static Preferences Load() {
            var p=new Preferences();
            using(var k=Registry.CurrentUser.OpenSubKey(Key)) {
                if(k==null)return p;
                p.Speed=Read(k,"Speed",18,4,60);p.Size=Read(k,"Size",24,12,48);
                p.Spacing=Read(k,"Spacing",110,70,200);p.Brightness=Read(k,"Brightness",75,10,100);
                p.Trail=Read(k,"Trail",20,5,40);p.Theme=Read(k,"Theme",0,0,3);
            } return p;
        }
        static int Read(RegistryKey k,string name,int fallback,int min,int max) {
            int v;return Int32.TryParse(Convert.ToString(k.GetValue(name,fallback)),out v)?Math.Max(min,Math.Min(max,v)):fallback;
        }
        public void Save() {
            using(var k=Registry.CurrentUser.CreateSubKey(Key)) {
                k.SetValue("Speed",Speed); k.SetValue("Size",Size);k.SetValue("Spacing",Spacing);
                k.SetValue("Brightness",Brightness);k.SetValue("Trail",Trail);k.SetValue("Theme",Theme);
            }
        }
    }
    internal static class Program {
        [STAThread] static void Main(string[] args) {
            Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
            string mode=args.Length==0?"/c":args[0].ToLowerInvariant().Replace('-', '/');
            string[] parts=mode.Split(new[]{':'},2);
            var settings=Preferences.Load();
            if(parts[0]=="/s") {
                using(var session=new SaverSession(settings)) Application.Run(session);
            } else if(parts[0]=="/p") {
                long handle;string value=parts.Length==2?parts[1]:args.Length>1?args[1]:"";
                if(Int64.TryParse(value,out handle)&&handle!=0&&Native.IsWindow(new IntPtr(handle))) {
                    using(var preview=new RainForm(settings,new IntPtr(handle),false)) Application.Run(preview);
                }
            } else if(parts[0]=="/c") {
                using(var dialog=new SettingsForm(settings)) Application.Run(dialog);
            }
        }
    }
    internal static class Native {
        [StructLayout(LayoutKind.Sequential)] internal struct Rect {public int Left,Top,Right,Bottom;}
        [DllImport("user32.dll")] internal static extern bool IsWindow(IntPtr handle);
        [DllImport("user32.dll")] internal static extern bool GetClientRect(IntPtr handle,out Rect rect);
        [DllImport("user32.dll")] internal static extern IntPtr SetParent(IntPtr child,IntPtr parent);
        [DllImport("user32.dll",EntryPoint="GetWindowLongW")] internal static extern int GetWindowLong(IntPtr h,int index);
        [DllImport("user32.dll",EntryPoint="SetWindowLongW")] internal static extern int SetWindowLong(IntPtr h,int index,int value);
        [DllImport("user32.dll")] internal static extern short GetAsyncKeyState(int key);
    }
    internal sealed class SaverSession:ApplicationContext {
        readonly RainForm[] windows;
        readonly Timer input=new Timer();
        readonly Stopwatch since=Stopwatch.StartNew();
        Point origin=Cursor.Position;
        bool ending;
        public SaverSession(Preferences p) {
            var screens=Screen.AllScreens;windows=new RainForm[screens.Length];
            Cursor.Hide();
            for(int i=0;i<screens.Length;i++) {
                var f=new RainForm(p,IntPtr.Zero,true);windows[i]=f;
                f.Bounds=screens[i].Bounds;f.FormClosed+=delegate{End();};
                f.KeyDown+=delegate{End();};f.MouseDown+=delegate{End();};f.Show();
            }
            input.Interval=75;input.Tick+=delegate {
                if(since.ElapsedMilliseconds<500){origin=Cursor.Position;return;}
                var point=Cursor.Position;
                if(Math.Abs(point.X-origin.X)>3||Math.Abs(point.Y-origin.Y)>3){End();return;}
                for(int k=1;k<256;k++)if((Native.GetAsyncKeyState(k)&0x8000)!=0){End();return;}
            };input.Start();
        }
        void End(){if(ending)return;ending=true;input.Stop();foreach(var f in windows)if(f!=null&&!f.IsDisposed)f.Close();ExitThread();}
        protected override void Dispose(bool disposing){if(disposing){input.Dispose();Cursor.Show();}base.Dispose(disposing);}
    }
}
