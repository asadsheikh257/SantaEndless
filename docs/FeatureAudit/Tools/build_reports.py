"""Build cross-linked audit tables from reviewed traces and actual native exports.
No Assets, ProjectSettings, registry, services or Editor state are written here.
"""
from pathlib import Path
import csv,json,re,collections,hashlib,datetime,subprocess
from feature_specs import FEATURES,ROOT
DOC=ROOT/'docs/FeatureAudit';E=DOC/'Evidence'
BASE='3531b02a41a0e5683da4e5fb0bbeb0da2aa20def'
def read(p):return json.loads(p.read_text(encoding='utf-8-sig'))
def writecsv(name,rows,fields=None):
    if fields is None:fields=list(rows[0]) if rows else []
    with (DOC/name).open('w',encoding='utf-8',newline='')as f:
        w=csv.DictWriter(f,fieldnames=fields,extrasaction='ignore');w.writeheader();w.writerows(rows)
def j(v):return json.dumps(v,ensure_ascii=False,separators=(',',':'))
def ids(ns):return ';'.join(f'FEAT-{n:03}'for n in sorted(set(ns)))
def source_link(ref):
    if not re.search(r':\d+$',ref):return '[negative-search and coverage evidence](Evidence/FEATURE_SEARCH.json), [native inventory](Evidence/ASSET_INDEX.json), [all source](Evidence/SOURCE_INVENTORY.json)'
    path,line=ref.rsplit(':',1)
    return f'[{Path(path).name}:{line}](https://github.com/asadsheikh257/SantaEndless/blob/{BASE}/'+path.replace(' ','%20')+f'#L{line})'
index=read(E/'ASSET_INDEX.json');native=[]
for item in index['rows']:
    if item['file']:
        obj=read(E/item['file']);obj['_evidence']='Evidence/'+item['file'];obj['_kind']=item['kind'];native.append(obj)
runtime=[]
for p in sorted(E.glob('Runtime_UI_*.json')):
    obj=read(p);obj['_evidence']='Evidence/'+p.name;obj['_kind']='Runtime snapshot (service-isolated fixture)';runtime.append(obj)
allviews=native+runtime

# The full native component tables retain exact property paths and asset references.
cfg=[];catalog=[];roster=[];pickups=[];scenes=[]
for view in native:
    for c in view['configs']:
        p=c['properties']
        for key,value in p.items():
            cfg.append(dict(asset=view['asset'],componentHierarchy=c['path'],ownerClass=c['type'],propertyPath=key,serializedValue=j(value),activeSelf=c['activeSelf'],activeInHierarchy=c['activeInHierarchy'],evidence=view['_evidence']))
        if c['type']=='D3ShopCharacter':
            for n in range(int(re.search(r'\d+',p['ListItemShop']).group())):
                pre=f'ListItemShop.Array.data[{n}].'
                catalog.append(dict(scene=view['asset'],rowIndex=n,**{k:p.get(pre+k,'') for k in ['TypeItem','Name','ProductCode','ProductType','ID','Cant','Price','Unlocked','OnlyForCharacterTypeAddPrefab']},ownershipKey=(str(p.get(pre+'Name',''))+str(p.get(pre+'ID',''))) if p.get(pre+'TypeItem')in ['Character','HoverBoard']else 'EnableUnityADS'if p.get(pre+'ProductType')=='RealMoneyNoADS'else '',binding='D3ListItemShop.Start AddListener -> BuyOrSelectItem or BuyConsumableOrNoConsumableItem',evidence=view['_evidence']))
        if c['type']=='D3Controller'and view['_kind']=='Prefab':
            keys=['Name','HoverBoardList','ImmortalityTimeWhenRevived','gravity','jumpValue']+[v+k for k in ['SprintTime','SpecialTime','MultiplyTime','MagnetTime','ShieldTime']for v in ['Add','CurrentAdd','InitialPrice','CurrentPrice']]+['Add'+k+'TimeMax'for k in ['Sprint','Special','Multiply','Magnet','Shield']]
            roster.append(dict(prefab=view['asset'],upgradeNamespace=c['path'].split(':')[-1].split(' [')[0],**{k:p.get(k,'')for k in keys},evidence=view['_evidence']))
        if c['type']=='D3Item'and view['_kind']=='Prefab':
            consumers=[]
            for scene in native:
                if scene['_kind']!='Scene'or '/SceneGame/'not in scene['asset']:continue
                if any(view['asset']in str(v)for cc in scene['configs']for k,v in cc['properties'].items()if cc['type']=='D3PatternSystem'):consumers.append(scene['asset'])
            pickups.append(dict(prefab=view['asset'],component=c['path'],**{k:p.get(k,'')for k in ['typeItem','duration','itemEffectValue','scoreAdd','decreaseLife','speedMove','percentPlay','effectHit']},consumedBy=';'.join(consumers),classification='CONFIGURED_POOL_CONSUMER'if consumers else 'NO_DIRECT_SCENE_POOL_REFERENCE_FOUND',evidence=view['_evidence']))
    if view['_kind']=='Scene':
        enabled=next((s for s in index['buildScenes']if s['path']==view['asset']),None)
        own={c['type']:c['properties']for c in view['configs']}
        a=own.get('D3GameAttribute',{});g=own.get('D3GameController',{});gui=own.get('D3GUIManager',{});t=own.get('D3TitleCharacter',{})
        scenes.append(dict(path=view['asset'],buildIndex=enabled['index']if enabled else '',enabled=bool(enabled and enabled['enabled']),classification='PLAYER_REACHABLE'if enabled else 'OWNER_RECOVERY_NOT_IN_BUILD'if '_Recovery/'in view['asset']else 'IMPORTED_OR_DEMO_NOT_IN_BUILD',controls=len(view['controls']),missingScripts=view['missingScripts'],AutoRun=gui.get('AutoRun',''),enemy=g.get('UseEnemyFollower',''),goalMinimum=a.get('MinScoreToWin',''),goalMaximumExclusive=a.get('MaxScoreToWin',''),usesStars=a.get('UseStartSystem',''),titleTarget=a.get('SceneTitleToload',''),gameTarget=t.get('GameScene',''),evidence=view['_evidence']))
