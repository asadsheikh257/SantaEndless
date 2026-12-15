from pathlib import Path
root=Path(__file__).resolve().parents[4];doc=root/'docs/SantaUI/CorrectionPass_256a3e9a'
text=(root/'docs/SantaUI/Tools/Harness.cs').read_text()
text=text.replace('public const string Doc="docs/SantaUI"','public const string Doc="docs/SantaUI/CorrectionPass_256a3e9a"').replace('SantaUI "+width','SantaCorrection "+width').replace('FindFirstObjectByType','FindAnyObjectByType').replace('public static string Shot(', 'public static string RawNativeShot(')
(doc/'Tools/Harness.cs').write_text(text,encoding='utf-8')
