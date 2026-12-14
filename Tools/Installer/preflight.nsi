# -*- coding: utf-8 -*-
Unicode true
!include "MUI2.nsh"
!include "LogicLib.nsh"
!include "FileFunc.nsh"
!include "x64.nsh"
Name "Crónicas de Aethernia · Alfa 0.4.4"
OutFile "C:\Users\Mathy\Desktop\PROYECTO GAME\Tools\Installer\preflight.exe"
InstallDir "$LOCALAPPDATA\Programs\Aethernia"
RequestExecutionLevel user
SetCompressor /SOLID zlib
CRCCheck force
AllowSkipFiles off
SetDatablockOptimize on
ShowInstDetails show
ShowUninstDetails show
BrandingText "Crónicas de Aethernia · Alfa 0.4.4"
VIProductVersion "0.4.4.0"
VIAddVersionKey /LANG=3082 "ProductName" "Crónicas de Aethernia"
VIAddVersionKey /LANG=3082 "FileDescription" "Instalador de Aethernia Alfa 0.4.4 para Windows de 64 bits"
VIAddVersionKey /LANG=3082 "FileVersion" "0.4.4.0"
VIAddVersionKey /LANG=3082 "ProductVersion" "0.4.4"
VIAddVersionKey /LANG=3082 "LegalCopyright" "Crónicas de Aethernia"
Var QaMode
Var RegistryKey
Var ShortcutGroup
Var Params
!define MUI_ABORTWARNING
!define MUI_WELCOMEPAGE_TITLE "Instalar Crónicas de Aethernia"
!define MUI_WELCOMEPAGE_TEXT "Alfa 0.4.4 para Windows de 64 bits.$\r$\n$\r$\nSe instalarán el juego y un desinstalador para este usuario. No necesitas instalar Unity.$\r$\n$\r$\nEspacio instalado aproximado: 1,56 GB. Tus partidas se conservan al desinstalar."
!insertmacro MUI_PAGE_WELCOME
!insertmacro MUI_PAGE_COMPONENTS
!insertmacro MUI_PAGE_DIRECTORY
!insertmacro MUI_PAGE_INSTFILES
!define MUI_FINISHPAGE_RUN "$INSTDIR\Aethernia.exe"
!define MUI_FINISHPAGE_RUN_NOTCHECKED
!define MUI_FINISHPAGE_RUN_TEXT "Abrir Aethernia"
!insertmacro MUI_PAGE_FINISH
!insertmacro MUI_UNPAGE_CONFIRM
!insertmacro MUI_UNPAGE_INSTFILES
!insertmacro MUI_LANGUAGE "Spanish"

Function .onInit
  SetShellVarContext current
  ${IfNot} ${RunningX64}
    MessageBox MB_ICONSTOP|MB_OK "Esta versión necesita Windows de 64 bits." /SD IDOK
    SetErrorLevel 2
    Quit
  ${EndIf}
  StrCpy $QaMode "0"
  ${GetParameters} $Params
  ClearErrors
  ${GetOptions} $Params "/QA" $0
  ${IfNot} ${Errors}
    StrCpy $QaMode "1"
  ${EndIf}
  ${If} $QaMode == "1"
    StrCpy $RegistryKey "Software\Microsoft\Windows\CurrentVersion\Uninstall\AetherniaAlpha044_QA"
    StrCpy $ShortcutGroup "Aethernia Alfa QA 044"
  ${Else}
    StrCpy $RegistryKey "Software\Microsoft\Windows\CurrentVersion\Uninstall\AetherniaAlpha"
    StrCpy $ShortcutGroup "Crónicas de Aethernia Alfa"
  ${EndIf}
FunctionEnd

