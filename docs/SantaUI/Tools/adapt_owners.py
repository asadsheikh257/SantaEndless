"""Explicit, reviewable presentation hooks. Does not replace economy or gameplay owners."""
from pathlib import Path
ROOT=Path(__file__).resolve().parents[3]
def edit(relative, process):
    p=ROOT/relative
    text=p.read_text(encoding='utf-8-sig')
    if '// Santa UI presentation bridge' in text: raise RuntimeError('Already adapted: '+relative)
    result=process(text)
    p.write_text(result,encoding='utf-8',newline='\n')
def replace(s,old,new):
    assert s.count(old)==1,(old,s.count(old));return s.replace(old,new)
def enter(s,name,body):
    import re
    match=re.search(r'\b'+re.escape(name)+r'\s*\([^)]*\)\s*\{',s)
    assert match,name
    pos=match.end();return s[:pos]+'\n        '+body+'\n'+s[pos:]
def title(s):
    s=replace(s,'public class D3TitleCharacter : MonoBehaviour','public class D3TitleCharacter : MonoBehaviour')
    s=enter(s,'Start','if (santaUI) return;')
    s=enter(s,'UpdateText','if (santaUI) { santaUI.Refresh(); return; }')
    i=s.index('#if UNITY_EDITOR',s.index('public class'))
    return s[:i]+'''// Santa UI presentation bridge; legacy scenes retain their original path.
    public SantaEndless.UI.SantaMainUI santaUI;
    public void InitializeSantaUI()
    {
        instance=this;
        if (PlayerPrefs.GetInt("FirstTime")==0) { PlayerPrefs.SetInt("FirstTime",1); D3GameData.SaveLife(lifeInitial); }
        UpdateText();
    }
    '''+s[i:]
def shop(s):
    s=enter(s,'Start','if (santaUI) return;')
    s=enter(s,'UpdateSelectCharacter','if (santaUI) { selectPlayer=PlayerPrefs.GetInt("SelectPlayer"); selectHoverBoardr=PlayerPrefs.GetInt("selectHoverBoardr"); santaUI.SelectionChanged(); return; }')
    s=replace(s,'if (ListItemShop[i].ID == selectPlayer)','if (ListItemShop[i].ID == (santaPreviewIndex >= 0 ? santaPreviewIndex : selectPlayer))')
    pos=s.index('    public int selectPlayer;')
    return s[:pos]+'''    // Santa UI presentation bridge. Local setup never connects a store or initializes UGS.
    public SantaEndless.UI.SantaMainUI santaUI;
    int santaPreviewIndex=-1;
    public void InitializeSantaUI() { instace=this; selectPlayer=PlayerPrefs.GetInt("SelectPlayer"); selectHoverBoardr=PlayerPrefs.GetInt("selectHoverBoardr"); }
    public void ShowSantaPreview(int index)
    {
        if (PlayerCam && santaPreviewIndex==index) return;
        santaPreviewIndex=index; InstantiatePlayerCam();
    }
    public bool TryGetVerifiedPrice(D3ItemShop item,out string price)
    {
        price=null;
        if (!isIapReady || controller==null || item==null) return false;
        var product=controller.GetProducts().FirstOrDefault(p=>p.definition.id==item.ProductCode);
        if(product==null || !product.availableToPurchase || string.IsNullOrEmpty(product.metadata.localizedPriceString)) return false;
        price=product.metadata.localizedPriceString; return true;
    }
'''+s[pos:]
def hero(s):
    s=enter(s,'Start','if (santaUI) return;')
    s=enter(s,'UpdateText','if (santaUI) { santaUI.RefreshUpgrades(); return; }')
    pos=s.index('    public Text PriceTextSprintTime;')
    return s[:pos]+'    // Santa UI presentation bridge. Native Buy methods remain the transaction authority.\n    public SantaEndless.UI.SantaMainUI santaUI;\n'+s[pos:]
def attribute(s):
    s=replace(s,'public static D3GameAttribute gameAttribute;','public static D3GameAttribute gameAttribute;\n    // Santa UI presentation bridge: used only by the saved production route copies.\n    public bool gateUntilUiReady;')
    return replace(s,'isPlaying = true;\n\t}', 'isPlaying = !gateUntilUiReady;\n        pause = gateUntilUiReady;\n\t}')
def controller(s):
    s=replace(s,'if(D3GUIManager.instance !=null)','if(D3GUIManager.instance !=null && !D3GUIManager.instance.santaUI)')
    s=replace(s,'if (D3GameController', 'if (D3GameController') if False else s
    s=replace(s,'if (D3GUIManager.instance != null)\n\t\t\tD3GUIManager.instance.BGLoading.SetActive(false);','if (D3GUIManager.instance != null && D3GUIManager.instance.BGLoading)\n\t\t\tD3GUIManager.instance.BGLoading.SetActive(false);')
    return s.replace('//Loading method','// Santa UI presentation bridge: its loader observes pool readiness; legacy references remain optional.\n\t//Loading method',1)
