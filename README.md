# Stationeers UnlockAllDLC (BepInEx plugin)

A [BepInEx 5](https://docs.bepinex.dev/) plugin for Stationeers that unlocks
every Steam DLC without owning it. Tested with Stationeers 0.2.x (BepInEx 5,
Harmony 2).

## What it does

Stationeers tracks owned DLC in managed code, so two small Harmony patches are
enough (no game DLLs are modified or redistributed):

1. **Postfix on `DLC.DLCManager.Initialize()`** — this method (called from
   `GameManager.Start()`) reads the Steam entitlements into the private
   `_ownedDLC` field. The postfix runs the game's own private
   `GrantFullOwnership()` right after it, so every DLC flag is set. This
   unlocks character customisation (local `KitItem` checks) and seeds
   `SharedDLCManager.HostFinishedLoad()` with the full mask on world load.
   Fallback if the method ever gets renamed: set `_ownedDLC` directly.
2. **Prefix on `DLC.SharedDLCManager.CheckSharedAccess(DLCType)`** — this
   gates console/creative spawn and fabrication against the session-wide
   ownership pool. The prefix makes it always pass, which also covers
   dedicated servers and freshly created worlds.

## Build

Requires the .NET SDK. Point `GameDir` at the game folder (it must already
contain BepInEx, since the build references `BepInEx/core/*.dll` and
`rocketstation_Data/Managed/*.dll`):

```bash
dotnet build -c Release \
  -p:GameDir="/path/to/SteamLibrary/steamapps/common/Stationeers"
```

Output: `bin/Release/UnlockAllDLC.dll` (~5 KB, no dependencies to ship).

## Install

1. Copy `UnlockAllDLC.dll` into the BepInEx plugins folder of the game:
   `<Stationeers>/BepInEx/plugins/UnlockAllDLC/UnlockAllDLC.dll`.
2. Launch the game through BepInEx as usual.

Check `BepInEx/LogOutput.log` for:

```
[Info:Unlock All DLC] Unlock All DLC v1.0.0: DLC patches applied
```

## Proton / Linux note

Stationeers runs under Proton on Linux, and the Windows build of BepInEx 5
needs a winhttp proxy to load plugins correctly. Add this Steam launch
option for Stationeers:

```
WINEDLLOVERRIDES="winhttp=n,b" %command%
```

(`winhttp` → native first, then builtin. On Windows this is not needed.)

## Uninstall

Delete the `BepInEx/plugins/UnlockAllDLC` folder and remove the launch
option.

## Disclaimer

For educational/research purposes. You must own a legitimate copy of
Stationeers to use this. Not affiliated with RocketWerkz. Use at your own
risk; circumvention may violate the game's EULA.

## License

MIT — see `LICENSE`.

---

# Stationeers UnlockAllDLC (плагин BepInEx) — по-русски

Плагин [BepInEx 5](https://docs.bepinex.dev/) для Stationeers, который
открывает все Steam DLC без покупки. Проверено на Stationeers 0.2.x
(BepInEx 5, Harmony 2).

## Что делает

Stationeers учитывает владение DLC в managed-коде, поэтому хватает двух
небольших Harmony-патчей (игровые DLL не модифицируются и не распространяются):

1. **Постфикс на `DLC.DLCManager.Initialize()`** — этот метод (вызывается из
   `GameManager.Start()`) читает владения из Steam в приватное поле
   `_ownedDLC`. Постфикс сразу после него вызывает собственный приватный
   метод игры `GrantFullOwnership()`, так что флаги всех DLC выставляются.
   Открывается кастомизация персонажа (локальные проверки `KitItem`), а
   `SharedDLCManager.HostFinishedLoad()` при загрузке мира получает полную
   маску владения. Запасной вариант, если метод когда-нибудь переименуют:
   записать `_ownedDLC` напрямую.
2. **Префикс на `DLC.SharedDLCManager.CheckSharedAccess(DLCType)`** — эта
   проверка ограничивает спавн через консоль/креатив и создание предметов
   общим для сессии пулом владения. Префикс всегда возвращает «разрешено», что
   покрывает и выделенные серверы, и свежесозданные миры.

## Сборка

Нужен .NET SDK. Укажи `GameDir` — папку игры (в ней уже должен стоять
BepInEx, так как сборка ссылается на `BepInEx/core/*.dll` и
`rocketstation_Data/Managed/*.dll`):

```bash
dotnet build -c Release \
  -p:GameDir="/home/you/.local/share/Steam/steamapps/common/Stationeers"
```

Результат: `bin/Release/UnlockAllDLC.dll` (~5 КБ, зависимостей нет).

## Установка

1. Скопируй `UnlockAllDLC.dll` в папку плагинов BepInEx игры:
   `<Stationeers>/BepInEx/plugins/UnlockAllDLC/UnlockAllDLC.dll`.
2. Запусти игру через BepInEx как обычно.

Проверь `BepInEx/LogOutput.log` — там должно быть:

```
[Info:Unlock All DLC] Unlock All DLC v1.0.0: DLC patches applied
```

## Заметка про Proton / Linux

На Linux Stationeers работает через Proton, а Windows-сборке BepInEx 5 для
корректной загрузки плагинов нужен winhttp-прокси. Добавь в параметры
запуска Steam для Stationeers:

```
WINEDLLOVERRIDES="winhttp=n,b" %command%
```

(`winhttp` → сначала native, потом builtin. На Windows не требуется.)

## Удаление

Удали папку `BepInEx/plugins/UnlockAllDLC` и убери параметр запуска.

## Дисклеймер

Для образовательных/исследовательских целей. Нужна лицензионная копия
Stationeers. Не аффилирован с RocketWerkz. Используй на свой риск: обход
может нарушать EULA игры.

## Лицензия

MIT — см. `LICENSE`.