writecsv('CONFIGURATION_CATALOG.csv',cfg);writecsv('SHOP_CATALOG.csv',catalog);writecsv('ROSTER_AND_UPGRADES.csv',roster);writecsv('PICKUP_CATALOG.csv',pickups);writecsv('SCENE_REGISTER.csv',scenes)

def semantic(path,methods='',context=''):
    text=(path+' '+methods+' '+context).lower()
    for kind,num in [('sprinttime',24),('specialtime',25),('multiplytime',26),('magnettime',27),('shieldtime',28)]:
        if kind in text:return [num,37,66]
    if 'restor' in methods.lower():return [47]
    if 'activatehoverboard'in text:return [23,38]
    if 'clickonsavemebutton'in text:return [9,18]
    if 'gotoScene'.lower() in text:return [1]
    if any(s in text for s in ['startgame','onClick_loadlevel'.lower()]):return [2,13,18]
    if 'settings'in text or any(s in text for s in ['music','sfx','soundtext']):return [30]
    if 'bestscore'in text:return [29,63,66]
    if 'rewardads'in text:return [40,42]
    if any(s in text for s in ['adslife','adshover','adscoin','showrewarded']):return [39,42]
    if 'rewardwindow'in text:return [41]
    if 'windowlevel'in text or 'levelsystem'in text or 'levelobj'in text or context.startswith('Level '):return [13,14]
    if 'gameover'in text:return [9,18,29,68]
    if 'wingame'in text or 'newlevel'in text:return [14,29]
    if any(s in text for s in ['loading','fade']):return [2,69]
    if 'shop'in text or 'buyorselectitem'in text or 'buyconsumable'in text:
        if 'hoverboardkeyuse'in context.lower()or '|life|'in context.lower():return [19,22,37]
        if '|hoverboard|'in context.lower()or 'hoverboardpanel'in text:return [22,37]
        if '|character|'in context.lower()or 'heropanel'in text:return [20,21,37]
        if 'nonconsumable'in text or 'no ads'in text:return [45,46]
        return [19,20,21,22,37,45]
    if 'hero'in text:return [20,24,25,26,27,28,66]
    if 'windowNoLife'.lower()in text or 'totallife'in text or 'totalhoverboard'in text:return [18,19,39]
    if 'pause'in text or 'resume'in text or 'restart'in text or 'sumexit'in text or methods in ['exit']:return [8]
    if 'titlegui'in text:return [1,2,20,30]
    if 'in-game'in text:return [38]
    return [38]if 'canvas'in text else [48]

