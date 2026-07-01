# MiMieDMVC

World + Data + Message + Logic 分层架构运行时

## 结构

```
src/MiMieDMVC.Core/     netstandard2.1 核心
unity/                  UPM com.hakisheep.mm-dmvc
```

编辑器在 HakiSheep 框架

```
Assets/MieMieFrameTools/Editor/DmvcForEditor/
```

## Unity 安装

```
git@github.com:Haki-sheep/MmCSharp-DMVC.git?path=unity
```

## 编辑器菜单

```
Tools/MieMieFrameWork/DMVC/代码生成器
Tools/MieMieFrameWork/DMVC/执行顺序
```

## 构建核心 DLL

```bash
dotnet build src/MiMieDMVC.Core/MiMieDMVC.Core.csproj -c Release
```
