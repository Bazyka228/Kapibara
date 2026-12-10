from pathlib import Path
import subprocess
root=Path(__file__).resolve().parents[2]
folder=Path(__file__).resolve().parent
rsp=next((root/'Library/Bee/artifacts').glob('*/Assembly-CSharp.rsp'))
lines=rsp.read_text().splitlines()
lines=[x for x in lines if not x.startswith(('-out:', '-refout:'))]
lines.append('-out:"'+str(folder/'Assembly-CSharp.validation.dll')+'"')
existing={x.strip('"') for x in lines}
for source in (root/'Assets').rglob('*.cs'):
    rel=str(source.relative_to(root))
    if '/Editor/' not in rel and not any(p.name.endswith('.asmdef') for parent in [source.parent,*source.parents] if parent!=root and root in parent.parents for p in parent.glob('*.asmdef')) and rel not in existing:
        if rel.startswith(('Assets/Capybara67/','Assets/PluginYourGames/')):
            lines.append('"'+rel+'"')
for module in (root/'Assets/PluginYourGames/Modules').iterdir():
    if module.is_dir(): lines.append('-define:'+module.name+'_yg')
output=folder/'compile.rsp'
output.write_text('\n'.join(lines))
sdk=Path('/Applications/Unity/Hub/Editor/6000.6.5f1/Unity.app/Contents/Resources/Scripting/DotNetSdk')
result=subprocess.run([str(sdk/'dotnet'),str(sdk/'sdk/8.0.318/Roslyn/bincore/csc.dll'),'@'+str(output)],cwd=root,capture_output=True,text=True)
(folder/'compile.log').write_text(result.stdout+result.stderr)
print(result.stdout+result.stderr)
raise SystemExit(result.returncode)