Function CheckDirectory
  System::Call 'kernel32::GetFullPathNameW(w "$INSTDIR", i ${NSIS_MAX_STRLEN}, w .r0, p 0) i .r1'
  ${If} $1 == 0
    Goto unsafe
  ${EndIf}
  ${If} $1 >= ${NSIS_MAX_STRLEN}
    Goto unsafe
  ${EndIf}
  StrCpy $INSTDIR $0
  ${GetRoot} "$INSTDIR" $0
  ${If} $INSTDIR == $0
    Goto unsafe
  ${ElseIf} $INSTDIR == "$0\"
    Goto unsafe
  ${EndIf}
  IfFileExists "$INSTDIR\*" 0 safe
  ReadINIStr $0 "$INSTDIR\.aethernia-install.ini" "Install" "ProductId"
  ${If} $0 == "aethernia-alpha-15c21a7c"
    Return
  ${EndIf}
  ; Existing empty directories are fine. Existing unrelated files are never replaced.
  FindFirst $1 $2 "$INSTDIR\*"
  loop:
    StrCmp $2 "" done
    StrCmp $2 "." next
    StrCmp $2 ".." next
    FindClose $1
    Goto unsafe
  next:
    FindNext $1 $2
    Goto loop
  done:
    FindClose $1
  safe:
    Return
  unsafe:
    MessageBox MB_ICONSTOP|MB_OK "Elige una carpeta vacía o una instalación anterior de Aethernia. No se sobrescribirán archivos ajenos." /SD IDOK
    SetErrorLevel 2
    Quit
FunctionEnd

Section "Juego y desinstalador (obligatorio)" Main
  SectionIn RO
  Call CheckDirectory
  SetOutPath "$INSTDIR"
  File "C:\Users\Mathy\Desktop\PROYECTO GAME\PARA_COMPARTIR\Aethernia_0.4.4_Windows\Aethernia.exe"
  File "C:\Users\Mathy\Desktop\PROYECTO GAME\PARA_COMPARTIR\Aethernia_0.4.4_Windows\COMO_JUGAR.txt"
  SetOutPath "$INSTDIR"
  WriteINIStr "$INSTDIR\.aethernia-install.ini" "Install" "ProductId" "aethernia-alpha-15c21a7c"
  WriteINIStr "$INSTDIR\.aethernia-install.ini" "Install" "QaMode" "$QaMode"
  WriteINIStr "$INSTDIR\.aethernia-install.ini" "Install" "Version" "0.4.4"
  WriteUninstaller "$INSTDIR\Desinstalar_Aethernia.exe"
  CreateDirectory "$SMPROGRAMS\$ShortcutGroup"
  CreateShortcut "$SMPROGRAMS\$ShortcutGroup\Aethernia.lnk" "$INSTDIR\Aethernia.exe" "" "$INSTDIR\Aethernia.exe"
  CreateShortcut "$SMPROGRAMS\$ShortcutGroup\Desinstalar.lnk" "$INSTDIR\Desinstalar_Aethernia.exe"
  WriteRegStr HKCU "$RegistryKey" "DisplayName" "Crónicas de Aethernia · Alfa 0.4.4"
  WriteRegStr HKCU "$RegistryKey" "DisplayVersion" "0.4.4"
  WriteRegStr HKCU "$RegistryKey" "InstallLocation" "$INSTDIR"
  WriteRegStr HKCU "$RegistryKey" "DisplayIcon" "$INSTDIR\Aethernia.exe"
  WriteRegStr HKCU "$RegistryKey" "UninstallString" '$\"$INSTDIR\Desinstalar_Aethernia.exe$\"'
  WriteRegStr HKCU "$RegistryKey" "QuietUninstallString" '$\"$INSTDIR\Desinstalar_Aethernia.exe$\" /S'
  WriteRegDWORD HKCU "$RegistryKey" "EstimatedSize" 1524342
  WriteRegDWORD HKCU "$RegistryKey" "NoModify" 1
  WriteRegDWORD HKCU "$RegistryKey" "NoRepair" 1
SectionEnd

Section /o "Acceso directo en el escritorio" DesktopShortcut
  ${If} $QaMode != "1"
    CreateShortcut "$DESKTOP\Aethernia Alfa.lnk" "$INSTDIR\Aethernia.exe" "" "$INSTDIR\Aethernia.exe"
    WriteINIStr "$INSTDIR\.aethernia-install.ini" "Install" "Desktop" "1"
  ${EndIf}
SectionEnd

Function un.onInit
  SetShellVarContext current
  ReadINIStr $0 "$INSTDIR\.aethernia-install.ini" "Install" "ProductId"
  ${If} $0 != "aethernia-alpha-15c21a7c"
    MessageBox MB_ICONSTOP|MB_OK "No se encontró una instalación de Aethernia válida en esta carpeta." /SD IDOK
    SetErrorLevel 2
    Quit
  ${EndIf}
  ReadINIStr $QaMode "$INSTDIR\.aethernia-install.ini" "Install" "QaMode"
  ${If} $QaMode == "1"
    StrCpy $RegistryKey "Software\Microsoft\Windows\CurrentVersion\Uninstall\AetherniaAlpha044_QA"
    StrCpy $ShortcutGroup "Aethernia Alfa QA 044"
  ${Else}
    StrCpy $RegistryKey "Software\Microsoft\Windows\CurrentVersion\Uninstall\AetherniaAlpha"
    StrCpy $ShortcutGroup "Crónicas de Aethernia Alfa"
  ${EndIf}