# Every inspected semantic panel/container has an exact native path. Rows explicitly
# distinguish layout containers and unbuilt content from independently reachable panels.
panels=[];panelkeys={};panelobjects={}
for view in allviews:
    for p in view['panels']:
        key=(view['asset'],p['path'])
        if key in panelkeys:continue
        pid=f'PANEL-{len(panels)+1:03}';panelkeys[key]=pid;panelobjects[pid]=p
        name=p['path'].split('/')[-1];fs=semantic(p['path']);isgame='3DRunnerGameScene/'in p['path'];unbuilt=view['asset']not in [s['path']for s in index['buildScenes']]
        role='Layout/container within owning panel; no independent screen transition found'
        if re.search(r'/(Settings|Shop|Hero|WindowNoLife|RewardWindow|TitleGUI|Pause|GameOver|WinGame|BestScore|Loading|In-Game|PanelRewardAds|PanelBestScore|PanelFade|WindowLevelSystem)$',p['path']):role='Existing panel/overlay; lifecycle owned by D3GUIManager or D3TitleCharacter and Animator'
        panels.append(dict(panelId=pid,name=name,scenePaths=view['asset'],prefabOrRuntimeCreator=view['asset']if not view['runtime']else 'D3ShopCharacter.GenerateItems / D3LevelSystem.Start when Clone; otherwise existing scene object',hierarchyPath=p['path'],role=role,defaultVisibility=f"Serialized activeSelf={p['activeSelf']}; observed activeInHierarchy={p['activeInHierarchy']}; native Start may override (see flow)",entryActions='',exitBackActions='',modalOrStackRules='Ad hoc SetActive + Appear/Disappear; no central navigation stack. Parent ownership controls containers.',gameplayPauseBehavior='Pause/Revival owns attribute.pause; opening Hero/Settings alone does not pause; effect timers continue'if isgame else 'Title/menu has no running gameplay; do not assume shared game modal behavior',featureIds=ids(fs),sharedInstances='Same hierarchy suffix reused in related title/game scenes; exact rows are per asset',implementationStatus='UNBUILT_OR_PREFAB_CONTENT'if unbuilt else 'IMPLEMENTED',evidence=view['_evidence']))

def nearest_panel(asset,path):
    options=[(len(k[1]),v)for k,v in panelkeys.items()if k[0]==asset and (path==k[1]or path.startswith(k[1]+'/')or path.startswith(k[1]+' ['))]
    return max(options)[1]if options else ''
sites=read(E/'CALLBACK_REGISTRATION_SITES.json');inventory=read(E/'SOURCE_INVENTORY.json');source_by_class={Path(x['path']).stem:x['path']for x in inventory}
def registrations(targets):
    out=[]
    for method in targets:
        cls=method.split('.')[0]
        path=source_by_class.get(cls)
        if path:
            short=method.split('.')[-1]
            for line,code in enumerate((ROOT/path).read_text(encoding='utf-8-sig').splitlines(),1):
                if re.search(r'\b(?:void|IEnumerator|bool|int|float|Task)\s+'+re.escape(short)+r'\s*\(',code):
                    out.append(path+':'+str(line)+' '+code.strip());break
        for site in sites:
            if Path(site['path']).stem==cls and any(k in site['code']for k in ['AddListener','RemoveAllListeners','+=','OnPointer']):out.append(site['path']+':'+str(site['line'])+' '+site['code'])
    return '; '.join(dict.fromkeys(out))
