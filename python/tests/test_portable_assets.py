from pathlib import Path
from xml.etree import ElementTree as ET
ROOT = Path(__file__).resolve().parents[2]
D = ROOT / "csharp/GomokuVision.Desktop"

def test_portable_resources_are_conditional_and_named():
    project = ET.parse(D / "GomokuVision.Desktop.csproj").getroot()
    resources = project.findall(".//EmbeddedResource")
    names = {r.attrib["LogicalName"] for r in resources}
    assert "Portable/demo/full_game/full_game_961.mp4" in names
    assert "Portable/results/full_game_demo/moves.csv" in names
    assert "Portable/LICENSE" in names

def test_portable_uses_embedded_root_and_disables_external_tools():
    source = (D / "MainWindow.xaml.cs").read_text("utf-8")
    assert "if (PortableAssets.Active) return PortableAssets.Root;" in source
    assert "EngineBox.IsEnabled = false" in source
    assert "QuickGateButton.IsEnabled=!PortableAssets.Active" in source
    asset = (D / "PortableAssets.cs").read_text("utf-8")
    assert "FileMode.CreateNew" in asset
    assert "target.StartsWith(prefix" in asset