FunctionEnd

Section "Uninstall"
  Delete "$INSTDIR\Aethernia.exe"
  Delete "$INSTDIR\Aethernia_Data\app.info"
  Delete "$INSTDIR\Aethernia_Data\boot.config"
  Delete "$INSTDIR\Aethernia_Data\globalgamemanagers"
  Delete "$INSTDIR\Aethernia_Data\globalgamemanagers.assets"
  Delete "$INSTDIR\Aethernia_Data\globalgamemanagers.assets.resS"
  Delete "$INSTDIR\Aethernia_Data\level0"
  Delete "$INSTDIR\Aethernia_Data\level0.resS"
  Delete "$INSTDIR\Aethernia_Data\level1"
  Delete "$INSTDIR\Aethernia_Data\level2"
  Delete "$INSTDIR\Aethernia_Data\level2.resS"
  Delete "$INSTDIR\Aethernia_Data\level3"
  Delete "$INSTDIR\Aethernia_Data\level3.resS"
  Delete "$INSTDIR\Aethernia_Data\level4"
  Delete "$INSTDIR\Aethernia_Data\level5"
  Delete "$INSTDIR\Aethernia_Data\level5.resS"
  Delete "$INSTDIR\Aethernia_Data\level6"
  Delete "$INSTDIR\Aethernia_Data\Managed\Aethernia.Hd2dPreview.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Aethernia.Runtime.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Mono.Security.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\mscorlib.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\netstandard.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Newtonsoft.Json.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\System.Buffers.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\System.Collections.Immutable.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\System.ComponentModel.Composition.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\System.Configuration.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\System.Core.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\System.Data.DataSetExtensions.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\System.Data.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\System.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\System.Drawing.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\System.EnterpriseServices.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\System.IO.Compression.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\System.IO.Compression.FileSystem.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\System.Memory.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\System.Net.Http.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\System.Numerics.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\System.Reflection.Metadata.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\System.Runtime.CompilerServices.Unsafe.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\System.Runtime.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\System.Runtime.Serialization.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\System.Security.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\System.ServiceModel.Internals.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\System.Transactions.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\System.Xml.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\System.Xml.Linq.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Unity.AI.Navigation.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Unity.Burst.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Unity.Burst.Unsafe.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Unity.Collections.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Unity.Collections.LowLevel.ILSupport.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Unity.InputSystem.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Unity.InputSystem.ForUI.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Unity.InternalAPIEngineBridge.004.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Unity.InternalAPIEngineBridge.RenderPipelines.Core.Runtime.Shared.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Unity.Mathematics.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Unity.Multiplayer.Center.Common.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Unity.PathTracing.Runtime.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Unity.Pipeline.Attributes.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Unity.RenderPipeline.Universal.ShaderLibrary.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Unity.RenderPipelines.Core.Runtime.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Unity.RenderPipelines.Core.Runtime.Shared.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Unity.RenderPipelines.Core.ShaderLibrary.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Unity.RenderPipelines.GPUDriven.Runtime.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Unity.RenderPipelines.ShaderGraph.ShaderGraphLibrary.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Unity.RenderPipelines.Universal.2D.Runtime.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Unity.RenderPipelines.Universal.Config.Runtime.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Unity.RenderPipelines.Universal.Runtime.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Unity.RenderPipelines.Universal.Shaders.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Unity.Scripting.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Unity.SurfaceCache.Runtime.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Unity.TextMeshPro.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Unity.Timeline.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Unity.UnifiedRayTracing.Runtime.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Unity.VisualScripting.Antlr3.Runtime.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Unity.VisualScripting.Core.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Unity.VisualScripting.DocCodeExamples.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Unity.VisualScripting.Flow.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\Unity.VisualScripting.State.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.AccessibilityModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.AdaptivePerformanceModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.AIModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.AMDModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.AndroidJNIModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.AnimationModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.ARModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.AssetBundleModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.AudioModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.ClothModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.ClusterInputModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.ClusterRendererModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.ContentLoadModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.CoreModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.CrashReportingModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.DirectorModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.DSPGraphModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.GameCenterModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.GIModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.GraphicsStateCollectionSerializerModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.GridModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.HierarchyCoreModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.HierarchyModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.HotReloadModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.IdentifiersModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.ImageConversionModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.IMGUIModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.InputForUIModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.InputLegacyModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.InputModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.InsightsModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.JSONSerializeModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.LocalizationModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.MarshallingModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.MathematicsModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.MultiplayerModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.NVIDIAModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.ParticleSystemModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.PerformanceReportingModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.Physics2DModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.PhysicsBackendPhysXModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.PhysicsCore2DModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.PhysicsModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.PropertiesModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.RenderAs2DModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.RuntimeInitializeOnLoadManagerInitializerModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.ScreenCaptureModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.ScriptingModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.ShaderVariantAnalyticsModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.SharedInternalsModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.SpriteMaskModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.SpriteShapeModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.StreamingModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.SubstanceModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.SubsystemsModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.TerrainModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.TerrainPhysicsModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.TextCoreFontEngineModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.TextCoreTextEngineModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.TextRenderingModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.TilemapModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.TLSModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.U2DRuntimeModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.UI.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.UIElementsModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.UIModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.UmbraModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.UnityAnalyticsCommonModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.UnityAnalyticsModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.UnityConnectModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.UnityConsentModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.UnityCurlModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.UnityWebRequestAssetBundleModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.UnityWebRequestAudioModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.UnityWebRequestModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.UnityWebRequestTextureModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.UnityWebRequestWWWModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.VectorGraphicsModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.VehiclesModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.VFXModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.VideoModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.VirtualTexturingModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.WindModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Managed\UnityEngine.XRModule.dll"
  Delete "$INSTDIR\Aethernia_Data\Plugins\x86_64\lib_burst_generated.dll"
  Delete "$INSTDIR\Aethernia_Data\Plugins\x86_64\libonigwrap.dll"
  Delete "$INSTDIR\Aethernia_Data\Resources\unity default resources"
  Delete "$INSTDIR\Aethernia_Data\Resources\unity_builtin_extra"
  Delete "$INSTDIR\Aethernia_Data\resources.assets"
  Delete "$INSTDIR\Aethernia_Data\resources.assets.resS"
  Delete "$INSTDIR\Aethernia_Data\RuntimeInitializeOnLoads.json"
  Delete "$INSTDIR\Aethernia_Data\ScriptingAssemblies.json"
  Delete "$INSTDIR\Aethernia_Data\sharedassets0.assets"
  Delete "$INSTDIR\Aethernia_Data\sharedassets0.assets.resS"
  Delete "$INSTDIR\Aethernia_Data\sharedassets0.resource"
  Delete "$INSTDIR\Aethernia_Data\sharedassets1.assets"
  Delete "$INSTDIR\Aethernia_Data\sharedassets2.assets"
  Delete "$INSTDIR\Aethernia_Data\sharedassets2.assets.resS"
  Delete "$INSTDIR\Aethernia_Data\sharedassets3.assets"
  Delete "$INSTDIR\Aethernia_Data\sharedassets4.assets"
  Delete "$INSTDIR\Aethernia_Data\sharedassets4.assets.resS"
  Delete "$INSTDIR\Aethernia_Data\sharedassets5.assets"
  Delete "$INSTDIR\Aethernia_Data\sharedassets6.assets"
  Delete "$INSTDIR\Aethernia_Data\sharedassets6.assets.resS"
  Delete "$INSTDIR\COMO_JUGAR.txt"
  Delete "$INSTDIR\D3D12\D3D12Core.dll"
  Delete "$INSTDIR\dstorage.dll"
  Delete "$INSTDIR\dstoragecore.dll"
  Delete "$INSTDIR\LEEME-V11.2-R3.txt"
  Delete "$INSTDIR\MonoBleedingEdge\EmbedRuntime\mono-2.0-bdwgc.dll"
  Delete "$INSTDIR\MonoBleedingEdge\EmbedRuntime\MonoPosixHelper.dll"
  Delete "$INSTDIR\MonoBleedingEdge\etc\mono\2.0\Browsers\Compat.browser"
  Delete "$INSTDIR\MonoBleedingEdge\etc\mono\2.0\DefaultWsdlHelpGenerator.aspx"
  Delete "$INSTDIR\MonoBleedingEdge\etc\mono\2.0\machine.config"
  Delete "$INSTDIR\MonoBleedingEdge\etc\mono\2.0\settings.map"
  Delete "$INSTDIR\MonoBleedingEdge\etc\mono\2.0\web.config"
  Delete "$INSTDIR\MonoBleedingEdge\etc\mono\4.0\Browsers\Compat.browser"
  Delete "$INSTDIR\MonoBleedingEdge\etc\mono\4.0\DefaultWsdlHelpGenerator.aspx"
  Delete "$INSTDIR\MonoBleedingEdge\etc\mono\4.0\machine.config"
  Delete "$INSTDIR\MonoBleedingEdge\etc\mono\4.0\settings.map"
  Delete "$INSTDIR\MonoBleedingEdge\etc\mono\4.0\web.config"
  Delete "$INSTDIR\MonoBleedingEdge\etc\mono\4.5\Browsers\Compat.browser"
  Delete "$INSTDIR\MonoBleedingEdge\etc\mono\4.5\DefaultWsdlHelpGenerator.aspx"
  Delete "$INSTDIR\MonoBleedingEdge\etc\mono\4.5\machine.config"
  Delete "$INSTDIR\MonoBleedingEdge\etc\mono\4.5\settings.map"
  Delete "$INSTDIR\MonoBleedingEdge\etc\mono\4.5\web.config"
  Delete "$INSTDIR\MonoBleedingEdge\etc\mono\browscap.ini"
  Delete "$INSTDIR\MonoBleedingEdge\etc\mono\config"
  Delete "$INSTDIR\MonoBleedingEdge\etc\mono\mconfig\config.xml"
  Delete "$INSTDIR\UnityCrashHandler64.exe"
  Delete "$INSTDIR\UnityPlayer.dll"
  RMDir "$INSTDIR\MonoBleedingEdge\etc\mono\4.5\Browsers"
  RMDir "$INSTDIR\MonoBleedingEdge\etc\mono\4.0\Browsers"
  RMDir "$INSTDIR\MonoBleedingEdge\etc\mono\2.0\Browsers"
  RMDir "$INSTDIR\MonoBleedingEdge\etc\mono\mconfig"
  RMDir "$INSTDIR\MonoBleedingEdge\etc\mono\4.5"
  RMDir "$INSTDIR\MonoBleedingEdge\etc\mono\4.0"
  RMDir "$INSTDIR\MonoBleedingEdge\etc\mono\2.0"
  RMDir "$INSTDIR\MonoBleedingEdge\etc\mono"
  RMDir "$INSTDIR\Aethernia_Data\Plugins\x86_64"
  RMDir "$INSTDIR\MonoBleedingEdge\EmbedRuntime"
  RMDir "$INSTDIR\Aethernia_Data\Resources"
  RMDir "$INSTDIR\Aethernia_Data\Managed"
  RMDir "$INSTDIR\D3D12"
  RMDir "$INSTDIR\Aethernia_Data"
  ReadINIStr $0 "$INSTDIR\.aethernia-install.ini" "Install" "Desktop"
  ${If} $0 == "1"
    Delete "$DESKTOP\Aethernia Alfa.lnk"
  ${EndIf}
  Delete "$SMPROGRAMS\$ShortcutGroup\Aethernia.lnk"
  Delete "$SMPROGRAMS\$ShortcutGroup\Desinstalar.lnk"
  RMDir "$SMPROGRAMS\$ShortcutGroup"
  ReadRegStr $0 HKCU "$RegistryKey" "InstallLocation"
  ${If} $0 == $INSTDIR
    DeleteRegKey HKCU "$RegistryKey"
  ${EndIf}
  Delete "$INSTDIR\.aethernia-install.ini"
  Delete "$INSTDIR\Desinstalar_Aethernia.exe"
  ; No recursive delete; custom files and LocalLow save games survive.
  SetOutPath "$TEMP"
  RMDir "$INSTDIR"
SectionEnd