def destination(targets,persistent,view):
    result=[]
    title=next((c['properties']for c in view['configs']if c['type']=='D3TitleCharacter'),{})
    game=next((c['properties']for c in view['configs']if c['type']=='D3GameAttribute'),{})
    for target in targets:
        m=target.split('.')[-1]
        fixed={'OpenSettings':'Settings overlay; underlying Title/Pause remains','CloseSettings':'Hide Settings; underlying title remains','CloseSettingsAndSaveChangues':'Hide Settings; underlying Pause remains; save iff bool argument true','OpenHeroWindow':'Hero overlay in current title/pause context','CloseHeroWindow':'Hide Hero; underlying title/pause remains','ShopSceneOpen':'Shop visible, tab activity determined by existing SetActive calls','ShopSceneClose':'Hide Shop; Title/counters remain','OpenNoLifeWindow':'Current config: Shop visible; if rewarded enabled: NoLife reward options','OpenRewardWindow':'RewardWindow visible; title variant hides Shop/Hero/NoLife','CloseRewardWindow':'Hide RewardWindow; no independent gameplay-resume callback','OpenLevelSystemWindow':'LevelSystem selection window visible','CloseLevelSystemWindow':'Hide LevelSystem; OpenTitle refreshes data','CloseWindows':'Title.CloseLevelSystemWindow','pause':'Paused: Pause visible, distance frozen; Update reactivates HUD underneath after handler hides it','resume':'Running: HUD visible, Pause/Win/Loss/Settings hidden','restart':'Reload current game scene -> Loading -> Ready (Infinity) or AutoRun','ClickOnSaveMeButtonUsingCoin':'Revival: hide GameOver, show HUD, reset player/pools, keep distance','ActivateHoverBoard':'Same HUD; selected board active and inventory use spent','CloseWindowBestScore':'Record popup hidden -> WinGame or NoWinGame by configured goal','NewLevel':'Load next configured scene (CurrentLevel+1); UI hides on final row','BuyOrSelectItem':'Same shop; coin/stock/ownership/equipped/preview state refreshed','BuyConsumableOrNoConsumableItem':'Same shop, pending store path if ready; or owned selection','OnAudioDataUpdated':'Same panel until following close callback; cached preferences updated','OnMusicVolumeSliderUpdated':'Same Settings; live music volume updated','OnSFXVolumeSliderUpdated':'Same Settings; live SFX volume updated'}
        if m=='StartGame':result.append('Life>0: '+('LevelSystem window'if title.get('EnabledLevelSystem')else str(title.get('GameScene','configured GameScene')))+'; else OpenNoLifeWindow')
        elif m in ['exit','sumExit']:result.append('Load '+str(game.get('SceneTitleToload','configured SceneTitleToload')))
        elif m.startswith('Buy')and m.endswith('Time'):result.append('Same Hero; debit price and refresh selected-character upgrade/affordability/MAX')
        elif m in fixed:result.append(fixed[m])
        elif '<SetupLevelObject>'in m or m=='OnClick_LoadLevel':result.append('Load LevelSystenData[LevelID-1].LevelScene; CurrentLevel=LevelID-1')
        elif m.startswith('Set')and ('NormalizedPosition'in m):result.append('Same scroll panel; content viewport position changes')
    for pc in persistent:
        if pc['method']=='GotoScene':result.append('Load scene '+pc['stringArg'])
        elif pc['method']=='SetActive':result.append(pc['target']+' active='+str(pc['boolArg']))
        elif pc['method']=='set_value':result.append(pc['target']+' value='+str(pc['floatArg']))
    return '; '.join(dict.fromkeys(result))or 'No application transition observed; display/template/native scroll behavior only'
def effect(methods,fs):
    if not methods:return 'No application listener observed here; inspect display/template/source status before treating as an action'
    texts=[]
    lookup={'StartGame':'Life gate -> load game or level selection; empty life opens fallback shop/reward window','ActivateHoverBoard':'Consume HoveBoard use and enable selected board; no rocket purchase','ClickOnSaveMeButtonUsingCoin':'Consume saved Life then Revival; method name does not imply Coin','pause':'Set pause true and show Pause; Time.timeScale unchanged','resume':'Clear pause and show HUD; keep distance','restart':'Reload current scene; fresh counters','exit':'Load SceneTitleToload','sumExit':'Load SceneTitleToload','NewLevel':'Level manager loads CurrentLevel+1','BuyOrSelectItem':'Use Item.TypeItem/price/ownership; buy or select, update title and prefab preview','BuyConsumableOrNoConsumableItem':'Purchase through StoreController only if ready, or select owned item','GotoScene':'SceneManager.LoadScene string argument','OnClick_LoadLevel':'Set zero-based CurrentLevel and load configured LevelScene','CloseWindowBestScore':'Hide record popup then WinGame/NoWinGame dispatch'}
    for method in methods:
        short=method.split('.')[-1];texts.append(lookup.get(short,'Existing callback '+method+'; rules/states in '+ids(fs)))
    return '; '.join(dict.fromkeys(texts))
