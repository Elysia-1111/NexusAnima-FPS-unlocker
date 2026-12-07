using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace NexusAnima240
{
    // One selector serves as the game heading and as the only game switcher.
    internal sealed class GameSelector : Control
    {
        // The menu order is independent of installation detection and the saved game ID.
        private static readonly GameProfile[] Games=Profile.All.OrderBy(g=>g.MenuOrder).ToArray();
        private readonly ContextMenuStrip popup;
        private bool hovered,ignoreDismissClick;
        private int selectedIndex=-1;
        internal event EventHandler SelectedIndexChanged;
        internal GameProfile SelectedGame
        {
            get {return selectedIndex<0 ? null : Games[selectedIndex];}
            set {SelectedIndex=Array.IndexOf(Games,value);}
        }
        internal int SelectedIndex
        {
            get {return selectedIndex;}
            set
            {
                if(value==selectedIndex)return;
                if(value<0 || value>=Games.Length)throw new ArgumentOutOfRangeException("value");
                selectedIndex=value;
                Text=SelectedGame.DisplayName;
                AccessibleName=Strings.SelectedGame(Text);
                for(int i=0;i<popup.Items.Count;i++)((ToolStripMenuItem)popup.Items[i]).Checked=i==value;
                Invalidate();
                if(SelectedIndexChanged!=null)SelectedIndexChanged(this,EventArgs.Empty);
            }
        }
        internal GameSelector(Rectangle bounds)
        {
            SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.Selectable,true);
            Bounds=bounds;Font=Ui.Font(17,true);TabStop=true;Cursor=Cursors.Hand;
            AccessibleRole=AccessibleRole.ComboBox;AccessibleDescription=Strings.PickerHelp;
            int margin=Ui.S(5);
            popup=new ContextMenuStrip {
                ShowCheckMargin=false,ShowImageMargin=false,BackColor=Ui.Panel,
                DropShadowEnabled=true,AutoSize=false,
                Size=new Size(Width,Ui.S(44)*Games.Length+margin*2),
                Renderer=new GameListRenderer(),Font=Ui.Font(14),AccessibleName=Strings.SelectGame
            };
            for(int i=0;i<Games.Length;i++)
            {
                int index=i;
                var row=new GameItem(Games[i]) {AutoSize=false,Size=new Size(Width,Ui.S(44)),Margin=Padding.Empty,Padding=Padding.Empty};
                row.Click+=delegate {SelectedIndex=index;};
                popup.Items.Add(row);
            }
            popup.Items[0].Margin=new Padding(0,Math.Max(0,margin-popup.Padding.Top),0,0);
            popup.Opened+=delegate
            {
                using(var shape=Ui.Rounded(new RectangleF(0,0,popup.Width,popup.Height),Ui.S(10)))
                {
                    Region previous=popup.Region;popup.Region=new Region(shape);
                    if(previous!=null)previous.Dispose();
                }
                Invalidate();
            };
            popup.Closed+=delegate(object sender,ToolStripDropDownClosedEventArgs e)
            {
                if(IsDisposed || Disposing || !IsHandleCreated)return;
                hovered=ClientRectangle.Contains(PointToClient(MousePosition));
                // Windows can dismiss the popup before forwarding the same click to the selector.
                if(hovered && e.CloseReason==ToolStripDropDownCloseReason.AppClicked)
                {
                    ignoreDismissClick=true;
                    BeginInvoke(new Action(delegate {ignoreDismissClick=false;}));
                }
                Invalidate();
            };
        }
        internal void OpenMenu()
        {
            if(!Enabled || popup.Visible)return;
            popup.Show(this,new Point(0,Height+Ui.S(4)),ToolStripDropDownDirection.BelowRight);
            if(SelectedIndex>=0)popup.Items[SelectedIndex].Select();
        }
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if(e.Button!=MouseButtons.Left || !Enabled || ignoreDismissClick)return;
            Focus();
            if(popup.Visible)popup.Close();else OpenMenu();
        }
        protected override bool ProcessCmdKey(ref Message msg,Keys keyData)
        {
            switch(keyData)
            {
                case Keys.Space:case Keys.Enter:case Keys.F4:case Keys.Alt|Keys.Down:OpenMenu();return true;
                case Keys.Up:case Keys.Left:SelectedIndex=Math.Max(0,selectedIndex-1);return true;
                case Keys.Down:case Keys.Right:SelectedIndex=Math.Min(Games.Length-1,selectedIndex+1);return true;
                case Keys.Home:SelectedIndex=0;return true;
                case Keys.End:SelectedIndex=Games.Length-1;return true;
            }
            return base.ProcessCmdKey(ref msg,keyData);
        }
        protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);hovered=true;Invalidate();}
        protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hovered=false;Invalidate();}
        protected override void OnGotFocus(EventArgs e){base.OnGotFocus(e);Invalidate();}
        protected override void OnLostFocus(EventArgs e){base.OnLostFocus(e);Invalidate();}
        protected override void OnPaint(PaintEventArgs e)
        {
            var g=e.Graphics;g.Clear(Parent.BackColor);
            bool active=Enabled && (popup.Visible || (Focused && ShowFocusCues));
            if(active || (hovered && Enabled))
            {
                // Keep the highlight inside the control, including at fractional DPI.
                var saved=g.Save();
                g.SmoothingMode=SmoothingMode.AntiAlias;
                g.PixelOffsetMode=PixelOffsetMode.Half;
                float stroke=Ui.Scale*(active?1.6f:1f);
                var bounds=new RectangleF(stroke/2,stroke/2,Width-stroke,Height-stroke);
                using(var path=Ui.Rounded(bounds,Ui.S(10)-stroke/2))
                using(var gradient=Ui.Gradient(ClientRectangle))
                using(var pen=new Pen(gradient,stroke))
                {
                    if(hovered && !active)using(var fill=new SolidBrush(Ui.Subtle))g.FillPath(fill,path);
                    g.DrawPath(pen,path);
                }
                g.Restore(saved);
            }
            else Ui.Surface(g,ClientRectangle,10,Ui.Panel,Ui.Line);
            if(selectedIndex<0)return;
            Ui.DrawGameIcon(g,SelectedGame,Ui.Rect(12,10,38,38));
            TextRenderer.DrawText(g,Text,Font,new Rectangle(Ui.S(63),0,Width-Ui.S(106),Height),Enabled?Ui.Text:Ui.Muted,Ui.CaptionFlags|TextFormatFlags.EndEllipsis);
            Glyph.Draw(g,popup.Visible?"up":"down",Width-Ui.S(24),Height/2f,active?Ui.Accent:Ui.Muted);
        }
        protected override void Dispose(bool disposing)
        {
            if(disposing && popup!=null)popup.Dispose();
            base.Dispose(disposing);
        }

        private sealed class GameItem : ToolStripMenuItem
        {
            private readonly GameProfile game;
            internal GameItem(GameProfile game) : base(game.DisplayName){this.game=game;}
            protected override void OnPaint(PaintEventArgs e)
            {
                var g=e.Graphics;
                using(var bg=new SolidBrush(Ui.Panel))g.FillRectangle(bg,new Rectangle(Point.Empty,Size));
                var row=new Rectangle(Ui.S(5),Ui.S(1),Width-Ui.S(10),Height-2*Ui.S(1));
                if(Selected)Ui.GradientSurface(g,row,6,true);
                else if(Checked)Ui.Surface(g,row,6,Ui.Subtle,Color.Empty);
                Ui.DrawGameIcon(g,game,Ui.Rect(14,8,28,28));
                TextRenderer.DrawText(g,Text,Font,new Rectangle(Ui.S(54),0,Width-Ui.S(99),Height),Checked?Ui.Accent:Ui.Text,Ui.CaptionFlags);
                if(Checked)Glyph.Draw(g,"check",Width-Ui.S(24),Height/2f,Ui.Accent);
            }
        }
        private sealed class GameListRenderer : ToolStripProfessionalRenderer
        {
            protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e){e.Graphics.Clear(Ui.Panel);}
            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
            {Ui.Surface(e.Graphics,e.ToolStrip.ClientRectangle,10,Color.Empty,Ui.Line);}
        }
    }
}
