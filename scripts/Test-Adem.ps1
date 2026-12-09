$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
$vsWhere = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
$msBuild = & $vsWhere -latest -products '*' -requires Microsoft.Component.MSBuild -find 'MSBuild\Current\Bin\MSBuild.exe' | Select-Object -First 1
if (-not $msBuild) { throw 'MSBuild est introuvable.' }
& $msBuild (Join-Path $projectRoot 'tests/CoursesHippiques.Recette/CoursesHippiques.Recette.csproj') /t:Build /m:1 /p:UseSharedCompilation=false /nodeReuse:false /nologo /verbosity:minimal
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
& (Join-Path $projectRoot 'tests/CoursesHippiques.Recette/bin/Debug/CoursesHippiques.Recette.exe') (Join-Path $projectRoot 'work/recette-adem')
exit $LASTEXITCODE
