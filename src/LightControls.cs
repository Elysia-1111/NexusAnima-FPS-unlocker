using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace NexusAnima240
{
    // All drawing coordinates here are logical pixels at 96 DPI.
    internal static class Glyph
    {
        internal static void Draw(Graphics graphics,string kind,float x,float y,Color color)
        {
            var saved=graphics.Save();
            graphics.SmoothingMode=SmoothingMode.AntiAlias;
            graphics.TranslateTransform(x,y);graphics.ScaleTransform(Ui.Scale,Ui.Scale);
            using(var p=new Pen(color,1.5f))
            {
                p.StartCap=p.EndCap=LineCap.Round;p.LineJoin=LineJoin.Round;
                switch(kind)
                {
                    case "settings":
                        // A continuous gear outline stays legible at title-bar size.
                        var points=new PointF[32];
                        for(int i=0;i<points.Length;i++)
                        {
                            double angle=(i-.5)*Math.PI/16;
                            float r=i%4<2?8.1f:6.3f;
                            points[i]=new PointF(r*(float)Math.Cos(angle),r*(float)Math.Sin(angle));
                        }
                        graphics.DrawPolygon(p,points);graphics.DrawEllipse(p,-2.6f,-2.6f,5.2f,5.2f);break;
                    case "minimize": graphics.DrawLine(p,-5,.5f,5,.5f);break;
                    case "close": graphics.DrawLine(p,-4.5f,-4.5f,4.5f,4.5f);graphics.DrawLine(p,4.5f,-4.5f,-4.5f,4.5f);break;
                    case "down":
                    case "up":
                        float d=kind=="up"?-1:1;
                        graphics.DrawLines(p,new[]{new PointF(-4.5f,-2*d),new PointF(0,2.5f*d),new PointF(4.5f,-2*d)});break;
                    case "check":
                        p.Width=1.8f;graphics.DrawLines(p,new[]{new PointF(-5,0),new PointF(-1.6f,3.5f),new PointF(5.5f,-4)});break;
                    case "play":
                        using(var b=new SolidBrush(color))
                        using(var path=new GraphicsPath())
                        {
                            path.AddLine(-4.5f,-5,-4.5f,5);
                            path.AddBezier(-4.5f,5,-4.5f,6.3f,-3.7f,6.6f,-2.6f,6);
                            path.AddLine(-2.6f,6,6,1.1f);
                            path.AddBezier(6,1.1f,7.1f,.5f,7.1f,-.5f,6,-1.1f);
                            path.AddLine(6,-1.1f,-2.6f,-6);
                            path.AddBezier(-2.6f,-6,-3.7f,-6.6f,-4.5f,-6.3f,-4.5f,-5);
                            graphics.FillPath(b,path);
                        }
                        break;
                    case "gauge":
                        using(var b=Ui.Gradient(new RectangleF(-10,-10,20,20),lineArt:true))
                        {
                            p.Brush=b;p.Width=2;graphics.DrawArc(p,-9,-8,18,18,150,240);
                            graphics.DrawLine(p,-7.8f,5.5f,7.8f,5.5f);
                            graphics.DrawLine(p,0,1,4.5f,-3.5f);
                            graphics.FillEllipse(b,-1.6f,-.6f,3.2f,3.2f);
                        }
                        break;
                    case "detect":
                        graphics.DrawArc(p,-6,-6,12,12,-55,300);
                        graphics.DrawLines(p,new[]{new PointF(3,-7.5f),new PointF(3.5f,-3),new PointF(-1,-2.5f)});break;
                    case "folder":
                        using(var path=new GraphicsPath())
                        {
                            path.AddLines(new[]{new PointF(-7,4.5f),new PointF(-7,-4.5f),new PointF(-6,-5.5f),new PointF(-2,-5.5f),new PointF(0,-3.5f),new PointF(6,-3.5f),new PointF(7,-2.5f),new PointF(7,4.5f),new PointF(6,5.5f),new PointF(-6,5.5f)});
                            path.CloseFigure();graphics.DrawPath(p,path);graphics.DrawLine(p,-7,-1,7,-1);
                        }
                        break;
                }
            }
            graphics.Restore(saved);
        }
    }

    internal sealed class FrameRateBox : TextBox
    {
        // On first click replace the previous target directly. A second click places the caret.
        private bool firstClick;
        protected override void OnEnter(EventArgs e)
        {
            base.OnEnter(e);
            firstClick=MouseButtons==MouseButtons.Left;
            if(!firstClick)SelectAll();
        }
        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if(firstClick && e.Button==MouseButtons.Left && SelectionLength==0)SelectAll();
            firstClick=false;
        }
    }

    internal abstract class LightButton : Button
    {
        protected bool hovered;
        protected bool pressed;
        protected LightButton(Rectangle bounds)
        {
            Bounds=bounds;FlatStyle=FlatStyle.Flat;FlatAppearance.BorderSize=0;
            Cursor=Cursors.Hand;UseVisualStyleBackColor=false;
            SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer,true);
        }
        protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);hovered=true;Invalidate();}
        protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hovered=false;Invalidate();}
        protected override void OnMouseDown(MouseEventArgs e){base.OnMouseDown(e);pressed=e.Button==MouseButtons.Left;Invalidate();}
        protected override void OnMouseUp(MouseEventArgs e){pressed=false;Invalidate();base.OnMouseUp(e);}
        protected override void OnMouseCaptureChanged(EventArgs e){base.OnMouseCaptureChanged(e);if(!Capture){pressed=false;Invalidate();}}
        protected override void OnKeyDown(KeyEventArgs e){base.OnKeyDown(e);if(e.KeyCode==Keys.Space){pressed=true;Invalidate();}}
        protected override void OnKeyUp(KeyEventArgs e){pressed=false;Invalidate();base.OnKeyUp(e);}
        protected override void OnLostFocus(EventArgs e){base.OnLostFocus(e);pressed=false;Invalidate();}
    }

    internal sealed class SoftButton : LightButton
    {
        private readonly bool primary;
        private readonly string symbol;
        internal SoftButton(string text,Rectangle bounds,bool primary,string symbol) : base(bounds)
        {
            Text=text;this.primary=primary;this.symbol=symbol;
            Font=Ui.Font(primary?16:14,primary);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g=e.Graphics;g.Clear(Parent.BackColor);
            Color ink=Enabled?Ui.Text:Ui.Muted;
            if(primary && Enabled)Ui.GradientSurface(g,ClientRectangle,9,false,hovered,pressed);
            else if(Enabled && (hovered || pressed))Ui.GradientSurface(g,ClientRectangle,9,true);
            else Ui.Surface(g,ClientRectangle,9,Enabled?Ui.Panel:Ui.Subtle,Focused && ShowFocusCues?Ui.Accent:Ui.Line);
            if(Focused && ShowFocusCues && primary && Enabled)
            {
                var focus=ClientRectangle;focus.Inflate(-Ui.S(3),-Ui.S(3));
                Ui.Surface(g,focus,6,Color.Empty,Ui.Accent);
            }
            bool drawIcon=Enabled && symbol!=null;
            int width=TextRenderer.MeasureText(g,Text,Font,Size.Empty,Ui.CaptionFlags).Width;
            int left=(Width-width-(drawIcon?Ui.S(24):0))/2;
            if(drawIcon)Glyph.Draw(g,symbol,left+Ui.S(7),Height/2f,primary?ink:Ui.Muted);
            TextRenderer.DrawText(g,Text,Font,new Rectangle(left+(drawIcon?Ui.S(24):0),0,width+Ui.S(3),Height),ink,Ui.CaptionFlags);
        }
    }

    internal sealed class IconButton : LightButton
    {
        private readonly string kind;
        internal IconButton(string kind,Rectangle bounds) : base(bounds)
        {
            this.kind=kind;
            AccessibleName=kind=="settings"?Strings.Settings:kind=="close"?Strings.Close:Strings.Minimize;
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            var g=e.Graphics;g.Clear(Parent.BackColor);
            bool active=Enabled && (hovered || (Focused && ShowFocusCues));
            bool close=kind=="close";
            if(active && close)Ui.Surface(g,ClientRectangle,7,Color.FromArgb(255,238,237),Color.Empty);
            else if(active)Ui.GradientSurface(g,ClientRectangle,7,true);
            Glyph.Draw(g,kind,Width/2f,Height/2f,!Enabled?Ui.Line:active?(close?Ui.Error:Ui.Text):Ui.Muted);
        }
    }
}
