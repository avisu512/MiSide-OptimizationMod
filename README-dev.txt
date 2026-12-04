SliceCraft.OptimizationMod — исходный код
=========================================
Мод оптимизации MiSide для слабых ПК. Самостоятельный мод -
не зависит от SpeedrunMod (только от библиотеки SliceCraft.MenuLib).
Появляется в меню игры: SETTINGS -> MODS -> OPTIMIZATION.
Устанавливается в отдельную папку: BepInEx\plugins\OptimizationMod\.

Структура
---------
OptimizationMod.csproj        файл проекта (.NET 6, ссылки берутся из папки игры)
build.cmd                     сборка одной командой
src\Plugin.cs                 точка входа BepInEx-плагина
src\OptimizationConfig.cs     конфигурация (BepInEx ConfigFile)
src\OptimizationSettings.cs   вся логика применения/восстановления настроек
src\OptimizationRunner.cs     MonoBehaviour, следит за настройками раз в 2 сек
src\OptimizationMenu.cs       пункты меню через SliceCraft.MenuLib
README.txt                    инструкция пользователя (лежит в архиве мода)


Что нужно для сборки
--------------------
1. .NET SDK 8 или новее (достаточно portable-архива dotnet-sdk-win-x64.zip)
2. MiSide с установленным BepInEx 6 (IL2CPP)
3. SliceCraft.MenuLib.dll рядом со сборкой (архив мода уже содержит его,
   либо возьмите из папки BepInEx\plugins\ если SpeedrunMod установлен)

Ссылки в проекте: $(MiSideDir)\BepInEx\core\*, $(MiSideDir)\BepInEx\interop\*,
SliceCraft.MenuLib - сначала ищется в ..\ (рядом с проектом), затем в
$(MiSideDir)\BepInEx\plugins\SliceCraft.SpeedrunMod\.


Сборка
------
По умолчанию путь к игре: D:\SteamLibrary\steamapps\common\MiSide
Если игра стоит в другом месте, укажите его:

    dotnet build -c Release -p:MiSideDir="C:\Program Files (x86)\Steam\steamapps\common\MiSide"

или отредактируйте <MiSideDir> в OptimizationMod.csproj.

Готовая DLL появится в bin\Release\SliceCraft.OptimizationMod.dll.
Скопируйте её в BepInEx\plugins\ (рядом с остальными DLL мода).


Как это работает
----------------
* При загрузке плагин ничего не меняет, пока в конфиге Enabled=false (по умолчанию).
* Enable()  - запоминает текущие значения игры и применяет настройки мода.
* Disable() - возвращает игре всё, что было до включения.
* OptimizationRunner (Update, раз в 2 сек) и обработчик sceneLoaded заново
  применяют качество/разрешение и сканируют камеры: игра умеет сбрасывать
  настройки при смене пресета качества и создавать новые камеры в сценах.
* POST-PROCESSING: OFF выключает PostProcessLayer и HDR на камерах.
* ВАЖНО: в interop-сборке MiSide сломано свойство Camera.allCameras
  (TypeLoadException), поэтому камеры ищутся через FindObjectsOfType<Camera>().
* Разрешение масштабируется от текущего разрешения игры; текущее "базовое"
  значение запоминается, чтобы корректно восстанавливать и пересчитывать.
* Пресеты (Low/Medium/High) просто переписывают значения конфига и вызывают Enable.
  "Restore Game Defaults" вызывает Disable.


Идентификаторы
--------------
BepInPlugin GUID: SliceCraft.OptimizationMod (зависимость: SliceCraft.MenuLib)
Отображаемое имя: Optimization Mod (в логе BepInEx), пункт меню: OPTIMIZATION
Конфиг игры: BepInEx\config\SliceCraft.OptimizationMod.cfg
