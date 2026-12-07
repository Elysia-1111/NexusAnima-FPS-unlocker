using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace NexusAnima240
{
    internal static class Ui
    {
        internal static float Scale=1;
        internal static readonly Color Background=Color.White;
        internal static readonly Color Panel=Color.White;
        internal static readonly Color Subtle=Color.FromArgb(244,248,249);
        internal static readonly Color Text=Color.FromArgb(44,55,76);
        internal static readonly Color Muted=Color.FromArgb(101,114,132);
        internal static readonly Color Accent=Color.FromArgb(22,110,115);
        internal static readonly Color Line=Color.FromArgb(220,230,234);
        internal static readonly Color Error=Color.FromArgb(180,54,49);
        internal static LinearGradientBrush Gradient(RectangleF bounds,bool soft=false,bool hovered=false,bool pressed=false,bool lineArt=false)
        {
            Color blue,cyan,mint;
            if(lineArt)
            {blue=Color.FromArgb(88,153,202);cyan=Color.FromArgb(37,176,176);mint=Color.FromArgb(90,184,143);}
            else if(soft)
            {blue=Color.FromArgb(232,245,253);cyan=Color.FromArgb(222,249,246);mint=Color.FromArgb(234,251,236);}
            else if(pressed)
            {blue=Color.FromArgb(117,193,226);cyan=Color.FromArgb(91,210,198);mint=Color.FromArgb(148,221,181);}
            else if(hovered)
            {blue=Color.FromArgb(130,207,239);cyan=Color.FromArgb(103,228,211);mint=Color.FromArgb(167,235,190);}
            else
            {blue=Color.FromArgb(153,216,244);cyan=Color.FromArgb(131,235,219);mint=Color.FromArgb(191,241,204);}
            var brush=new LinearGradientBrush(bounds,blue,mint,LinearGradientMode.Horizontal);
            brush.InterpolationColors=new ColorBlend(3) {Colors=new[]{blue,cyan,mint},Positions=new[]{0f,.54f,1f}};
            return brush;
        }
        internal static void GradientSurface(Graphics g,Rectangle bounds,int radius,bool soft=false,bool hovered=false,bool pressed=false)
        {
            var saved=g.Save();g.SmoothingMode=SmoothingMode.AntiAlias;
            using(var path=Rounded(bounds,S(radius)))
            using(var brush=Gradient(bounds,soft,hovered,pressed))g.FillPath(brush,path);
            g.Restore(saved);
        }
        internal const TextFormatFlags CaptionFlags=TextFormatFlags.SingleLine|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPadding|TextFormatFlags.NoPrefix;
        private static readonly Dictionary<string,Bitmap> GameImages=new Dictionary<string,Bitmap>();
        internal static void DrawGameIcon(Graphics g,GameProfile game,Rectangle bounds)
        {
            string key=game.Id+"-"+bounds.Width;
            Bitmap image;
            if(!GameImages.TryGetValue(key,out image))
            {
                // Cache each displayed icon size with the same soft corner treatment.
                image=new Bitmap(bounds.Width,bounds.Height,PixelFormat.Format32bppPArgb);
                using(var source=IconFor(game).ToBitmap())
                using(var scaled=new Bitmap(bounds.Width,bounds.Height,PixelFormat.Format32bppPArgb))
                using(var resampler=Graphics.FromImage(scaled))
                using(var target=Graphics.FromImage(image))
                {
                    resampler.InterpolationMode=InterpolationMode.HighQualityBicubic;
                    resampler.PixelOffsetMode=PixelOffsetMode.HighQuality;
                    resampler.DrawImage(source,new Rectangle(Point.Empty,bounds.Size));
                    target.SmoothingMode=SmoothingMode.AntiAlias;
                    using(var brush=new TextureBrush(scaled,WrapMode.Clamp))
                    using(var shape=Rounded(new RectangleF(0,0,bounds.Width,bounds.Height),bounds.Width*.21f))
                        target.FillPath(brush,shape);
                }
                GameImages.Add(key,image);
            }
            g.DrawImageUnscaled(image,bounds.Location);
        }
        internal static void Surface(Graphics g,Rectangle rect,int radius,Color fill,Color border)
        {
            var saved=g.Save();g.SmoothingMode=SmoothingMode.AntiAlias;
            float stroke=Math.Max(1,Scale*.85f);
            using(var path=Rounded(new RectangleF(rect.X+stroke/2,rect.Y+stroke/2,rect.Width-stroke,rect.Height-stroke),S(radius)))
            {
                if(!fill.IsEmpty)using(var brush=new SolidBrush(fill))g.FillPath(brush,path);
                if(!border.IsEmpty)using(var pen=new Pen(border,stroke))g.DrawPath(pen,path);
            }
            g.Restore(saved);
        }
        internal static Icon GameIcon;
        private static readonly Dictionary<string,Icon> GameIcons=new Dictionary<string,Icon>();
        internal static Icon IconFor(GameProfile game)
        {Icon icon;return GameIcons.TryGetValue(game.Id,out icon)?icon:SystemIcons.Application;}
        [DllImport("user32.dll")] private static extern uint GetDpiForSystem();
        [DllImport("dwmapi.dll")] private static extern int DwmSetWindowAttribute(IntPtr window,int attribute,ref int value,int size);
        internal static void Initialize()
        {
            try { Scale=GetDpiForSystem()/96f; } catch { Scale=1; }
            foreach(var game in Profile.All)
                using(var input=Assembly.GetExecutingAssembly().GetManifestResourceStream(game.ProcessName+".ico"))
                    if(input!=null)using(var icon=new Icon(input,new Size(256,256)))GameIcons[game.Id]=(Icon)icon.Clone();
            GameIcon=IconFor(Profile.All[0]);
        }
        internal static int S(float size) { return (int)Math.Round(size*Scale); }
        internal static Font Font(float size,bool bold=false) { return new Font(Strings.FontFamily,size*Scale,bold ? FontStyle.Bold : FontStyle.Regular,GraphicsUnit.Pixel); }
        internal static Font NumberFont(float size) { return new Font("Segoe UI Semibold",size*Scale,FontStyle.Regular,GraphicsUnit.Pixel); }
        internal static Rectangle Rect(int x,int y,int w,int h) { return new Rectangle(S(x),S(y),S(w),S(h)); }
        internal static GraphicsPath Rounded(RectangleF bounds,float radius)
        {
            var path=new GraphicsPath(); float d=Math.Min(radius*2,Math.Min(bounds.Width,bounds.Height));
            path.AddArc(bounds.Left,bounds.Top,d,d,180,90); path.AddArc(bounds.Right-d,bounds.Top,d,d,270,90);
            path.AddArc(bounds.Right-d,bounds.Bottom-d,d,d,0,90); path.AddArc(bounds.Left,bounds.Bottom-d,d,d,90,90); path.CloseFigure(); return path;
        }
        internal static void StyleWindow(Form form)
        {
            try { int dark=0,corner=2,border=ColorTranslator.ToWin32(Line); DwmSetWindowAttribute(form.Handle,20,ref dark,4); DwmSetWindowAttribute(form.Handle,33,ref corner,4); DwmSetWindowAttribute(form.Handle,34,ref border,4); } catch { }
        }
        internal static Label Label(string text,int x,int y,int w,int h,float size,Color color,bool bold=false)
        { return new Label {Text=text,Bounds=Rect(x,y,w,h),Font=Font(size,bold),ForeColor=color,BackColor=Color.Transparent,TextAlign=ContentAlignment.MiddleLeft,AutoEllipsis=true,UseMnemonic=false}; }
        internal static bool HasGame(string path)
        { var game=Profile.ForExecutable(path);if(game==null)return false;var processes=Process.GetProcessesByName(game.ProcessName);bool present=processes.Length!=0;foreach(var p in processes)p.Dispose();return present; }
    }

    internal class ModernForm : Form
    {
        protected ModernForm(int width,int height)
        {
            AutoScaleMode=AutoScaleMode.None;ClientSize=new Size(Ui.S(width),Ui.S(height));
            BackColor=Ui.Background;ForeColor=Ui.Text;Font=Ui.Font(14);FormBorderStyle=FormBorderStyle.None;
            StartPosition=FormStartPosition.CenterScreen;Icon=Ui.GameIcon;DoubleBuffered=true;MaximizeBox=false;
            SetStyle(ControlStyles.ResizeRedraw,true);
        }
        protected override void OnHandleCreated(EventArgs e){base.OnHandleCreated(e);Ui.StyleWindow(this);}
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Ui.Background);
            using(var pen=new Pen(Color.FromArgb(70,Ui.Line)))using(var r=Ui.Rounded(new RectangleF(0.5f,0.5f,Width-1,Height-1),Ui.S(12)))e.Graphics.DrawPath(pen,r);
        }
        protected override void WndProc(ref Message message)
        {
            base.WndProc(ref message);
            if(message.Msg==0x84 && message.Result.ToInt32()==1)
            {
                long pos=message.LParam.ToInt64();var point=PointToClient(new Point((short)(pos&0xffff),(short)((pos>>16)&0xffff)));
                if(point.Y<Ui.S(52) && (GetChildAtPoint(point)==null || GetChildAtPoint(point) is Label))message.Result=new IntPtr(2);
            }
        }
    }

    internal sealed class MainForm : ModernForm
    {
        private readonly AppSettings settings;
        private readonly TextBox fps;
        private readonly SoftButton start;
        private readonly IconButton settingsButton;
        private readonly IconButton closeButton;
        private readonly Label fpsHint;
        private readonly Label status;
        private readonly Label suffix;
        private readonly GameSelector gameSelector;
        private Icon selectedGameIcon;
        private readonly System.Windows.Forms.Timer timer;
        private readonly NotifyIcon trayIcon;
        private readonly ContextMenuStrip trayMenu;
        private bool trayTransition;
        private Session session;
        private bool closing,starting;
        private bool invalid;
        private readonly bool autoStart;
        private readonly ToolTip tips=new ToolTip();

        internal MainForm(bool auto,int? initialFps,string gameId=null) : base(416,366)
        {
            autoStart=auto;settings=AppSettings.Load();
            if(gameId!=null)
            {
                var requested=Array.Find(Profile.All,p=>p.Id==gameId);
                if(requested==null)throw new ArgumentException(Strings.UnsupportedGame);
                settings.SelectGame(requested);
            }
            settings.ResolveSelectedPath();
            if(initialFps.HasValue){if(!settings.SelectedGame.AcceptsTarget(initialFps.Value))throw new ArgumentOutOfRangeException("initialFps",settings.SelectedGame.TargetError);settings.FrameRate=initialFps.Value;}
            var title=new Label {Text=Brand.Name,Bounds=Ui.Rect(50,9,216,34),Font=Ui.NumberFont(17),
                ForeColor=Ui.Text,TextAlign=ContentAlignment.MiddleLeft,UseMnemonic=false};
            Controls.Add(title);
            settingsButton=new IconButton("settings",Ui.Rect(289,9,34,34)){TabIndex=3};Controls.Add(settingsButton);
            var minimize=new IconButton("minimize",Ui.Rect(333,9,34,34)){TabIndex=4};Controls.Add(minimize);
            closeButton=new IconButton("close",Ui.Rect(371,9,34,34)){TabIndex=5};Controls.Add(closeButton);
            tips.SetToolTip(settingsButton,Strings.SetGamePath);tips.SetToolTip(minimize,Strings.MinimizeToTray);
            settingsButton.Click+=delegate {ShowSettings();};minimize.Click+=delegate {HideToTray();};closeButton.Click+=delegate {Close();};

            gameSelector=new GameSelector(Ui.Rect(24,71,368,58)){TabIndex=0};
            gameSelector.SelectedIndex=Array.IndexOf(Profile.All,settings.SelectedGame);Controls.Add(gameSelector);
            tips.SetToolTip(gameSelector,Strings.SwitchGame);

            fps=new FrameRateBox {AccessibleName=Strings.TargetFps,Text=settings.FrameRate.ToString(),TextAlign=HorizontalAlignment.Center,
                Font=Ui.NumberFont(62),BorderStyle=BorderStyle.None,BackColor=Ui.Panel,ForeColor=Ui.Text,MaxLength=10,TabIndex=1};
            Controls.Add(fps);
            suffix=new Label {Text="FPS",Size=Ui.Rect(0,0,54,28).Size,TextAlign=ContentAlignment.MiddleLeft,
                Font=Ui.NumberFont(17),ForeColor=Ui.Muted,Cursor=Cursors.IBeam};
            Controls.Add(suffix);
            fpsHint=Ui.Label(settings.SelectedGame.TargetHint,24,221,368,24,13,Ui.Muted);
            fpsHint.TextAlign=ContentAlignment.MiddleCenter;fpsHint.Cursor=Cursors.IBeam;Controls.Add(fpsHint);
            fpsHint.Click+=delegate {FocusInput();};
            fps.KeyPress+=delegate(object sender,KeyPressEventArgs e){if(!Char.IsControl(e.KeyChar)&&!Char.IsDigit(e.KeyChar))e.Handled=true;};
            fps.GotFocus+=delegate {Invalidate();};fps.LostFocus+=delegate {Invalidate();};
            fps.TextChanged+=delegate
            {
                if(invalid){invalid=false;fpsHint.Text=settings.SelectedGame.TargetHint;fpsHint.ForeColor=Ui.Muted;}
                FitFrameRate();Invalidate();
            };
            suffix.Click+=delegate {FocusInput();};
            FitFrameRate();
            start=new SoftButton(Strings.Launch,Ui.Rect(24,268,368,48),true,"play"){TabIndex=2};Controls.Add(start);
            start.Click+=delegate {StartGame();};AcceptButton=start;
            status=Ui.Label("",20,326,376,24,12,Ui.Muted);
            status.TextAlign=ContentAlignment.MiddleCenter;Controls.Add(status);
            trayMenu=TrayMenuAppearance.Create(ShowFromTray,Close);
            trayIcon=new NotifyIcon {Icon=Ui.GameIcon ?? SystemIcons.Application,Text=Text,ContextMenuStrip=trayMenu,Visible=false};
            RefreshGameIdentity();
            UpdatePathStatus();gameSelector.SelectedIndexChanged+=delegate {SwitchGame();};
            trayIcon.MouseClick+=delegate(object sender,MouseEventArgs e){if(e.Button==MouseButtons.Left)ShowFromTray();};
            timer=new System.Windows.Forms.Timer {Interval=100};timer.Tick+=delegate {Poll();};timer.Start();
            Shown+=delegate {ActiveControl=start;fps.SelectionLength=0;if(autoStart)BeginInvoke(new Action(StartGame));};
            FormClosing+=delegate
            {
                closing=true;timer.Stop();
                int value;if(Int32.TryParse(fps.Text,out value)&&settings.SelectedGame.AcceptsTarget(value))settings.FrameRate=value;
                try{settings.Save();}catch(Exception e){Files.Log(e.Message);}
                if(session!=null)
                {
                    session.Stop();
                    if(!session.Restored && session.Lease!=null && session.Lease.WasWritten)
                        MessageBox.Show(this,Strings.RestoreWarning,Text,MessageBoxButtons.OK,MessageBoxIcon.Information);
                    session.Dispose();session=null;
                }
            };
        }
        private void RefreshGameIdentity()
        {
            var game=settings.SelectedGame;
            fpsHint.Text=invalid?game.TargetError:game.TargetHint;fpsHint.ForeColor=invalid?Ui.Error:Ui.Muted;
            tips.SetToolTip(closeButton,game.UsesRegistry?Strings.ExitAndKeep:Strings.ExitAndRestore);
            Text=Brand.Name+" · "+game.DisplayName;
            Icon next=(Icon)Ui.IconFor(game).Clone();
            var previous=selectedGameIcon;selectedGameIcon=next;Icon=next;trayIcon.Icon=next;trayIcon.Text=Text;
            if(previous!=null)previous.Dispose();
        }
        private void SetStatus(string message,bool error=false,string detail=null)
        {
            status.Text=message;status.ForeColor=error?Ui.Error:Ui.Muted;
            tips.SetToolTip(status,detail);
        }
        private void UpdatePathStatus()
        {
            bool ready=GameLocator.IsGame(settings.GamePath,settings.SelectedGame);
            SetStatus(ready?Strings.AutoHide:Strings.MissingGame(settings.SelectedGame.ExeName),!ready);
        }
        private void SwitchGame()
        {
            if(starting || session!=null || gameSelector.SelectedIndex<0)return;
            try
            {
                int value;if(Int32.TryParse(fps.Text,out value)&&settings.SelectedGame.AcceptsTarget(value))settings.FrameRate=value;
                settings.SelectGame(Profile.All[gameSelector.SelectedIndex]);invalid=false;fps.Text=settings.FrameRate.ToString();
                RefreshGameIdentity();UpdatePathStatus();Invalidate();settings.Save();
            }
            catch(Exception e){SetStatus(Strings.SwitchFailed,true,e.Message);Files.Log(e.ToString());}
        }
        private void FitFrameRate()
        {
            int length=fps.Text.Length;
            int size=length<=6?62:length<=8?52:43;
            if(Math.Abs(fps.Font.Size-size*Ui.Scale)>.01f)
            {
                var previous=fps.Font;fps.Font=Ui.NumberFont(size);previous.Dispose();
            }
            // Centre the number and its unit together. Leave room for the editing caret.
            string digits=length==0?"0":fps.Text;
            int textWidth;
            using(var g=CreateGraphics())textWidth=TextRenderer.MeasureText(g,digits,fps.Font,Size.Empty,Ui.CaptionFlags).Width;
            int width=Math.Min(Ui.S(296),textWidth+Ui.S(12));
            int left=(ClientSize.Width-width-Ui.S(39))/2;
            fps.Width=width;fps.Location=new Point(left,Ui.S(181)-fps.PreferredHeight/2);
            suffix.Location=new Point(left+width,Ui.S(181+size*.34f-16));
        }
        private void FocusInput()
        {
            if(fps.ReadOnly)return;
            fps.Focus();fps.SelectAll();
        }
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            Cursor=fps!=null && !fps.ReadOnly && Ui.Rect(24,140,368,80).Contains(e.Location)?Cursors.IBeam:Cursors.Default;
        }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if(e.Button==MouseButtons.Left && Ui.Rect(24,140,368,80).Contains(e.Location))FocusInput();
        }
        private void HideToTray()
        {
            if(closing||IsDisposed||trayIcon==null||trayTransition)return;
            trayTransition=true;
            try
            {
                // Keep the message loop and session timer running while removing the main window.
                trayIcon.Text=session!=null && session.Active ? Text+" · "+settings.FrameRate+" FPS" : Text;
                trayIcon.Visible=true;
                Hide();ShowInTaskbar=false;
                WindowState=FormWindowState.Normal;
                Files.Log("Window hidden to system tray.");
            }
            finally{trayTransition=false;}
        }
        private void ShowFromTray()
        {
            if(closing||IsDisposed||trayTransition)return;
            trayTransition=true;
            try
            {
                ShowInTaskbar=true;WindowState=FormWindowState.Normal;
                Show();BringToFront();Activate();
                trayIcon.Visible=false;
                Files.Log("Window restored from system tray.");
            }
            finally{trayTransition=false;}
        }
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if(WindowState==FormWindowState.Minimized && trayIcon!=null)HideToTray();
        }
        protected override void Dispose(bool disposing)
        {
            if(disposing)
            {
                if(trayIcon!=null){trayIcon.Visible=false;trayIcon.Dispose();}
                if(trayMenu!=null)trayMenu.Dispose();
                if(timer!=null)timer.Dispose();
                if(selectedGameIcon!=null){selectedGameIcon.Dispose();selectedGameIcon=null;}
                tips.Dispose();
            }
            base.Dispose(disposing);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g=e.Graphics;
            Glyph.Draw(g,"gauge",Ui.S(32),Ui.S(26),Ui.Accent);
            using(var p=new Pen(Ui.Line))
            {
                g.DrawLine(p,0,Ui.S(52),Width,Ui.S(52));
                g.DrawLine(p,Ui.S(328),Ui.S(18),Ui.S(328),Ui.S(34));
            }
            if(fps!=null && (invalid || (fps.Focused && !fps.ReadOnly)))
            {
                var line=Rectangle.FromLTRB(fps.Left,Ui.S(218),suffix.Right-Ui.S(18),Ui.S(220));
                using(var brush=Ui.Gradient(line,lineArt:true))
                using(var p=invalid?new Pen(Ui.Error,Ui.S(1.5f)):new Pen(brush,Ui.S(1.5f)))
                    g.DrawLine(p,fps.Left,Ui.S(219),suffix.Right-Ui.S(18),Ui.S(219));
            }
        }
        private void ShowSettings()
        {
            if(starting||session!=null)return;
            using(var dialog=new SettingsForm(settings)){dialog.ShowDialog(this);}
            RefreshGameIdentity();
            UpdatePathStatus();
        }
        private void StartGame()
        {
            if(starting||session!=null)return;
            int value;
            if(!Int32.TryParse(fps.Text,out value)||!settings.SelectedGame.AcceptsTarget(value))
            {invalid=true;fpsHint.ForeColor=Ui.Error;fpsHint.Text=settings.SelectedGame.TargetError;Invalidate();FocusInput();return;}
            settings.ResolveSelectedPath();
            if(!GameLocator.IsGame(settings.GamePath,settings.SelectedGame)){ShowSettings();if(!GameLocator.IsGame(settings.GamePath,settings.SelectedGame))return;}
            RefreshGameIdentity();
            if(Ui.HasGame(settings.GamePath)){SetStatus(Strings.ExitFirst(settings.SelectedGame.DisplayName),true);return;}
            try
            {
                settings.FrameRate=value;settings.Save();
                if(!Program.IsAdmin)
                {
                    Process.Start(new ProcessStartInfo(Application.ExecutablePath,"--launch-auto --fps "+value+" --game-id "+settings.SelectedGame.Id){UseShellExecute=true,Verb="runas",WorkingDirectory=AppDomain.CurrentDomain.BaseDirectory});
                    Close();return;
                }
                starting=true;start.Enabled=false;fps.ReadOnly=true;settingsButton.Enabled=false;gameSelector.Enabled=false;start.Text=Strings.Starting;
                session=Session.Launch(settings.GamePath,value,delegate(string message){SetStatus(Strings.Preparing);Files.Log(message);},delegate {Application.DoEvents();return closing;});
                if(closing){session.Dispose();session=null;return;}
                session.Start();start.Text=Strings.Running;UpdateSessionStatus();
                HideToTray();
            }
            catch(Exception e)
            {
                if(session!=null){session.Dispose();session=null;}
                Files.Log(e.ToString());
                if(!closing)
                {
                    if(trayIcon.Visible)ShowFromTray();
                    var win32=e as System.ComponentModel.Win32Exception;
                    string reason=win32!=null && win32.NativeErrorCode==1223 ? Strings.ElevationCanceled :
                        e is GameVersionException ? Strings.VersionMismatch :
                        e is UnauthorizedAccessException || (win32!=null && win32.NativeErrorCode==5) ? Strings.AccessDenied :
                        Strings.LaunchFailed;
                    SetStatus(reason,true,e.Message);start.Text=Strings.Launch;start.Enabled=true;fps.ReadOnly=false;settingsButton.Enabled=true;gameSelector.Enabled=true;
                }
            }
            finally{starting=false;}
        }
        private void Poll()
        {
            if(starting||session==null)return;
            try
            {
                if(!session.Alive){bool persistent=session.Game.UsesRegistry;session.Stop();session.Dispose();session=null;start.Text=Strings.Launch;start.Enabled=true;fps.ReadOnly=false;settingsButton.Enabled=true;gameSelector.Enabled=true;SetStatus(persistent?Strings.GameClosedSaved:Strings.GameClosed);trayIcon.Text=Text;return;}
                session.Tick();
                UpdateSessionStatus();
            }
            catch(Exception e)
            {
                Files.Log(e.ToString());string restore=session.Stop();session.Dispose();session=null;
                start.Text=Strings.Launch;start.Enabled=true;fps.ReadOnly=false;settingsButton.Enabled=true;gameSelector.Enabled=true;
                SetStatus(Strings.UnlockStopped,true,e.Message+"\n"+restore);
                trayIcon.Text=Text;
                if(trayIcon.Visible)ShowFromTray();
            }
        }
        private void UpdateSessionStatus()
        {
            if(session==null || !session.Active)return;
            status.Text=session.Game.UsesRegistry?Strings.FrameRateSaved:Strings.RestoreOnExit;
            trayIcon.Text=Text+" · "+session.Target+" FPS";
        }
        internal void RenderPreview(string path)
        {
            Show();Application.DoEvents();
            using(var bitmap=new Bitmap(Width,Height)){DrawToBitmap(bitmap,new Rectangle(0,0,Width,Height));bitmap.Save(path,ImageFormat.Png);}
            using(var dialog=new SettingsForm(settings)){dialog.Show();Application.DoEvents();using(var bitmap=new Bitmap(dialog.Width,dialog.Height)){dialog.DrawToBitmap(bitmap,new Rectangle(0,0,dialog.Width,dialog.Height));bitmap.Save(Path.Combine(Path.GetDirectoryName(path),"settings-preview.png"),ImageFormat.Png);}dialog.Close();}
            Close();
        }
    }

    internal sealed class SettingsForm : ModernForm
    {
        private readonly AppSettings settings;
        private readonly TextBox pathText;
        private readonly Label pathStatus;

        internal SettingsForm(AppSettings value) : base(416,328)
        {
            settings=value;var game=settings.SelectedGame;
            Text=Brand.Name+" · "+Strings.Settings+" · "+game.DisplayName;StartPosition=FormStartPosition.CenterParent;ShowInTaskbar=false;Icon=Ui.IconFor(game);
            Controls.Add(Ui.Label(Strings.Settings,24,9,200,34,16,Ui.Text,true));
            var close=new IconButton("close",Ui.Rect(371,9,34,34)){TabIndex=3};
            close.Click+=delegate {Close();};Controls.Add(close);CancelButton=close;

            Controls.Add(Ui.Label(game.DisplayName,57,68,166,28,15,Ui.Text,true));
            pathStatus=Ui.Label("",226,68,166,28,12,Ui.Muted);pathStatus.TextAlign=ContentAlignment.MiddleRight;Controls.Add(pathStatus);
            bool found=GameLocator.IsGame(settings.GamePath,game);
            PathStatus(found?Strings.GameFound:Strings.GameNotFound,!found);
            pathText=new TextBox {AccessibleName=Strings.GamePath,Text=settings.GamePath??"",Bounds=Ui.Rect(37,118,342,58),
                Multiline=true,ReadOnly=true,BorderStyle=BorderStyle.None,BackColor=Ui.Subtle,ForeColor=Ui.Text,
                Font=Ui.Font(13),WordWrap=true,TabIndex=2,ScrollBars=ScrollBars.None};
            Controls.Add(pathText);
            if(String.IsNullOrWhiteSpace(pathText.Text))
            {
                pathText.Visible=false;
                var empty=Ui.Label(Strings.PathPlaceholder(game.ExeName),37,125,342,40,13,Ui.Muted);
                empty.BackColor=Ui.Subtle;Controls.Add(empty);
                pathText.TextChanged+=delegate {empty.Visible=false;pathText.Visible=true;};
            }
            Shown+=delegate {FitPath();};
            pathText.TextChanged+=delegate {FitPath();};
            var auto=new SoftButton(Strings.Detect,Ui.Rect(24,201,177,42),false,"detect"){TabIndex=0};Controls.Add(auto);
            var browse=new SoftButton(Strings.Browse,Ui.Rect(213,201,179,42),false,"folder"){TabIndex=1};Controls.Add(browse);
            auto.Click+=delegate
            {
                string detected=GameLocator.Detect(game);
                if(detected==null){PathStatus(Strings.SelectFile(game.ExeName),true);return;}
                SavePath(detected,Strings.GameFound);
            };
            browse.Click+=delegate
            {
                using(var dialog=new OpenFileDialog {Title=Strings.FileDialog(game.ExeName),Filter=game.DisplayName+" ("+game.ExeName+")|"+game.ExeName,CheckFileExists=true,Multiselect=false})
                {
                    if(GameLocator.IsGame(settings.GamePath))dialog.InitialDirectory=Path.GetDirectoryName(settings.GamePath);
                    if(dialog.ShowDialog(this)!=DialogResult.OK)return;
                    if(!GameLocator.IsGame(dialog.FileName,game)){PathStatus(Strings.SelectFile(game.ExeName),true);return;}
                    SavePath(dialog.FileName,Strings.PathSaved);
                }
            };
            Controls.Add(Ui.Label(Strings.Developer,24,281,100,26,13,Ui.Muted));
            var developer=Ui.Label("MissPinkElf",185,281,207,26,14,Ui.Text);developer.TextAlign=ContentAlignment.MiddleRight;Controls.Add(developer);
        }
        private void FitPath()
        {
            if(!pathText.IsHandleCreated)return;
            int lines=pathText.GetLineFromCharIndex(pathText.TextLength)+1;
            var scroll=lines>3?ScrollBars.Vertical:ScrollBars.None;
            if(pathText.ScrollBars!=scroll)pathText.ScrollBars=scroll;
            int height=Math.Min(Ui.S(62),Math.Max(1,lines)*pathText.Font.Height+Ui.S(2));
            pathText.Height=height;
            pathText.Top=Ui.S(145)-height/2;
        }
        private void PathStatus(string text,bool error)
        {
            pathStatus.ForeColor=error?Ui.Error:Ui.Accent;pathStatus.Text=text;
        }
        private void SavePath(string path,string message)
        {
            try{settings.SetGamePath(path);settings.Save();pathText.Text=settings.GamePath;PathStatus(message,false);}
            catch(Exception e){PathStatus(Strings.PathSaveFailed,true);Files.Log(e.Message);}
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g=e.Graphics;
            using(var p=new Pen(Ui.Line))
            {
                g.DrawLine(p,0,Ui.S(52),Width,Ui.S(52));
                g.DrawLine(p,Ui.S(24),Ui.S(267),Ui.S(392),Ui.S(267));
            }
            Ui.DrawGameIcon(g,settings.SelectedGame,Ui.Rect(24,69,26,26));
            Ui.Surface(g,Ui.Rect(24,105,368,81),8,Ui.Subtle,Color.Empty);
        }
    }
}
