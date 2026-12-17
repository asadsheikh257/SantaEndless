using System.Threading.Tasks;
using SantaEndless.UI;
public static class FURunnerFinal {
 public static async Task<string> Run(){FU.Safe();await FU.Home();var ui=FU.Find<SantaMainUI>();ui.Command("settings");ui.settings.music.value=.08f;ui.settings.sfx.value=.25f;ui.Command("settingsDone");await FURunnerMovies.Six();await FURunnerMovies.Natural();await FUSideFilms.Run();return "Final six runner takes, natural acceleration/chase and full-body side comparisons completed";}
}
