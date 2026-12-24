using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Diagnostics;
using System.Windows.Forms;
namespace MatrixRainScreensaver {
    internal sealed class RainForm:Form {
        readonly Preferences p;
        readonly IntPtr parent;
        readonly Timer timer=new Timer();
        readonly Stopwatch clock=Stopwatch.StartNew();
        readonly Random random=new Random(Guid.NewGuid().GetHashCode());
        const string Glyphs="0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZ<>:+=*/ｱｲｳｴｵｶｷｸｹｺ";
        const int Shades=12;
        Bitmap atlas;
        float[] heads,rates;
        int[] seeds,lengths;
        int cell,step;
        double last;
        public RainForm(Preferences settings,IntPtr host,bool full) {
            p=settings;parent=host;BackColor=Color.Black;FormBorderStyle=FormBorderStyle.None;
            ShowInTaskbar=false;StartPosition=FormStartPosition.Manual;TopMost=full;
            AutoScaleMode=AutoScaleMode.None;KeyPreview=true;DoubleBuffered=true;
            SetStyle(ControlStyles.AllPaintingInWmPaint|ControlStyles.UserPaint|ControlStyles.OptimizedDoubleBuffer,true);
            timer.Interval=33;timer.Tick+=Tick;
        }
        protected override void OnShown(EventArgs e) {
            base.OnShown(e);
            if(parent!=IntPtr.Zero) {
                Native.SetWindowLong(Handle,-16,(Native.GetWindowLong(Handle,-16)&~unchecked((int)0x80000000))|0x40000000);
                Native.SetParent(Handle,parent);ResizePreview();
            }
            Rebuild();last=clock.Elapsed.TotalSeconds;timer.Start();
        }
        void ResizePreview() {
            Native.Rect r;if(!Native.GetClientRect(parent,out r))return;
            var size=new Size(Math.Max(1,r.Right-r.Left),Math.Max(1,r.Bottom-r.Top));
            if(ClientSize!=size || Location!=Point.Empty) Bounds=new Rectangle(Point.Empty,size);
        }
        void Rebuild() {
            if(atlas!=null)atlas.Dispose();
            cell=parent==IntPtr.Zero?p.Size:Math.Max(8,p.Size*ClientSize.Height/720);
            step=Math.Max(7,cell*p.Spacing/100);
            int columns=Math.Max(1,(ClientSize.Width+step-1)/step);
            heads=new float[columns];rates=new float[columns];seeds=new int[columns];lengths=new int[columns];
            for(int i=0;i<columns;i++){heads[i]=(float)(random.NextDouble()*ClientSize.Height/cell);Reset(i);}
            atlas=new Bitmap(cell*Glyphs.Length,cell*Shades);
            Color theme=new[]{Color.Lime,Color.Cyan,Color.Orange,Color.White}[p.Theme];
            using(var g=Graphics.FromImage(atlas))using(var font=new Font("Consolas",cell*.82f,FontStyle.Regular,GraphicsUnit.Pixel))
            using(var format=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center}) {
                g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;
                for(int shade=0;shade<Shades;shade++) {
                    double f=Math.Pow((shade+1.0)/Shades,1.7)*p.Brightness/100.0;
                    Color c=Color.FromArgb((int)(theme.R*f),(int)(theme.G*f),(int)(theme.B*f));
                    if(shade==Shades-1)c=Color.FromArgb((int)((theme.R*.45+140)*p.Brightness/100), (int)((theme.G*.45+140)*p.Brightness/100),(int)((theme.B*.45+140)*p.Brightness/100));
                    using(var brush=new SolidBrush(c))for(int n=0;n<Glyphs.Length;n++)g.DrawString(Glyphs[n].ToString(),font,brush,new RectangleF(n*cell,shade*cell,cell,cell),format);
                }
            }
        }
        void Reset(int i){rates[i]=(float)(.65+random.NextDouble()*.85);seeds[i]=random.Next(1,1000000);lengths[i]=Math.Max(4,p.Trail+random.Next(-4,5));}
        void Tick(object sender,EventArgs e) {
            if(parent!=IntPtr.Zero){if(!Native.IsWindow(parent)){Close();return;}ResizePreview();}
            if(atlas==null)return;
            double now=clock.Elapsed.TotalSeconds,dt=Math.Min(.15,now-last);last=now;
            for(int i=0;i<heads.Length;i++){
                heads[i]+=(float)(dt*p.Speed*rates[i]);
                if(heads[i]-lengths[i]>ClientSize.Height/(float)cell){heads[i]=-random.Next(1,16);Reset(i);}
            }
            Invalidate();
        }
        protected override void OnResize(EventArgs e){base.OnResize(e);if(atlas!=null)Rebuild();}
        protected override void OnPaint(PaintEventArgs e) {
            e.Graphics.Clear(Color.Black);if(atlas==null)return;
            for(int i=0;i<heads.Length;i++){
                int head=(int)Math.Floor(heads[i]);
                for(int tail=0;tail<lengths[i];tail++){
                    int row=head-tail,y=row*cell;
                    if(y<=-cell||y>=ClientSize.Height)continue;
                    int shade=tail==0?Shades-1:Math.Min(Shades-2,(lengths[i]-tail)*(Shades-1)/lengths[i]);
                    int glyph=(int)((uint)unchecked(seeds[i]+row*7919+((tail==0)?(int)(last*8):0))%Glyphs.Length);
                    e.Graphics.DrawImage(atlas,new Rectangle(i*step,y,cell,cell),new Rectangle(glyph*cell,shade*cell,cell,cell),GraphicsUnit.Pixel);
                }
            }
        }
        protected override void Dispose(bool disposing){if(disposing){timer.Dispose();if(atlas!=null)atlas.Dispose();}base.Dispose(disposing);}
    }
}