actions=[];actionkeys={}
for view in allviews:
    controls=list(view['controls'])
    known={(c['path'],c['type'])for c in controls}
    for ev in view['events']:
        if (ev['path'],ev['type'])not in known:controls.append(dict(**ev,labels=[],activeSelf=False,activeInHierarchy=False,interactable=False,runtime=[],context='Component UnityEvent (not a user Selectable)'))
    for c in controls:
        context=c.get('context','');persistent=c.get('persistent',[]);runtimebindings=c.get('runtime',[])
        targets=[]
        for pc in persistent:
            cls=re.search(r'\[([^\]]+)\]$',pc['target']);cls=cls.group(1)if cls else 'UnityEngine.GameObject';targets.append(cls+'.'+pc['method'])
        for rc in runtimebindings:
            for d in rc.get('delegates',[]):targets.append(d['method'])
        fs=semantic(c['path'],';'.join(targets),context);pid=nearest_panel(view['asset'],c['path']);binding='PERSISTENT'if persistent else ''
        if runtimebindings:binding+=(';'if binding else '')+'RUNTIME_OBSERVED'
        if not binding:binding='NO_BOUND_APPLICATION_EVENT_OBSERVED'
        status='BOUND'if targets else 'NO_APPLICATION_CALLBACK'
        if 'Template'in c['path']and 'Clone'not in c['path']and not targets:status='TEMPLATE_OR_DISPLAY; runtime row Start may bind'
        if any(k in c['path']for k in ['ButtonADSLife','ButtonADSHover','ButtonADSCoin','PanelRewardAds']):status='DISABLED_BY_CONFIG;SERVICE_NOT_RUN'
        if 'ShowReward'in c['path']and not targets:status='DISPLAY_BUTTON_WITHOUT_ACTION'
        labels=c.get('labels',[])
        # Read runtime row identity from nearest D3ListItemShop config in older exports.
        if view['runtime']and not context and 'Clone)'in c['path']:
            context='Older export has duplicate clone names; use ordered controls/configs in raw evidence. Final Shop export has explicit Item identity.'
        key=(view['asset'],c['path'],c['type'],context,j(persistent),j(runtimebindings))
        if key in actionkeys:
            old=actions[actionkeys[key]];old['evidence']+=';'+view['_evidence'];continue
        aid=f'ACT-{len(actions)+1:04}';actionkeys[key]=len(actions)
        reg=registrations(targets)
        conditions=f"native activeInHierarchy={c.get('activeInHierarchy',False)}; interactable={c.get('interactable',False)}; "+'; '.join(FEATURES[n-1]['prerequisites']for n in fs if 0<n<=len(FEATURES))
        actions.append(dict(actionId=aid,panelId=pid,sceneOrPrefab=view['asset'],hierarchyOrRuntimeCreator=c['path']+(' | '+context if context else ''),controlType=c['type'],visibleLabelOrIcon=' | '.join(labels)or 'Icon/display: exact native hierarchy identifies control; no text label',semanticMeaning=effect(targets,fs),eventOrInput=';'.join(dict.fromkeys(p['eventName']for p in persistent))or ';'.join(dict.fromkeys(p['eventName']for p in runtimebindings))or 'Native Selectable/scroll/pointer behavior; no application UnityEvent bound',targetClassAndMethod=';'.join(targets)or 'None observed',registrationSource=(reg+'; 'if reg else '')+'Serialized calls/config in '+view['_evidence']+'; ordered calls/arguments: '+j(persistent),persistentOrRuntimeBinding=binding,conditions=conditions,effects=effect(targets,fs),nextPanelOrState=destination(targets,persistent,view),featureIds=ids(fs),validationIds=';'.join(dict.fromkeys(t for n in fs if 0<n<=len(FEATURES)for t in FEATURES[n-1]['validationIds'].split(';')if t)),status=status,evidence=view['_evidence']+(' | Runtime row identity='+context if context else '')))

