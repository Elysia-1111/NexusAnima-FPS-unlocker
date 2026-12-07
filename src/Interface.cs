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
        internal static readonly Color Background=Color.FromArgb(30,32,52);
        internal static readonly Color Panel=Color.FromArgb(40,44,66);
        internal static readonly Color Text=Color.FromArgb(242,249,250);
        internal static readonly Color Muted=Color.FromArgb(158,173,190);
        internal static readonly Color Mint=Color.FromArgb(116,228,194);
        internal static readonly Color Blue=Color.FromArgb(145,178,243);
        internal static readonly Color Line=Color.FromArgb(63,77,94);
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
        internal static Font Font(float size,bool bold=false) { return new Font("Microsoft YaHei UI",size*Scale,bold ? FontStyle.Bold : FontStyle.Regular,GraphicsUnit.Pixel); }
        internal static Font NumberFont(float size) { return new Font("Segoe UI",size*Scale,FontStyle.Regular,GraphicsUnit.Pixel); }
        internal static Rectangle Rect(int x,int y,int w,int h) { return new Rectangle(S(x),S(y),S(w),S(h)); }
        internal static GraphicsPath Rounded(RectangleF bounds,float radius)
        {
            var path=new GraphicsPath(); float d=Math.Min(radius*2,Math.Min(bounds.Width,bounds.Height));
            path.AddArc(bounds.Left,bounds.Top,d,d,180,90); path.AddArc(bounds.Right-d,bounds.Top,d,d,270,90);
            path.AddArc(bounds.Right-d,bounds.Bottom-d,d,d,0,90); path.AddArc(bounds.Left,bounds.Bottom-d,d,d,90,90); path.CloseFigure(); return path;
        }
        internal static void StyleWindow(Form form)
        {
            try { int dark=1,corner=2,border=ColorTranslator.ToWin32(Line); DwmSetWindowAttribute(form.Handle,20,ref dark,4); DwmSetWindowAttribute(form.Handle,33,ref corner,4); DwmSetWindowAttribute(form.Handle,34,ref border,4); } catch { }
        }
        internal static Label Label(string text,int x,int y,int w,int h,float size,Color color,bool bold=false)
        { return new Label {Text=text,Bounds=Rect(x,y,w,h),Font=Font(size,bold),ForeColor=color,BackColor=Color.Transparent}; }
        internal static bool HasGame(string path)
        { var game=Profile.ForExecutable(path);if(game==null)return false;var processes=Process.GetProcessesByName(game.ProcessName);bool present=processes.Length!=0;foreach(var p in processes)p.Dispose();return present; }
    }

    internal sealed class SoftButton : Button
    {
        internal bool Primary;
        private bool hovered;
        internal SoftButton(string text,Rectangle bounds,bool primary)
        {
            Text=text; Bounds=bounds; Primary=primary; FlatStyle=FlatStyle.Flat;
            FlatAppearance.BorderSize=0; Font=Ui.Font(primary ? 17 : 13,true); Cursor=Cursors.Hand;
            SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer,true);
        }
        protected override void OnMouseEnter(EventArgs e) { hovered=true;Invalidate();base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { hovered=false;Invalidate();base.OnMouseLeave(e); }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;
            using(var background=new SolidBrush(Parent.BackColor))g.FillRectangle(background,ClientRectangle);
            var rect=new RectangleF(1,1,Width-2,Height-2);
            using(var shape=Ui.Rounded(rect,Ui.S(Primary ? 16 : 12)))
            {
                if(Primary && Enabled)
                { using(var brush=new LinearGradientBrush(rect,hovered ? Color.FromArgb(147,240,214) : Ui.Mint,hovered ? Color.FromArgb(169,196,255) : Ui.Blue,15f))g.FillPath(brush,shape); }
                else
                { using(var brush=new SolidBrush(hovered && Enabled ? Color.FromArgb(53,63,83) : Ui.Panel))g.FillPath(brush,shape); using(var pen=new Pen(Ui.Line))g.DrawPath(pen,shape); }
            }
            Color foreground=Primary && Enabled ? Color.FromArgb(25,48,57) : Enabled ? Ui.Text : Ui.Muted;
            TextRenderer.DrawText(g,Text,Font,ClientRectangle,foreground,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPadding);
            if(Focused && Enabled) { using(var pen=new Pen(Color.FromArgb(150,255,255,255),Ui.S(1)))using(var focus=Ui.Rounded(new RectangleF(Ui.S(4),Ui.S(4),Width-Ui.S(8),Height-Ui.S(8)),Ui.S(12)))g.DrawPath(pen,focus); }
        }
    }

    internal sealed class IconButton : Button
    {
        private readonly string kind;
        private bool hover;
        internal IconButton(string type,Rectangle bounds)
        {
            kind=type;Bounds=bounds;FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;Cursor=Cursors.Hand;TabStop=true;
            AccessibleName=type=="settings" ? "设置" : type=="close" ? "关闭" : "最小化";
            SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer,true);
        }
        protected override void OnMouseEnter(EventArgs e){hover=true;Invalidate();base.OnMouseEnter(e);}
        protected override void OnMouseLeave(EventArgs e){hover=false;Invalidate();base.OnMouseLeave(e);}
        protected override void OnPaint(PaintEventArgs e)
        {
            var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;g.Clear(Parent.BackColor);
            if(hover)using(var brush=new SolidBrush(Ui.Panel))using(var r=Ui.Rounded(new RectangleF(0,0,Width-1,Height-1),Ui.S(10)))g.FillPath(brush,r);
            g.TranslateTransform(Width/2f,Height/2f);g.ScaleTransform(Ui.Scale,Ui.Scale);
            using(var pen=new Pen(Enabled ? (hover ? Ui.Text : Ui.Muted) : Ui.Line,1.6f))
            {
                pen.StartCap=pen.EndCap=LineCap.Round;
                if(kind=="close"){g.DrawLine(pen,-4,-4,4,4);g.DrawLine(pen,4,-4,-4,4);}
                else if(kind=="minimize")g.DrawLine(pen,-5,3,5,3);
                else {g.DrawEllipse(pen,-5,-5,10,10);g.DrawEllipse(pen,-1.5f,-1.5f,3,3);for(int i=0;i<8;i++){double a=i*Math.PI/4;g.DrawLine(pen,(float)Math.Cos(a)*5,(float)Math.Sin(a)*5,(float)Math.Cos(a)*7,(float)Math.Sin(a)*7);}}
            }
        }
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
                if(point.Y<Ui.S(82) && GetChildAtPoint(point)==null)message.Result=new IntPtr(2);
            }
        }
    }

    internal sealed class GameSelector : ComboBox
    {
        internal GameSelector(Rectangle bounds)
        {
            Bounds=bounds;DropDownStyle=ComboBoxStyle.DropDownList;DrawMode=DrawMode.OwnerDrawFixed;
            FlatStyle=FlatStyle.Flat;BackColor=Ui.Panel;ForeColor=Ui.Text;Font=Ui.Font(14,true);
            ItemHeight=Ui.S(28);IntegralHeight=true;MaxDropDownItems=4;Cursor=Cursors.Hand;
            AccessibleName="选择游戏";
        }
        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if(e.Index<0)return;
            bool selected=(e.State&DrawItemState.Selected)!=0;
            bool closed=(e.State&DrawItemState.ComboBoxEdit)!=0;
            using(var brush=new SolidBrush(selected && !closed ? Color.FromArgb(52,77,83) : Ui.Panel))e.Graphics.FillRectangle(brush,e.Bounds);
            var bounds=e.Bounds;bounds.X+=Ui.S(9);bounds.Width-=Ui.S(14);
            TextRenderer.DrawText(e.Graphics,Items[e.Index].ToString(),Font,bounds,Enabled ? Ui.Text : Ui.Muted,TextFormatFlags.Left|TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis);
        }
        protected override void WndProc(ref Message message)
        {
            base.WndProc(ref message);
            bool paint=message.Msg==0x000f,print=message.Msg==0x0317 || message.Msg==0x0318;
            if(!IsHandleCreated || IsDisposed || (!paint && !print) || (print && message.WParam==IntPtr.Zero))return;
            using(var graphics=paint?Graphics.FromHwnd(Handle):Graphics.FromHdc(message.WParam))
            {
                // Preserve the native combo's keyboard/accessibility behavior while
                // matching its border and arrow to the surrounding dark panel.
                using(var background=new SolidBrush(Ui.Panel))graphics.FillRectangle(background,new Rectangle(Width-Ui.S(29),0,Ui.S(29),Height));
                using(var border=new Pen(Ui.Panel,Ui.S(2)))graphics.DrawRectangle(border,0,0,Width-1,Height-1);
                graphics.SmoothingMode=SmoothingMode.AntiAlias;
                float x=Width-Ui.S(15),y=Height/2f;
                using(var arrow=new Pen(Enabled?Ui.Mint:Ui.Muted,Ui.S(1.5f)))
                    graphics.DrawLines(arrow,new[]{new PointF(x-Ui.S(4),y-Ui.S(2)),new PointF(x,y+Ui.S(2)),new PointF(x+Ui.S(4),y-Ui.S(2))});
                if(Focused)using(var focus=new Pen(Ui.Line))graphics.DrawLine(focus,Ui.S(8),Height-2,Width-Ui.S(33),Height-2);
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
        private readonly Label gameTitle;
        private readonly PictureBox gamePicture;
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

        internal MainForm(bool auto,int? initialFps,string gameId=null) : base(520,474)
        {
            autoStart=auto;settings=AppSettings.Load();
            if(gameId!=null)
            {
                var requested=Array.Find(Profile.All,p=>p.Id==gameId);
                if(requested==null)throw new ArgumentException("不支持的游戏。");
                settings.SelectGame(requested);
            }
            settings.ResolveSelectedPath();
            if(initialFps.HasValue){if(!settings.SelectedGame.AcceptsTarget(initialFps.Value))throw new ArgumentOutOfRangeException("initialFps",settings.SelectedGame.TargetError);settings.FrameRate=initialFps.Value;}
            gamePicture=new PictureBox {Bounds=Ui.Rect(28,27,46,46),SizeMode=PictureBoxSizeMode.Zoom,BackColor=Color.Transparent};Controls.Add(gamePicture);
            gameTitle=Ui.Label("游戏",87,25,285,32,22,Ui.Text,true);Controls.Add(gameTitle);
            Controls.Add(Ui.Label("FPS解锁工具",89,60,200,22,12,Ui.Muted));
            settingsButton=new IconButton("settings",Ui.Rect(383,27,32,32));Controls.Add(settingsButton);
            var minimize=new IconButton("minimize",Ui.Rect(421,27,32,32));Controls.Add(minimize);
            closeButton=new IconButton("close",Ui.Rect(459,27,32,32));Controls.Add(closeButton);
            tips.SetToolTip(settingsButton,"设置");tips.SetToolTip(minimize,"收起到系统托盘");
            settingsButton.Click+=delegate {ShowSettings();};minimize.Click+=delegate {HideToTray();};closeButton.Click+=delegate {Close();};
            var gameLabel=Ui.Label("游戏",49,118,55,23,13,Ui.Muted);gameLabel.BackColor=Ui.Panel;Controls.Add(gameLabel);
            gameSelector=new GameSelector(Ui.Rect(117,110,359,34)){TabIndex=0};
            foreach(var game in Profile.All)gameSelector.Items.Add(game.Name);
            gameSelector.SelectedIndex=Array.IndexOf(Profile.All,settings.SelectedGame);Controls.Add(gameSelector);
            tips.SetToolTip(gameSelector,"切换游戏 · 分别记住游戏路径");
            var caption=Ui.Label("目标帧率",49,191,130,22,13,Ui.Muted);caption.BackColor=Ui.Panel;Controls.Add(caption);
            fps=new TextBox {AccessibleName="目标帧率",Bounds=Ui.Rect(100,215,225,79),Text=settings.FrameRate.ToString(),TextAlign=HorizontalAlignment.Center,Font=Ui.NumberFont(61),BorderStyle=BorderStyle.None,BackColor=Ui.Panel,ForeColor=Ui.Text,MaxLength=10,TabIndex=1};Controls.Add(fps);
            var suffix=Ui.Label("FPS",329,248,80,28,18,Ui.Mint);suffix.BackColor=Ui.Panel;Controls.Add(suffix);
            fpsHint=Ui.Label(settings.SelectedGame.TargetHint,49,302,300,20,11,Ui.Muted);fpsHint.BackColor=Ui.Panel;Controls.Add(fpsHint);
            fps.KeyPress+=delegate(object sender,KeyPressEventArgs e){if(!Char.IsControl(e.KeyChar)&&!Char.IsDigit(e.KeyChar))e.Handled=true;};
            fps.TextChanged+=delegate {invalid=false;FitFrameRate();Invalidate();};FitFrameRate();
            start=new SoftButton("启动游戏",Ui.Rect(28,356,464,57),true){TabIndex=2};Controls.Add(start);
            start.Click+=delegate {StartGame();};AcceptButton=start;
            status=Ui.Label("",28,433,464,23,11,Ui.Muted);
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
                        MessageBox.Show(this,"恢复帧率未完成，请正常退出并重新打开游戏。",Text,MessageBoxButtons.OK,MessageBoxIcon.Information);
                    session.Dispose();session=null;
                }
            };
        }
        private void RefreshGameIdentity()
        {
            var game=settings.SelectedGame;
            fpsHint.Text=game.TargetHint;
            tips.SetToolTip(closeButton,game.UsesRegistry?"退出工具 · 保留崩坏3帧率设置":"关闭并恢复游戏帧率");
            gameTitle.Text=game.Name;
            Text=gameTitle.Text+" FPS解锁工具";
            Icon next=(Icon)Ui.IconFor(game).Clone();
            var previous=selectedGameIcon;selectedGameIcon=next;Icon=next;trayIcon.Icon=next;trayIcon.Text=Text;
            var previousImage=gamePicture.Image;gamePicture.Image=next.ToBitmap();
            if(previousImage!=null)previousImage.Dispose();if(previous!=null)previous.Dispose();
        }
        private void UpdatePathStatus()
        {
            status.Text=GameLocator.IsGame(settings.GamePath,settings.SelectedGame) ? "游戏路径已就绪 · 启动后自动收起到托盘" : "未找到"+settings.SelectedGame.Name+" · 请在设置中选择路径";
            tips.SetToolTip(status,null);
        }
        private void SwitchGame()
        {
            if(starting || session!=null || gameSelector.SelectedIndex<0)return;
            try
            {
                int value;if(Int32.TryParse(fps.Text,out value)&&settings.SelectedGame.AcceptsTarget(value))settings.FrameRate=value;
                settings.SelectGame(Profile.All[gameSelector.SelectedIndex]);fps.Text=settings.FrameRate.ToString();
                RefreshGameIdentity();UpdatePathStatus();settings.Save();
            }
            catch(Exception e){status.Text="切换未完成 · 将鼠标移至此处查看原因";tips.SetToolTip(status,e.Message);Files.Log(e.ToString());}
        }
        private void FitFrameRate()
        {
            int size=fps.Text.Length<=4?61:fps.Text.Length<=6?43:31;
            if(Math.Abs(fps.Font.Size-size*Ui.Scale)<0.01f)return;
            var previous=fps.Font;fps.Font=Ui.NumberFont(size);previous.Dispose();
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
                if(gamePicture!=null && gamePicture.Image!=null){gamePicture.Image.Dispose();gamePicture.Image=null;}
                if(selectedGameIcon!=null){selectedGameIcon.Dispose();selectedGameIcon=null;}
                tips.Dispose();
            }
            base.Dispose(disposing);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;
            using(var selector=Ui.Rounded(Ui.Rect(28,104,464,48),Ui.S(13)))
            {using(var fill=new SolidBrush(Ui.Panel))g.FillPath(fill,selector);using(var pen=new Pen(Ui.Line))g.DrawPath(pen,selector);}
            var rect=Ui.Rect(28,172,464,163);
            using(var path=Ui.Rounded(rect,Ui.S(20)))
            {using(var fill=new SolidBrush(Ui.Panel))g.FillPath(fill,path);using(var pen=new Pen(invalid ? Color.FromArgb(238,164,178) : Ui.Line,Ui.S(1)))g.DrawPath(pen,path);}
            using(var brush=new LinearGradientBrush(Ui.Rect(48,172,150,2),Ui.Mint,Color.FromArgb(0,Ui.Blue),0f))g.FillRectangle(brush,Ui.Rect(48,172,150,2));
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
            {invalid=true;status.Text=settings.SelectedGame.TargetError;Invalidate();fps.Focus();return;}
            settings.ResolveSelectedPath();
            if(!GameLocator.IsGame(settings.GamePath,settings.SelectedGame)){ShowSettings();if(!GameLocator.IsGame(settings.GamePath,settings.SelectedGame))return;}
            RefreshGameIdentity();
            if(Ui.HasGame(settings.GamePath)){status.Text="请先正常退出"+gameTitle.Text+"，再从这里启动";return;}
            try
            {
                settings.FrameRate=value;settings.Save();
                if(!Program.IsAdmin)
                {
                    Process.Start(new ProcessStartInfo(Application.ExecutablePath,"--launch-auto --fps "+value+" --game-id "+settings.SelectedGame.Id){UseShellExecute=true,Verb="runas",WorkingDirectory=AppDomain.CurrentDomain.BaseDirectory});
                    Close();return;
                }
                starting=true;start.Enabled=false;fps.ReadOnly=true;settingsButton.Enabled=false;gameSelector.Enabled=false;start.Text="正在启动…";
                session=Session.Launch(settings.GamePath,value,delegate(string message){status.Text="正在等待游戏准备就绪…";Files.Log(message);},delegate {Application.DoEvents();return closing;});
                if(closing){session.Dispose();session=null;return;}
                session.Start();start.Text="游戏运行中";UpdateSessionStatus();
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
                    status.Text=win32!=null && win32.NativeErrorCode==1223 ? "已取消管理员确认" :
                        e.Message.Contains("指纹") || e.Message.Contains("版本") || e.Message.Contains("特征") ? "游戏版本不匹配 · 请更新工具后重试" :
                        e.Message.Contains("拒绝") || (win32!=null && win32.NativeErrorCode==5) ? "游戏访问被拒绝 · 请退出游戏后重试" :
                        "启动未完成 · 将鼠标移至此处查看原因";
                    tips.SetToolTip(status,e.Message);start.Text="启动游戏";start.Enabled=true;fps.ReadOnly=false;settingsButton.Enabled=true;gameSelector.Enabled=true;
                }
            }
            finally{starting=false;}
        }
        private void Poll()
        {
            if(starting||session==null)return;
            try
            {
                if(!session.Alive){bool persistent=session.Game.UsesRegistry;session.Stop();session.Dispose();session=null;start.Text="启动游戏";start.Enabled=true;fps.ReadOnly=false;settingsButton.Enabled=true;gameSelector.Enabled=true;status.Text=persistent?"游戏已退出 · 崩坏3帧率设置已保留":"游戏已退出 · 已恢复默认状态";trayIcon.Text=Text;return;}
                session.Tick();
                UpdateSessionStatus();
            }
            catch(Exception e)
            {
                Files.Log(e.ToString());string restore=session.Stop();session.Dispose();session=null;
                start.Text="启动游戏";start.Enabled=true;fps.ReadOnly=false;settingsButton.Enabled=true;gameSelector.Enabled=true;
                status.Text="解锁已停止 · 将鼠标移至此处查看原因";tips.SetToolTip(status,e.Message+"\n"+restore);
                trayIcon.Text=Text;
                if(trayIcon.Visible)ShowFromTray();
            }
        }
        private void UpdateSessionStatus()
        {
            if(session==null || !session.Active)return;
            status.Text="目标 "+session.Target+" FPS · "+(session.Game.UsesRegistry?"帧率设置已保存":"关闭工具将恢复游戏设定");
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
        internal SettingsForm(AppSettings value) : base(520,370)
        {
            settings=value;Text="设置 · FPS解锁工具";StartPosition=FormStartPosition.CenterParent;ShowInTaskbar=false;
            Icon=Ui.IconFor(settings.SelectedGame);
            Controls.Add(Ui.Label("设置",28,27,270,34,23,Ui.Text,true));
            var close=new IconButton("close",Ui.Rect(459,27,32,32));close.Click+=delegate {Close();};Controls.Add(close);
            Controls.Add(Ui.Label("游戏路径 · "+settings.SelectedGame.Name,29,90,450,25,14,Ui.Text,true));
            pathStatus=Ui.Label(GameLocator.IsGame(settings.GamePath,settings.SelectedGame) ? "已识别游戏位置" : "自动识别失败，请手动选择",29,119,450,22,11,Ui.Muted);Controls.Add(pathStatus);
            pathText=new TextBox {AccessibleName="游戏路径",Text=settings.GamePath??"",Bounds=Ui.Rect(42,156,434,45),Multiline=true,ReadOnly=true,BorderStyle=BorderStyle.None,BackColor=Ui.Panel,ForeColor=Ui.Text,Font=Ui.Font(12),WordWrap=true};Controls.Add(pathText);
            var auto=new SoftButton("自动识别",Ui.Rect(28,216,223,40),false);Controls.Add(auto);
            var browse=new SoftButton("选择游戏文件",Ui.Rect(265,216,227,40),false);Controls.Add(browse);
            auto.Click+=delegate
            {
                string found=GameLocator.Detect(settings.SelectedGame);
                if(found==null){pathStatus.Text="未找到游戏，请手动选择游戏本体";return;}
                SavePath(found,"已自动识别游戏位置");
            };
            browse.Click+=delegate
            {
                var game=settings.SelectedGame;
                using(var dialog=new OpenFileDialog {Title="选择 "+game.ExeName,Filter=game.Name+" ("+game.ExeName+")|"+game.ExeName,CheckFileExists=true,Multiselect=false})
                {
                    if(GameLocator.IsGame(settings.GamePath))dialog.InitialDirectory=Path.GetDirectoryName(settings.GamePath);
                    if(dialog.ShowDialog(this)!=DialogResult.OK)return;
                    if(!GameLocator.IsGame(dialog.FileName,game)){pathStatus.Text="请选择"+game.Name+"的 "+game.ExeName;return;}
                    SavePath(dialog.FileName,"已保存游戏路径");
                }
            };
            Controls.Add(Ui.Label("开发者",29,307,120,23,12,Ui.Muted));
            var developer=Ui.Label("MissPinkElf",250,303,242,29,18,Ui.Mint,true);developer.TextAlign=ContentAlignment.MiddleRight;Controls.Add(developer);
        }
        private void SavePath(string path,string message)
        {try{settings.SetGamePath(path);settings.Save();pathText.Text=settings.GamePath;pathStatus.Text=message+" · "+settings.SelectedGame.Name;}catch(Exception e){pathStatus.Text="路径保存失败";Files.Log(e.Message);}}
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;
            using(var r=Ui.Rounded(Ui.Rect(28,146,464,60),Ui.S(12)))
            {using(var b=new SolidBrush(Ui.Panel))e.Graphics.FillPath(b,r);using(var p=new Pen(Ui.Line))e.Graphics.DrawPath(p,r);}
            using(var p=new Pen(Ui.Line))e.Graphics.DrawLine(p,Ui.S(28),Ui.S(285),Ui.S(492),Ui.S(285));
        }
    }
}
