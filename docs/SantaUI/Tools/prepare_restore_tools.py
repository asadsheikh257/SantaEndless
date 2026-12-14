from pathlib import Path
root=Path(__file__).resolve().parents[3]
prior='D:/Projects/SheruKiAseiTesi/Temp/FeatureAuditPrivate_20261214'
fresh='D:/Projects/SantaEndless_Backups/BeforeSantaUI_20261214_104928Z'
for name in ['RestoreExtraState.cs']:
    text=(root/'docs/FeatureAudit/Tools'/name).read_text(encoding='utf-8-sig').replace(prior,fresh).replace('docs/FeatureAudit','docs/SantaUI').replace('audit fixture','UI fixture')
    text=text.replace('bool deleted=!AssetDatabase.IsValidFolder','if(!Path.GetFullPath("Assets/Resources/GDKEditionAutoGen").StartsWith(Path.GetFullPath(Application.dataPath)+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new Exception("SDK cleanup path outside Assets");\nbool deleted=!AssetDatabase.IsValidFolder')
    (root/'docs/SantaUI/Tools'/name).write_text(text,encoding='utf-8')
