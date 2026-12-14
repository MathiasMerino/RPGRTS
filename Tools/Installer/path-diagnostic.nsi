# -*- coding: utf-8 -*-
Unicode true
!include "LogicLib.nsh"
!include "FileFunc.nsh"
!include "x64.nsh"
OutFile "C:\Users\Mathy\Desktop\PROYECTO GAME\Tools\Installer\path-diagnostic.exe"
RequestExecutionLevel user
InstallDir "$LOCALAPPDATA\Programs\Aethernia"
SilentInstall silent
Section
 FileOpen $9 "$EXEDIR\path-diagnostic.txt" w
 FileWrite $9 "INSTDIR=$INSTDIR$\r$\n"
 ${If} ${RunningX64}
  FileWrite $9 "RunningX64=true$\r$\n"
 ${Else}
  FileWrite $9 "RunningX64=false$\r$\n"
 ${EndIf}
 GetFullPathName $INSTDIR $INSTDIR
 ${GetRoot} "$INSTDIR" $0
 FileWrite $9 "NORMAL=$INSTDIR ROOT=$0$\r$\n"
 IfFileExists "$INSTDIR\*" exists absent
 exists:
 FileWrite $9 "Exists wildcard=true$\r$\n"
 Goto finished
 absent:
 FileWrite $9 "Exists wildcard=false$\r$\n"
 finished:
 ${GetParameters} $1
 ${GetOptions} $1 "/QA" $2
 ${If} ${Errors}
  FileWrite $9 "QA=false$\r$\n"
 ${Else}
  FileWrite $9 "QA=true$\r$\n"
 ${EndIf}
 FileClose $9
SectionEnd