# Include polling/gesture/scene-loaded registrations that are absent from uGUI events.
for name,event,target,reg,fs in [
 ('Keyboard lanes','A/D (configured keys); InputAction.WasPressedThisFrame','D3Controller.KeyInput','Assets/3D Runner Engine/Scripts/Input/D3InputSystem.cs:127',[3]),
 ('Keyboard jump/slide','W/S (configured keys); InputAction.WasPressedThisFrame','D3Controller.KeyInput','Assets/3D Runner Engine/Scripts/Gameplay/D3Controller.cs:1133',[4,5]),
 ('Ready start','Space IsPressed / PointerPressedThisFrame','D3Controller.InitRunFirstTime','Assets/3D Runner Engine/Scripts/Gameplay/D3Controller.cs:490',[2]),
 ('Pause/resume shortcut','Gameplay/Pause WasPressedThisFrame (Escape binding in resource)','D3GUIManager.Update -> pause/resume','Assets/3D Runner Engine/Scripts/Gameplay/D3GUIManager.cs:838',[8,65]),
 ('Pointer swipe','PointerPress/PointerPosition polling; 20 px angle logic','D3Controller.DirectionAngleInput','Assets/3D Runner Engine/Scripts/Gameplay/D3Controller.cs:1179',[3,4,5,65]),
 ('Runtime EventSystem replacement','SceneManager.sceneLoaded += OnSceneLoaded','D3InputSystem.ConfigureEventSystem','Assets/3D Runner Engine/Scripts/Input/D3InputSystem.cs:45',[65]),
 ('Legacy menu-any-input','Menus/AnyInput polling','D3ControlScene.LoadScene("Shop")','Assets/3D Runner Engine/Scripts/Title/D3ControlScene.cs:9',[48]),
 ('Legacy pointer-down scene handlers','IPointerDownHandler / IPointerUpHandler','D3ActionBtn.OnPointerDown;D3ActionBtnPlay.OnPointerDown','Assets/3D Runner Engine/Scripts/Title/D3ActionBtnPlay.cs:26',[48])]:
    actions.append(dict(actionId=f'ACT-{len(actions)+1:04}',panelId='',sceneOrPrefab='Input resource / source-owned runtime registration',hierarchyOrRuntimeCreator=name,controlType='Input polling / runtime registration',visibleLabelOrIcon=name,semanticMeaning=effect([target],fs),eventOrInput=event,targetClassAndMethod=target,registrationSource=reg,persistentOrRuntimeBinding='SOURCE_RUNTIME_REGISTRATION',conditions='; '.join(FEATURES[n-1]['prerequisites']for n in fs),effects=effect([target],fs),nextPanelOrState='See FEAT rules',featureIds=ids(fs),validationIds=';'.join(FEATURES[n-1]['validationIds']for n in fs if FEATURES[n-1]['validationIds']),status='SOURCE_TRACED; legacy handlers have no scene consumer'if 48 in fs else 'SOURCE_TRACED',evidence='Evidence/CALLBACK_REGISTRATION_SITES.json; Evidence/FEATURE_SEARCH.json'))
