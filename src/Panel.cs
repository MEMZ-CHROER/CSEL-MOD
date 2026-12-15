// CSEL F5 Mod Info Panel
// Shows basic mod list via BepInEx plugin enumeration

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Hacknet;
using Hacknet.Gui;

namespace CSEL
{
    internal static class Panel
    {
        /// <summary>Whether the panel is currently visible.</summary>
        internal static bool Show = false;

        private static bool _prevF5 = false;

        /// <summary>Call from the MainMenu draw postfix each frame.</summary>
        internal static void UpdateAndDraw()
        {
            bool f5 = Keyboard.GetState().IsKeyDown(Keys.F5);
            if (f5 && !_prevF5)
                Show = !Show;
            _prevF5 = f5;

            if (!Show) return;

            try
            {
                GuiData.startDraw();
                int x = 15, y = 45;
                TextItem.doFontLabel(new Vector2(x, y),
                    "+-- CSEL Extension v1.9.0 --+",
                    GuiData.font, new Color?(Color.Cyan), 400f, 18f, false);
                y += 20;

                DrawModStatus(x, ref y);

                TextItem.doFontLabel(new Vector2(x, y),
                    "|  Commands (exe = xxx)",
                    GuiData.smallfont, new Color?(Color.White), 400f, 16f, false);
                y += 18;
                TextItem.doFontLabel(new Vector2(x, y),
                    "|  clistmods cmodinfo cfullscreen clistdir",
                    GuiData.tinyfont, new Color?(Color.Gray), 400f, 14f, false);
                y += 14;
                TextItem.doFontLabel(new Vector2(x, y),
                    "|  ccrackall cfind csysinfo cwmi cclog",
                    GuiData.tinyfont, new Color?(Color.Gray), 400f, 14f, false);
                y += 14;
                TextItem.doFontLabel(new Vector2(x, y),
                    "|  ckfbs cxrestore cpscan cga ccredits",
                    GuiData.tinyfont, new Color?(Color.Gray), 400f, 14f, false);
                y += 14;
                TextItem.doFontLabel(new Vector2(x, y),
                    "|  cap cscall cusers cuseradd cuserdel",
                    GuiData.tinyfont, new Color?(Color.Gray), 400f, 14f, false);
                y += 14;
                TextItem.doFontLabel(new Vector2(x, y),
                    "|  cmkdir cportopen cportclose cmailsend",
                    GuiData.tinyfont, new Color?(Color.Gray), 400f, 14f, false);
                y += 14;
                TextItem.doFontLabel(new Vector2(x, y),
                    "|  cterminal capprx ccrash cseclevel cportprobe",
                    GuiData.tinyfont, new Color?(Color.Gray), 400f, 14f, false);
                y += 14;
                TextItem.doFontLabel(new Vector2(x, y),
                    "|  cdisco ctrace ctraceoff cfwadd cfwremove",
                    GuiData.tinyfont, new Color?(Color.Gray), 400f, 14f, false);
                y += 14;
                TextItem.doFontLabel(new Vector2(x, y),
                    "|  cproxylife ccompscan cmirror clogshow cdelnote",
                    GuiData.tinyfont, new Color?(Color.Gray), 400f, 14f, false);
                y += 14;
                TextItem.doFontLabel(new Vector2(x, y),
                    "|  crepl caddmission cnotesearch",
                    GuiData.tinyfont, new Color?(Color.Gray), 400f, 14f, false);
                y += 14;
                TextItem.doFontLabel(new Vector2(x, y),
                    "|  cdownload cupload crmfile crename cnewfile",
                    GuiData.tinyfont, new Color?(Color.Gray), 400f, 14f, false);
                y += 14;
                TextItem.doFontLabel(new Vector2(x, y),
                    "|  csetsec copenall ccloseall creboot caddnote",
                    GuiData.tinyfont, new Color?(Color.Gray), 400f, 14f, false);
                y += 14;
                TextItem.doFontLabel(new Vector2(x, y),
                    "|  [F5] Close",
                    GuiData.tinyfont, new Color?(Color.Gray), 400f, 14f, false);
                y += 14;
                TextItem.doFontLabel(new Vector2(x, y),
                    "+----------------------------+",
                    GuiData.font, new Color?(Color.Cyan), 400f, 16f, false);

                GuiData.endDraw();
            }
            catch { }
        }

        private static void DrawModStatus(int x, ref int y)
        {
            TextItem.doFontLabel(new Vector2(x, y),
                "|  Mod Status",
                GuiData.smallfont, new Color?(Color.White), 400f, 16f, false);
            y += 18;

            // Original HN: enumerate BepInEx plugins that have BepInPlugin attribute
            try
            {
                var loadedAssemblies = AppDomain.CurrentDomain.GetAssemblies();
                int pluginCount = 0;
                foreach (var asm in loadedAssemblies)
                {
                    foreach (var t in asm.GetExportedTypes())
                    {
                        if (t.GetCustomAttributes(false)
                            .Any(a => a.GetType().Name == "BepInPlugin"))
                        {
                            string name = t.Name;
                            TextItem.doFontLabel(new Vector2(x, y),
                                "|  " + name,
                                GuiData.tinyfont,
                                new Color?(Color.White), 400f, 16f, false);
                            y += 16;
                            pluginCount++;
                            if (pluginCount >= 30) break; // cap display
                        }
                    }
                    if (pluginCount >= 30) break;
                }
                if (pluginCount == 0)
                {
                    TextItem.doFontLabel(new Vector2(x, y),
                        "|  (no BepInEx plugins detected)",
                        GuiData.tinyfont,
                        new Color?(Color.Gray), 400f, 16f, false);
                    y += 16;
                }
            }
            catch { }
        }
    }
}
