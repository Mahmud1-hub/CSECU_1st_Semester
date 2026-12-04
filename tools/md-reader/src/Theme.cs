using System.Windows;
using System.Windows.Media;

namespace MdReader
{
    /// <summary>Colour set for one theme. UI chrome reads it through DynamicResource keys;
    /// the document renderer reads the fields directly.</summary>
    sealed class Theme
    {
        public string Name;
        public bool IsDark;
        public Brush Bg, Fg, Muted, Accent, Border, Panel, Hover, Selection, Thumb, Input;
        public Brush CodeBg, InlineCodeBg, HeaderBg, StripeBg, Mark, MarkCurrent;
        public Brush Kw, Str, Com, Num, Typ, Pre, Var;
        public Brush Note, Tip, Important, Warning, Caution;

        static Brush B(string hex)
        {
            var b = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
            b.Freeze();
            return b;
        }

        public static Theme Light()
        {
            var t = new Theme();
            t.Name = "light"; t.IsDark = false;
            t.Bg = B("#FFFFFF"); t.Fg = B("#1F2328"); t.Muted = B("#59636E"); t.Accent = B("#0969DA");
            t.Border = B("#D1D9E0"); t.Panel = B("#F6F8FA"); t.Hover = B("#EAEEF2"); t.Selection = B("#DDF4FF");
            t.Thumb = B("#C4CBD3"); t.Input = B("#FFFFFF");
            t.CodeBg = B("#F6F8FA"); t.InlineCodeBg = B("#EBEEF1"); t.HeaderBg = B("#F2F4F7"); t.StripeBg = B("#FAFBFC");
            t.Mark = B("#FFF3A3"); t.MarkCurrent = B("#FFB54D");
            t.Kw = B("#CF222E"); t.Str = B("#0A3069"); t.Com = B("#6E7781"); t.Num = B("#0550AE");
            t.Typ = B("#953800"); t.Pre = B("#8250DF"); t.Var = B("#116329");
            t.Note = B("#0969DA"); t.Tip = B("#1A7F37"); t.Important = B("#8250DF"); t.Warning = B("#9A6700"); t.Caution = B("#CF222E");
            return t;
        }

        public static Theme Dark()
        {
            var t = new Theme();
            t.Name = "dark"; t.IsDark = true;
            t.Bg = B("#0D1117"); t.Fg = B("#E6EDF3"); t.Muted = B("#9198A1"); t.Accent = B("#4493F8");
            t.Border = B("#30363D"); t.Panel = B("#010409"); t.Hover = B("#1F2630"); t.Selection = B("#1B3150");
            t.Thumb = B("#3D444D"); t.Input = B("#0D1117");
            t.CodeBg = B("#151B23"); t.InlineCodeBg = B("#262C36"); t.HeaderBg = B("#161B22"); t.StripeBg = B("#11161D");
            t.Mark = B("#5C4A00"); t.MarkCurrent = B("#B36200");
            t.Kw = B("#FF7B72"); t.Str = B("#A5D6FF"); t.Com = B("#8B949E"); t.Num = B("#79C0FF");
            t.Typ = B("#FFA657"); t.Pre = B("#D2A8FF"); t.Var = B("#7EE787");
            t.Note = B("#4493F8"); t.Tip = B("#3FB950"); t.Important = B("#AB7DF8"); t.Warning = B("#D29922"); t.Caution = B("#F85149");
            return t;
        }

        /// <summary>Publish the chrome brushes so XAML styles (DynamicResource) follow the theme.</summary>
        public void Apply(ResourceDictionary r)
        {
            r["BgBrush"] = Bg; r["FgBrush"] = Fg; r["MutedBrush"] = Muted; r["AccentBrush"] = Accent;
            r["LineBrush"] = Border; r["PanelBrush"] = Panel; r["HoverBrush"] = Hover; r["SelBrush"] = Selection;
            r["ThumbBrush"] = Thumb; r["InputBrush"] = Input;
        }
    }
}
