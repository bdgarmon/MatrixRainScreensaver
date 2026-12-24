using System;
using System.Drawing;
using System.Windows.Forms;
namespace MatrixRainScreensaver {
    internal sealed class SettingsForm:Form {

        readonly TrackBar speed,size,spacing,brightness,trail;
        readonly ComboBox theme=new ComboBox();
        public SettingsForm(Preferences value) {
            Preferences p=value;Text="Matrix Rain Screensaver";StartPosition=FormStartPosition.CenterScreen;
            ClientSize=new Size(520,495);FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;MinimizeBox=false;
            Font=new Font("Segoe UI",10);AutoScaleMode=AutoScaleMode.Dpi;
            speed=Slider("Rain speed",4,60,p.Speed,18);
            size=Slider("Character size (pixels)",12,48,p.Size,85);
            spacing=Slider("Horizontal spacing (%)",70,200,p.Spacing,152);
            brightness=Slider("Brightness (%)",10,100,p.Brightness,219);
            trail=Slider("Trail length",5,40,p.Trail,286);
            Controls.Add(new Label{Text="Color theme",Location=new Point(20,353),AutoSize=true});
            theme.SetBounds(200,350,285,30);theme.DropDownStyle=ComboBoxStyle.DropDownList;
            theme.Items.AddRange(new object[]{"Classic green","Cyan","Amber","Monochrome"});theme.SelectedIndex=p.Theme;Controls.Add(theme);
            var preview=new Button{Text="Preview",Location=new Point(20,410),Size=new Size(105,34)};
            var defaults=new Button{Text="Defaults",Location=new Point(135,410),Size=new Size(105,34)};
            var ok=new Button{Text="Save",Location=new Point(275,410),Size=new Size(105,34)};
            var cancel=new Button{Text="Cancel",Location=new Point(390,410),Size=new Size(105,34),DialogResult=DialogResult.Cancel};
            Controls.AddRange(new Control[]{preview,defaults,ok,cancel});AcceptButton=ok;CancelButton=cancel;
            preview.Click+=delegate{var f=new RainForm(Current(),IntPtr.Zero,true);f.Bounds=Screen.FromControl(this).Bounds;f.KeyDown+=delegate{f.Close();};f.MouseDown+=delegate{f.Close();};Point origin=Cursor.Position;f.MouseMove+=delegate{if(Math.Abs(Cursor.Position.X-origin.X)>3||Math.Abs(Cursor.Position.Y-origin.Y)>3)f.Close();};f.ShowDialog(this);f.Dispose();};
            defaults.Click+=delegate{var d=new Preferences();speed.Value=d.Speed;size.Value=d.Size;spacing.Value=d.Spacing;brightness.Value=d.Brightness;trail.Value=d.Trail;theme.SelectedIndex=d.Theme;};
            ok.Click+=delegate{try{Current().Save();Close();}catch(Exception ex){MessageBox.Show(this,ex.Message,"Settings could not be saved");}};
        }
        TrackBar Slider(string title,int min,int max,int value,int y) {
            var label=new Label{Location=new Point(20,y),AutoSize=true};Controls.Add(label);
            var bar=new TrackBar{Minimum=min,Maximum=max,Value=value,TickStyle=TickStyle.None,Location=new Point(20,y+23),Size=new Size(475,30)};
            bar.ValueChanged+=delegate{label.Text=title+"   "+bar.Value;};label.Text=title+"   "+value;Controls.Add(bar);return bar;
        }
        Preferences Current(){return new Preferences{Speed=speed.Value,Size=size.Value,Spacing=spacing.Value,Brightness=brightness.Value,Trail=trail.Value,Theme=theme.SelectedIndex};}
    }
}
