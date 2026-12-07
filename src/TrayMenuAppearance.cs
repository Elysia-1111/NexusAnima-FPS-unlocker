using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace NexusAnima240
{
    internal static class TrayMenuAppearance
    {
        internal static ContextMenuStrip Create(Action open,Action exit)
        {
            var font=Ui.Font(14);
            var menu=new ContextMenuStrip
            {
                ShowImageMargin=false,ShowCheckMargin=false,Font=font,
                BackColor=Ui.Panel,ForeColor=Ui.Text,DropShadowEnabled=true,
                AutoSize=false,Renderer=new TrayMenuRenderer()
            };
            menu.Items.Add(Command("打开工具",false,open));
            menu.Items.Add(new ToolStripSeparator {AutoSize=false,Height=Ui.S(9),Margin=Padding.Empty});
            menu.Items.Add(Command("退出",true,exit));
            // WinForms measures a text-only menu without our custom icon column.
            // Keep the rows and popup at the same scaled width, including at high DPI.
            int inset=Ui.S(5);
            menu.Size=new Size(menu.Items[0].Width,2*Ui.S(36)+Ui.S(9)+2*inset);
            menu.Items[0].Margin=new Padding(0,Math.Max(0,inset-menu.Padding.Top),0,0);
            menu.Items[2].Margin=new Padding(0,0,0,Math.Max(0,inset-menu.Padding.Bottom));
            menu.Opened+=delegate
            {
                using(var outline=Ui.Rounded(new RectangleF(0,0,menu.Width,menu.Height),Ui.S(9)))
                    menu.Region=new Region(outline);
            };
            menu.Disposed+=delegate {font.Dispose();};
            return menu;
        }

        private static ToolStripMenuItem Command(string text,bool exit,Action click)
        {
            return new ToolStripMenuItem(text,null,delegate {click();})
            {
                Tag=exit,AutoSize=false,Size=new Size(Ui.S(156),Ui.S(36)),
                Padding=Padding.Empty,Margin=Padding.Empty,
                AccessibleName=text,DisplayStyle=ToolStripItemDisplayStyle.Text
            };
        }
    }

    internal sealed class TrayMenuRenderer : ToolStripProfessionalRenderer
    {
        internal TrayMenuRenderer() {RoundedEdges=false;}

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {e.Graphics.Clear(Ui.Panel);}

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;
            using(var outline=Ui.Rounded(new RectangleF(.5f,.5f,e.ToolStrip.Width-1,e.ToolStrip.Height-1),Ui.S(9)))
            using(var pen=new Pen(Ui.Line))e.Graphics.DrawPath(pen,outline);
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if(!e.Item.Selected || !e.Item.Enabled)return;
            e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;
            int inset=Ui.S(5);
            using(var shape=Ui.Rounded(new RectangleF(inset,0,e.Item.Width-2*inset,e.Item.Height),Ui.S(5)))
            using(var brush=new SolidBrush(Ui.Hover))e.Graphics.FillPath(brush,shape);
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            bool active=e.Item.Selected && e.Item.Enabled;
            var graphics=e.Graphics;
            var state=graphics.Save();
            // Draw at the menu's actual scale instead of using the fixed system image gutter.
            graphics.SmoothingMode=SmoothingMode.AntiAlias;
            graphics.TranslateTransform(Ui.S(15),e.Item.Height/2f-8*Ui.Scale);
            graphics.ScaleTransform(Ui.Scale,Ui.Scale);
            using(var pen=new Pen(active?Ui.Mint:Ui.Muted,1.45f))
            {
                pen.StartCap=pen.EndCap=LineCap.Round;pen.LineJoin=LineJoin.Round;
                if((bool)e.Item.Tag)
                {
                    graphics.DrawArc(pen,new RectangleF(2,2.5f,12,12),-53,286);
                    graphics.DrawLine(pen,8,1.5f,8,7.5f);
                }
                else
                {
                    using(var frame=Ui.Rounded(new RectangleF(1.5f,2.5f,13,11),2))graphics.DrawPath(pen,frame);
                    graphics.DrawLine(pen,2,6,14,6);
                }
            }
            graphics.Restore(state);
            int left=Ui.S(42);
            var bounds=new Rectangle(left,0,e.Item.Width-left-Ui.S(8),e.Item.Height);
            TextRenderer.DrawText(graphics,e.Text,e.TextFont,bounds,active?Ui.Mint:e.Item.Enabled?Ui.Text:Ui.Muted,
                TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine|TextFormatFlags.NoPadding|TextFormatFlags.NoPrefix);
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            int inset=Ui.S(12);
            using(var pen=new Pen(Ui.Line))e.Graphics.DrawLine(pen,inset,e.Item.Height/2,e.Item.Width-inset-1,e.Item.Height/2);
        }
    }
}
