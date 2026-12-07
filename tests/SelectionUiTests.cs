using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Globalization;
using System.Threading;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace NexusAnima240
{
    internal static class SelectionUiTests
    {
        private static readonly string[] MenuFiles={"BH3.exe","YuanShen.exe","StarRail.exe","PetitPlanet.exe","NexusAnima.exe"};
        private static void Check(bool value,string message){if(!value)throw new Exception(message);}
        private static T Field<T>(object value,string name)
        {return (T)value.GetType().GetField(name,BindingFlags.NonPublic|BindingFlags.Instance).GetValue(value);}
        private static string IconBytes(Icon icon)
        {using(var stream=new MemoryStream()){icon.Save(stream);return Convert.ToBase64String(stream.ToArray());}}
        private static void CheckSelection(MainForm form,GameProfile game,string path)
        {
            var settings=Field<AppSettings>(form,"settings");
            Check(form.Text=="FireFly Unlocker · "+game.DisplayName && Field<GameSelector>(form,"gameSelector").Text==game.DisplayName,"Window or header title does not match the selection");
            Check(settings.SelectedGame==game && settings.GamePath==path,"Selection did not activate its own saved path");
            var expected=Ui.IconFor(game);
            Check(IconBytes(form.Icon)==IconBytes(expected),"Window icon does not match the game");
            var tray=Field<NotifyIcon>(form,"trayIcon");
            Check(IconBytes(tray.Icon)==IconBytes(expected) && tray.Text==form.Text,"Tray identity does not match the game");
            using(var dialog=new SettingsForm(settings))
            {
                Check(dialog.Controls.OfType<TextBox>().Single().Text==path,"Settings displays the other game's path");
                Check(dialog.Controls.OfType<Label>().Any(x=>x.Text==game.DisplayName),"Settings is missing the selected game's name");
                Check(IconBytes(dialog.Icon)==IconBytes(expected),"Settings icon does not match the game");
            }
        }
        private static void CheckLanguages(GameProfile nexus)
        {
            var thread=Thread.CurrentThread;
            var ui=thread.CurrentUICulture;var region=thread.CurrentCulture;
            try
            {
                // Each row uses an intentionally unrelated regional format.
                foreach(string locale in new[]{"zh","zh-CN","zh-SG","zh-Hans","zh-CHS","zh-TW","zh-HK","zh-MO","zh-Hant","zh-CHT","en-US","ja-JP","de-DE","fr-FR"})
                {
                    bool chinese=locale=="zh" || locale.StartsWith("zh-",StringComparison.Ordinal);
                    thread.CurrentCulture=CultureInfo.GetCultureInfo(chinese?"en-US":"zh-CN");
                    thread.CurrentUICulture=CultureInfo.GetCultureInfo(locale);
                    Strings.Initialize();
                    Check(thread.CurrentUICulture.Name==(chinese?"zh-CN":"en-US"),locale+" UI language");
                    Check(thread.CurrentCulture.Name==(chinese?"en-US":"zh-CN"),locale+" regional format changed");
                    Check(Profile.All.All(g=>g.DisplayName==(chinese?g.Name:g.EnglishName)),locale+" game titles");
                    Check(nexus.TargetError==(chinese?"请输入 1–240 之间的整数":"Enter a whole number from 1 to 240"),locale+" input validation");
                    string game=chinese?"崩坏：因缘精灵":"Honkai: Nexus Anima";
                    string launch=chinese?"启动游戏":"Launch game";
                    string exit=chinese?"退出":"Exit";
                    string detect=chinese?"自动识别":"Auto-detect";
                    using(var form=new MainForm(false,137,nexus.Id))
                    {
                        Check(Field<SoftButton>(form,"start").Text==launch,locale+" launch label");
                        Check(Field<NotifyIcon>(form,"trayIcon").Text=="FireFly Unlocker · "+game,locale+" tray tooltip");
                        Check(Field<ContextMenuStrip>(form,"trayMenu").Items[2].Text==exit,locale+" tray action");
                        var selector=Field<GameSelector>(form,"gameSelector");
                        var items=Field<ContextMenuStrip>(selector,"popup").Items.Cast<ToolStripMenuItem>().ToArray();
                        Check(items.Select(item=>item.Text).SequenceEqual(MenuFiles.Select(file=>Profile.ForExecutable(file).DisplayName)),locale+" game order");
                        Check(selector.Text==game && selector.SelectedIndex==4 && items[4].Checked,locale+" game selection");
                        using(var dialog=new SettingsForm(Field<AppSettings>(form,"settings")))
                            Check(dialog.Controls.OfType<SoftButton>().Any(x=>x.Text==detect),locale+" settings action");
                    }
                }
                Console.WriteLine("PASS: All Chinese display languages use Simplified Chinese. Other languages use English regardless of regional format.");
            }
            finally{thread.CurrentUICulture=ui;thread.CurrentCulture=region;}
        }
        private static void Snapshot(MainForm form,string path)
        {
            form.ShowInTaskbar=false;form.Show();Application.DoEvents();
            using(var bitmap=new Bitmap(form.Width,form.Height))
            {form.DrawToBitmap(bitmap,new Rectangle(0,0,form.Width,form.Height));bitmap.Save(path,ImageFormat.Png);}
            form.Hide();
        }
        [STAThread] private static int Main()
        {
            string previous=Files.DataDir;
            string root=Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"selection-fixture-"+Guid.NewGuid().ToString("N")));
            Files.DataDir=root;Directory.CreateDirectory(root);
            try
            {
                Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
                Native.SetProcessDPIAware();Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);Ui.Initialize();
                var nexus=Profile.ForExecutable("NexusAnima.exe");var planet=Profile.ForExecutable("PetitPlanet.exe");
                var paths=new Dictionary<string,string>();
                foreach(var game in Profile.All)
                {
                    string folder=Path.Combine(root,game.Id);Directory.CreateDirectory(folder);
                    paths[game.Id]=Path.Combine(folder,game.ExeName);
                    File.WriteAllText(paths[game.Id],"owned UI fixture; never launched");
                    if(game.EngineName!=game.ExeName)File.WriteAllText(game.EnginePath(paths[game.Id]),"owned UI fixture");
                }
                new AppSettings{SelectedGameId=planet.Id,GamePath=paths[planet.Id],GamePaths=paths,FrameRate=137}.Save();
                CheckLanguages(nexus);
                using(var form=new MainForm(false,137))
                {
                    var selector=form.Controls.OfType<GameSelector>().Single();
                    CheckSelection(form,planet,paths[planet.Id]);
                    Check(selector.SelectedIndex==3,"Initial dropdown selection is wrong");
                    Console.WriteLine("PASS: the saved game initializes the dropdown, window, settings and tray identity.");
                    string planetIcon=IconBytes(form.Icon);
                    selector.SelectedGame=nexus;
                    CheckSelection(form,nexus,paths[nexus.Id]);
                    Check(IconBytes(form.Icon)!=planetIcon,"Both games use the same icon");
                    Snapshot(form,Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"nexus-selection.png"));
                    selector.SelectedGame=planet;
                    CheckSelection(form,planet,paths[planet.Id]);
                    Snapshot(form,Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"planet-selection.png"));
                    Check(Field<TextBox>(form,"fps").Text=="137","Switching changed the entered FPS");
                    Console.WriteLine("PASS: changing the real dropdown updates each game's title, icons and path while preserving the FPS.");
                    var iconSet=new HashSet<string>();
                    var menu=Field<ContextMenuStrip>(selector,"popup");
                    for(int i=0;i<MenuFiles.Length;i++)
                    {
                        var game=Profile.ForExecutable(MenuFiles[i]);
                        menu.Items[i].PerformClick();
                        Check(selector.SelectedIndex==i && selector.SelectedGame==game,"Wrong game for menu row "+i);
                        Check(menu.Items.Cast<ToolStripMenuItem>().Single(row=>row.Checked)==menu.Items[i],"Wrong checkmark for menu row "+i);
                        CheckSelection(form,game,paths[game.Id]);
                        Check(iconSet.Add(IconBytes(form.Icon)),"Two games share the same icon");
                        Snapshot(form,Path.Combine(AppDomain.CurrentDomain.BaseDirectory,game.Id+"-selection.png"));
                    }
                    selector.SelectedGame=planet;
                    Console.WriteLine("PASS: menu clicks select Honkai Impact 3rd, Genshin, Star Rail, Petit Planet and Nexus Anima in order, with matching paths, titles, icons and checkmarks.");
                    var honkai=Profile.ForExecutable("BH3.exe");
                    selector.SelectedGame=honkai;
                    Field<TextBox>(form,"fps").Text="480";
                    selector.SelectedGame=nexus;
                    Check(Field<TextBox>(form,"fps").Text=="137","Honkai 3 frame rate leaked to a capped game");
                    Check(Field<Label>(form,"fpsHint").Text.Contains("240"),"Other game's cap hint disappeared");
                    selector.SelectedGame=honkai;
                    Check(Field<TextBox>(form,"fps").Text=="480" && Field<Label>(form,"fpsHint").Text==honkai.TargetHint,"Honkai 3 lost its uncapped frame rate");
                    Field<TextBox>(form,"fps").Text=Int32.MaxValue.ToString();Snapshot(form,Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"honkai-large-fps.png"));
                    Field<TextBox>(form,"fps").Text="480";Snapshot(form,Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"honkai-impact-3rd-selection.png"));
                    selector.SelectedGame=planet;
                    Console.WriteLine("PASS: Honkai 3 retains 480 FPS independently and large positive integers fit the input.");
                    var saved=AppSettings.Load();
                    Check(Profile.All.All(game=>saved.GamePaths[game.Id]==paths[game.Id]),"A game path was lost during the full selection round trip");
                    Check(saved.SelectedGame==planet && saved.GamePaths[nexus.Id]==paths[nexus.Id] && saved.GamePaths[planet.Id]==paths[planet.Id],"Dropdown event did not persist both paths");
                }
                using(var reopened=new MainForm(false,AppSettings.Load().FrameRate))
                {
                    CheckSelection(reopened,planet,paths[planet.Id]);
                    Check(reopened.Controls.OfType<GameSelector>().Single().SelectedIndex==3,"Reopening lost the last selection");
                    reopened.Controls.OfType<GameSelector>().Single().SelectedGame=nexus;
                    CheckSelection(reopened,nexus,paths[nexus.Id]);
                }
                Console.WriteLine("PASS: reopening retains the last game and both custom paths.");
                using(var explicitSelection=new MainForm(false,137,planet.Id))
                {
                    CheckSelection(explicitSelection,planet,paths[planet.Id]);
                    Check(explicitSelection.Controls.OfType<GameSelector>().Single().SelectedIndex==3,"Explicit launch selection does not reach the dropdown");
                }
                Console.WriteLine("PASS: the explicit launch game overrides a different saved selection without losing its path.");
                return 0;
            }
            catch(Exception e){Console.WriteLine("FAIL: "+e);return 1;}
            finally
            {
                Files.DataDir=previous;
                string allowed=Path.GetFullPath(AppDomain.CurrentDomain.BaseDirectory).TrimEnd(Path.DirectorySeparatorChar)+Path.DirectorySeparatorChar;
                if(root.StartsWith(allowed,StringComparison.OrdinalIgnoreCase) && Path.GetFileName(root).StartsWith("selection-fixture-",StringComparison.Ordinal))Directory.Delete(root,true);
            }
        }
    }
}