for p in panels:
    linked=[a for a in actions if a['panelId']==p['panelId']];p['entryActions']=';'.join(a['actionId']for a in linked if not any(x in a['targetClassAndMethod'].lower()for x in ['close','exit','resume']))or 'Parent/owner callback; see feature flow';p['exitBackActions']=';'.join(a['actionId']for a in linked if any(x in a['targetClassAndMethod'].lower()for x in ['close','exit','resume']))or 'No independent close action; parent owns this container'
    name=p['name'];same=[a for a in actions if a['sceneOrPrefab']==p['scenePaths']]
    entries={'Settings':['OpenSettings'],'Shop':['ShopSceneOpen','OpenNoLifeWindow'],'Hero':['OpenHeroWindow'],'WindowNoLife':['OpenNoLifeWindow'],'RewardWindow':['OpenRewardWindow'],'Pause':['.pause'],'GameOver':['Gameover','NoWinGame'],'BestScore':['WindowBestScore'],'WinGame':['WinGame'],'TitleGUI':['OpenTitle'],'WindowLevelSystem':['OpenLevelSystemWindow'],'PanelRewardAds':['ShowRewardedUnityVideo']}
    exits={'Settings':['CloseSettings'],'Shop':['ShopSceneClose'],'Hero':['CloseHeroWindow'],'WindowNoLife':['CloseNoLifeWindow','ShopSceneOpen'],'RewardWindow':['CloseRewardWindow'],'Pause':['.resume','.restart','.exit'],'GameOver':['sumExit','ClickOnSaveMeButtonUsingCoin'],'BestScore':['CloseWindowBestScore'],'WinGame':['NewLevel','.exit'],'WindowLevelSystem':['CloseLevelSystemWindow','CloseWindows','OnClick_LoadLevel']}
    if name in entries:
        found=[a['actionId']for a in same if any(m in a['targetClassAndMethod']for m in entries[name])]
        p['entryActions']=';'.join(found)or 'Source-owned automatic/API transition: '+','.join(entries[name])+'; see FEATURE_DETAILS/flow'
        p['exitBackActions']=';'.join(a['actionId']for a in same if any(m in a['targetClassAndMethod']for m in exits.get(name,[])))or 'Owner/API or scene transition; no independent close/back control found'
    else:
        p['entryActions']='Parent panel/owner activates this layout/template; no independent screen entry. Contained controls: '+(';'.join(a['actionId']for a in linked)or 'none')
writecsv('CURRENT_UI_PANELS.csv',panels);writecsv('UI_ACTION_MAP.csv',actions)
for f in FEATURES:
    if f['implementationStatus']=='NOT_FOUND':
        f['sourceEvidence']='Evidence/FEATURE_SEARCH.json; Evidence/SOURCE_INVENTORY.json; Evidence/ASSET_INDEX.json; UI_ACTION_MAP.csv; AUDIT_COVERAGE.md'
        f['configurationSource']='No authoritative first-party source/data/current-control owner found in documented audit scope'
    f['currentPanelIds']=';'.join(p['panelId']for p in panels if f['featureId']in p['featureIds'].split(';'))or 'None found / passive source behavior'
    f['currentActionIds']=';'.join(a['actionId']for a in actions if f['featureId']in a['featureIds'].split(';'))or 'None found / passive source behavior'
writecsv('FEATURE_REGISTER.csv',FEATURES)

detail=['# Feature details','',f'Audited starting SHA: `{BASE}`. These traces describe current code and configured assets, including known defects. They are not UI implementation approval. Source links pin that revision; native/config evidence includes preserved local material edits. Configured defaults are public game data; private progress is omitted.','',
 'Implementation, reachability and verification are independent columns. EDITOR_VERIFIED means the specifically listed representative checks ran, not that every branch/device/service passed. PASS in a diagnostic can establish an existing defect. See VALIDATION_RESULTS.md for fixtures, initial failed attempts, and exact limits.','',
 'All control identities and persistent call order/arguments remain in UI_ACTION_MAP.csv and its linked native JSON. Runtime listener delegates are inspected, not inferred solely from AddListener source. For backend service paths suppressed before Start, listener source/config is labelled and not passed as a service test.','']
for f in FEATURES:
    detail += [f"## {f['featureId']} — {f['name']}",'',f"**Purpose/status:** {f['playerPurpose']}. {f['implementationStatus']} / {f['reachabilityStatus']} / {f['verificationStatus']}.",'',f"**Entry and gates:** {f['entryPoint']}. {f['prerequisites']}.",'',f"**Authoritative ownership:** {f['ownerClassAndFields']}. {source_link(f['sourceEvidence'])}. Exact serialized asset/component/property paths and references: [configuration catalog](CONFIGURATION_CATALOG.csv); row prices/ownership [shop catalog](SHOP_CATALOG.csv); character caps/prices [roster](ROSTER_AND_UPGRADES.csv); active pool references [pickups](PICKUP_CATALOG.csv).",'',f"**Rules, transitions and outcomes:** {f['rulesAndLimits']}",'',f"**Persistence and economy:** {f['persistenceEvidence']}. Key types/defaults/flush ownership are in [economy and saves](ECONOMY_AND_SAVES.md).",'',f"**Current UI/control ownership:** Panels `{f['currentPanelIds']}`; actions `{f['currentActionIds']}`. These are exact CSV rows, including inactive/template controls and runtime variants; availability must be read with status, not inferred from panel existence.",'',f"**New UI requirement:** {f['newUiRequirement']}",'',f"**Verification/limits:** {f['validationIds']or 'Source/config search only; no runtime test claimed'}. {f['limitations']}",'']
