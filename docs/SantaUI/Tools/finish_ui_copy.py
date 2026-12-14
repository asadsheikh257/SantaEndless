from pathlib import Path
root=Path(__file__).resolve().parents[3]
def update(path,replacements):
    p=root/path;s=p.read_text(encoding='utf-8-sig')
    for old,new in replacements:
        assert old in s,(path,old)
        s=s.replace(old,new)
    p.write_text(s,encoding='utf-8')
update('Assets/SantaUI/Runtime/SantaMainUI.cs',[
 ('public D3TitleCharacter title;','public D3TitleCharacter title;\n        public int[] levelMinimum, levelMaximum;'),
 ('levelLabels[i].text="LEVEL "+(i+1)+(data.LevelLocked?"  –  LOCKED":"  –  "+data.LevelRating+" / 3 STARS");','levelLabels[i].text="LEVEL "+(i+1)+(data.LevelLocked?"  –  LOCKED":"  –  "+data.LevelRating+" / 3 STARS")+"\\nGOAL  "+levelMinimum[i]+"–"+(levelMaximum[i]-1)+" m";'),
 ('if(item.ProductType!=D3ItemShop.D3ProductType.VirtualMoney && item.Unlocked==0)','bool cosmetic=item.TypeItem==D3ItemShop.TypeItemShop.Character||item.TypeItem==D3ItemShop.TypeItemShop.HoverBoard;\n            if(item.ProductType!=D3ItemShop.D3ProductType.VirtualMoney && !(cosmetic&&item.Unlocked==1))'),
 ('This item needs an existing ready store connection. No payment or unlock was made.','The store is unavailable right now. Please try again later.')
])
update('Assets/SantaUI/Runtime/SantaCatalogRow.cs',[
 ('bool owned=PlayerPrefs.GetInt(item.Name+item.ID)==1;','bool owned=(item.TypeItem==D3ItemShop.TypeItemShop.Character||item.TypeItem==D3ItemShop.TypeItemShop.HoverBoard)&&PlayerPrefs.GetInt(item.Name+item.ID)==1;')
])
update('Assets/SantaUI/Runtime/SantaFlow.cs',[
 ('The requested route is unavailable. Your current screen is unchanged.','This mode is unavailable. Please choose another mode.'),
 ('The destination could not become ready. Your current screen was retained.','We could not open that screen. Please try again.')
])
update('docs/SantaUI/Tools/AuthorUI.cs',[
 ('ui.title=Copy(sr.GetComponentInChildren<D3TitleCharacter>(true),"TitleData");ui.title.santaUI=ui;','ui.title=Copy(sr.GetComponentInChildren<D3TitleCharacter>(true),"TitleData");ui.title.santaUI=ui;var targetRows=JArray.Parse(File.ReadAllText("docs/SantaUI/Evidence/SOURCE_ROUTE_SETTINGS.json")).Skip(2).ToArray();ui.levelMinimum=targetRows.Select(t=>(int)t["MinScoreToWin"]).ToArray();ui.levelMaximum=targetRows.Select(t=>(int)t["MaxScoreToWin"]).ToArray();'),
 ('var indices=id=="ShopPanel"?new[]{1,2,0}:id=="GetLivesPanel"?new[]{2,0}:new[]{1};','int cashLife=ui.shop.ListItemShop.FindIndex(item=>item.TypeItem==D3ItemShop.TypeItemShop.Life&&item.ProductType==D3ItemShop.D3ProductType.RealMoneyConsumable);var indices=(id=="ShopPanel"?new[]{1,2,0}:id=="GetLivesPanel"?new[]{2,0}:new[]{1}).Concat(id!="GetBoardUsesPanel"&&cashLife>=0?new[]{cashLife}:new int[0]).ToArray();'),
 ('Existing kit offers – no ad service required','Get ready for your next run'),
 ('Grow your existing character bonuses','Make your next run even better'),
 ('TAP OR SPACE TO RUN','TAP TO RUN'),
 ('Selecting a mode returns Home – Play starts it','Choose your next run')
])
print('Final UI copy, source target ranges, and the existing paid-Life row prepared without adding a store service.')