def gui(s):
    pos=s.index('\tpublic enum ButtonType')
    s=s[:pos]+'''    // Santa UI presentation bridge. Null in all retained legacy scenes.
    public SantaEndless.UI.SantaGameUI santaUI;
    [System.NonSerialized] public bool santaSettled;
    public void ConfigureSantaTargets() { RestartStart(); }
'''+s[pos:]
    bridges={
        'Start':'if (santaUI) { instance=this; D3InputSystem.ConfigureGameplayKeys(this); if (!SoundManager) SoundManager=FindAnyObjectByType<D3SoundManager>(); return; }',
        'Update':'if (santaUI) { santaUI.EngineTick(); return; }',
        'UpdateText':'if (santaUI) { santaUI.RefreshUpgrades(); return; }',
        'BeginRunning':'if (santaUI) santaUI.OnRunning();',
        'exit':'if (santaUI) { SantaEndless.UI.SantaFlow.Home(); return; }',
        'sumExit':'if (santaUI) { SantaEndless.UI.SantaFlow.Home(); return; }',
        'restart':'if (santaUI) { SantaEndless.UI.SantaFlow.RequestGame(santaUI.Route); return; }',
        'pause':'if (santaUI) { santaUI.Pause(); return; }',
        'resume':'if (santaUI) { santaUI.Resume(); return; }',
        'resumeInSpecial':'if (santaUI && (SantaEndless.UI.SantaFlow.Busy || santaUI.CurrentPanel!="GameplayHUD")) return;',
        'OpenSettings':'if (santaUI) { santaUI.Command("settings"); return; }',
        'CloseSettingsAndSaveChangues':'if (santaUI) { santaUI.Command("settingsDone"); return; }',
        'OpenHeroWindow':'if (santaUI) { santaUI.Command("upgrades"); return; }',
        'CloseHeroWindow':'if (santaUI) { santaUI.Command("upgradesDone"); return; }',
        'OpenRewardWindow':'if (santaUI) return;',
        'CloseRewardWindow':'if (santaUI) return;',
        'NewLevel':'if (santaUI) { santaUI.Command("next"); return; }',
        'WindowBestScore':'if (santaUI) { santaUI.Record(); return; }',
        'CloseWindowBestScore':'if (santaUI) { WinGame(); return; }',
        'NoWinGame':'''if (santaUI) {
            if (santaSettled) return; santaSettled=true;
            if (D3GameAttribute.gameAttribute.lifeSave>0) {
                D3GameData.SaveLife(D3GameAttribute.gameAttribute.lifeSave-1);
                D3GameAttribute.gameAttribute.lifeSave=D3GameData.LoadLife();
            }
            santaUI.ShowFail(); return;
        }''',
        'WinGame':'''if (santaUI) {
            var a=D3GameAttribute.gameAttribute;
            if (!a.UseRandomScore && !a.UseSpecificScore) { NoWinGame(); return; }
            if (santaSettled) return; santaSettled=true;
            D3GameData.SaveCoin((int)a.Totalcoin+(int)a.coin);
            int rating=SantaEndless.UI.SantaGameUI.Rating(a.distance,a.ScoreToWin);
            if (rating>0 && D3LevelSystemManager.Instance && D3LevelSystemManager.Instance.EnabledLevelSystem)
                D3LevelSystemManager.Instance.CompletedLevel(D3LevelSystemManager.Instance.CurrentLevel,rating);
            santaUI.ShowComplete(); return;
        }''',
        'Revival':'if (santaUI) { santaUI.Revived(); return; }',
        'Reset':'if (santaUI) { santaSettled=false; D3GameAttribute.gameAttribute.showSumGUI=false; D3CameraFollow.instace.Reset(); return; }',
        'Fade_In':'if (santaUI) { santaUI.FadeIn(); return; }',
        'Fade_Out':'if (santaUI) { santaUI.StartCoroutine(santaUI.FadeBack()); return; }',
    }
    for name,body in bridges.items(): s=enter(s,name,body)
    return s
edit('Assets/3D Runner Engine/Scripts/Title/D3TitleCharacter.cs',title)
edit('Assets/3D Runner Engine/Scripts/Shop/D3ShopCharacter.cs',shop)
edit('Assets/3D Runner Engine/Scripts/Gameplay/D3HeroController.cs',hero)
edit('Assets/3D Runner Engine/Scripts/Gameplay/D3GameAttribute.cs',attribute)
edit('Assets/3D Runner Engine/Scripts/Gameplay/D3GameController.cs',controller)
edit('Assets/3D Runner Engine/Scripts/Gameplay/D3GUIManager.cs',gui)
print('Presentation hooks applied to six existing owners; legacy default branches retained.')