(DOC/'FEATURE_DETAILS.md').write_text('\n'.join(detail),encoding='utf-8')

ui=['# UI feature requirements — functional scope only','',f'Based on audited `{BASE}` and the preserved local checkout on 2026-12-14 (Asia/Karachi). No layout, artwork, screens or gameplay were implemented. Existing portrait behavior and approximately 90 px reserved top area must be retained during later design; this report does not repurpose that area. Native screenshots are current Editor evidence, not approved new UI concepts.','',
 'The actual front door is Menu -> one of three titles -> five game routes. Loading, Ready, pause, Hero, settings, results and record/reward windows currently live in those scenes. Do not assume a proposed three-scene UI architecture exists.','',
 '| Existing feature IDs | UI context/panel | Data displayed and owner | Action/callback | Required states | Availability/gates | Backend readiness | Open decision |','| --- | --- | --- | --- | --- | --- | --- | --- |']
for f in FEATURES:
    vals=[f['featureId']+' '+f['name'],f['entryPoint'],f['ownerClassAndFields'],f['newUiRequirement'],f['rulesAndLimits'],f['prerequisites'],f['implementationStatus']+' / '+f['reachabilityStatus']+' / '+f['verificationStatus'],f['limitations']]
    ui.append('| '+' | '.join(v.replace('|','/').replace('\n',' ')for v in vals)+' |')
ui += ['', '## Cross-screen contracts','',
 '- Every action must identify its exact authority, required state, failure/unavailable response and destination. The action map retains current UnityEvent call order and runtime binding evidence. A panel or icon is not backend proof.',
 '- Distinguish run health, saved Life, board-use inventory, board cosmetic ownership, selected/equipped index, banked Coin and unbanked run coin. The heart/rocket/gift imagery is semantically misleading unless paired with actual owners.',
 '- Preserve Ready/Running/Paused/special-transition/dead/record/result boundaries. Current modal ownership is ad hoc SetActive, not a navigation stack; Hero/Settings opening alone does not guarantee pause. Back/cancel behavior needs explicit per-context acceptance criteria.',
 '- Owned/unowned/equipped, affordable/insufficient, maxed, loading, disabled-by-config, service unavailable/showing/completed/skipped/failed/deferred/restoring must not collapse into one generic BUY button. No verified service completion is asserted here.',
 '- Existing preview and HUD owners should remain the data source. Changes to animation/physics/camera, scoring, economy, service SDKs or save semantics require their own authorization; the audit reports defects without approving fixes.','',
 '## Missing backends and proposals (not existing scope)','',
 'Daily/streak gifts, gems, missions/battle pass, achievements/leaderboards, accounts/cloud progress, language/accessibility/vibration settings, player tutorial/help, share/rate/more-games/credits actions and app-quit confirmation have no first-party player backend/control found. Do not populate concept screens with invented rewards, balances, timers, unlocks or purchases. Separate design requests and backend approval would be needed.',
 'A coin-store plus, regenerated energy hearts, a standalone rocket inventory, a runtime snow-theme selector, a restore-purchases button and a universal back stack must not be presented as shipped functionality. RestorePurchases and Editor snow tools exist, but are respectively unwired/service-dependent and Editor-only.','']
(DOC/'UI_FEATURE_REQUIREMENTS.md').write_text('\n'.join(ui),encoding='utf-8')

counts={key:dict(collections.Counter(f[key]for f in FEATURES))for key in ['implementationStatus','reachabilityStatus','verificationStatus']}
(E/'REPORT_COUNTS.json').write_text(json.dumps(dict(features=len(FEATURES),panels=len(panels),actions=len(actions),configProperties=len(cfg),shopCatalogRows=len(catalog),rosterAssets=len(roster),pickupAssets=len(pickups),counts=counts),indent=2),encoding='utf-8')
print(j(dict(features=len(FEATURES),panels=len(panels),actions=len(actions),catalogRows=len(catalog),counts=counts)))
