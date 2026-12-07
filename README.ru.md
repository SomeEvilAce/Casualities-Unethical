<div align="center">

<img src="./docs/icons/-1_logo-with-geofruit.png?raw=true" alt="Casualties: Unethical" width="640">

# Плохие решения лучше принимать с друзьями!! <img src="./docs/icons/veryhappy.png" width="30" alt="">

Независимый форк [Casualties: Together](https://github.com/creaturefeaturelarry/casualties-together) для [Casualties: Unknown](https://store.steampowered.com/app/4576490/Casualties_Unknown/).

[English](./README.md) · **Русский**

[Скачать на GitHub](https://github.com/SomeEvilAce/Casualities-Unknown-Together-Fix/releases) · Discord: `someevilace` · [Оригинальный Together](https://github.com/creaturefeaturelarry/casualties-together)

![Версия игры: 1.0.2](https://img.shields.io/badge/%D0%92%D0%B5%D1%80%D1%81%D0%B8%D1%8F_%D0%B8%D0%B3%D1%80%D1%8B-1.0.2-darkgreen?style=flat-square&logo=steam)
![Независимый форк](https://img.shields.io/badge/%D0%9D%D0%B5%D0%B7%D0%B0%D0%B2%D0%B8%D1%81%D0%B8%D0%BC%D1%8B%D0%B9-%D1%84%D0%BE%D1%80%D0%BA-527f9c?style=flat-square&logo=github)
[![Star me!](https://img.shields.io/github/stars/SomeEvilAce/Casualities-Unethical?style=flat-square&logo=github&label=Star%20me%21&color=e3b341)](https://github.com/SomeEvilAce/Casualities-Unethical)

</div>

---

## 00 / Что это?

**Casualties: Unethical** — мод для **Casualties: Unknown**, с которым можно проходить забеги вместе с друзьями. Один игрок создаёт лобби, остальные подключаются. Для игры нужна полная версия из Steam.

## 01 / О форке

**Casualties: Unethical** сделан на базе Casualties: Together. Кооператив, голосовой чат и лобби Steam остались, а почти весь интерфейс мультиплеера был переработан.

Форк развивает [SomeEvilAce](https://github.com/SomeEvilAce). В основе лежит [Together 5.5.6](https://github.com/creaturefeaturelarry/casualties-together/releases/tag/v5.5.6). Оригинальный мод создала [команда Together](#07--авторы).

## 02 / Что изменилось?

| | Что | В этом форке |
| :---: | --- | --- |
| <img src="./docs/icons/02_save_boxed.png" width="70" alt=""> | **Сохранения (Game Save)** | Можно создавать, выбирать, переименовывать и архивировать слоты совместных забегов. Старое сохранение Together останется в **Original slot**, а хост может сохраниться прямо посреди забега. На карточке видны режим, игроки, дата и слой, с которого продолжится забег.<br><br>Новый забег больше не подхватывает временное состояние игроков и предметов из предыдущего. Сохранение раз в 30 секунд убрано, но при переходе между слоями игра по-прежнему сохраняется автоматически. |
| <img src="./docs/icons/02_menu_boxed.png" width="70" alt=""> | **Меню** | Переделаны меню мультиплеера, **Game Save**, **Skins** и список игроков: у них новая компоновка и анимации. В радиальном меню есть быстрый доступ к **Multiplayer Settings**, **Players** и **Skins**. По умолчанию остаётся оригинальное меню паузы. |
| <img src="./docs/icons/02_pod_boxed.png" width="70" alt=""> | **Свои картинки для капсулы** | Положи `Gen/main.png` и, если нужно, `Gen/alt.png` в папку слота скина. Картинки остаются у тебя на компьютере, мод не пикселизирует их принудительно. |
| <img src="./docs/icons/02_multiplayer_boxed.png" width="70" alt=""> | **Мультиплеер** | После обрыва связи можно снова зайти в последнее лобби. По умолчанию используется настройка **Unchipped** хоста, но игроки могут выбрать свою.<br><br>Исправлена синхронизация построек, верёвок, лиан, выброшенных предметов и количества патронов при стрельбе очередью. |
| <img src="./docs/icons/02_ui_boxed.png" width="70" alt=""> | **Исправления интерфейса** | Меню больше не открываются друг поверх друга, а кнопка **Skins** остаётся кликабельной. |

> Полный список изменений по версиям смотри в [описаниях релизов](https://github.com/SomeEvilAce/Casualities-Unethical/releases).

### Что дальше?

Форк ещё в разработке. Дальше будут новые механики для кооператива, доработка старых и улучшения удобства и стабильности.

## 03 / Установка

| | Что нужно | Где взять |
| :---: | --- | --- |
| <img src="./docs/icons/03_steam.png" width="32" alt=""> | **Casualties: Unknown 1.0.2** | Нужна [полная версия из Steam](https://store.steampowered.com/app/4576490/Casualties_Unknown/), не демо. |
| <img src="./docs/icons/03_bepinex.png" width="32" alt=""> | **BepInEx 5.4.23.5 (Windows x64)** | [Скачать ZIP с BepInEx](https://github.com/BepInEx/BepInEx/releases/download/v5.4.23.5/BepInEx_win_x64_5.4.23.5.zip). |
| <img src="./docs/icons/-1_logo-boxed-indev-logo-while-we-searching-for-an-artist.png" width="32" alt=""> | **Casualties: Unethical (forkA1)** | В [файлах релиза](https://github.com/SomeEvilAce/Casualities-Unknown-Together-Fix/releases/tag/v5.5.6-fork.A1) скачай ZIP с модом, а не **Source code (zip)**. CUCoreLib уже в архиве. |

<details>
<summary><b>Установка на Windows</b></summary>

1. В библиотеке Steam нажми правой кнопкой на **Casualties: Unknown** и выбери **Управление > Просмотреть локальные файлы**.
2. Если BepInEx 5 ещё не установлен, распакуй его ZIP в папку игры, рядом с её `.exe`.
3. Если переходишь с оригинального Together, убери файлы его плагина перед установкой форка. Не ставь обе версии одновременно.
4. В ZIP с форком открой `BepInEx/plugins`. Скопируй папку `Together` и файл `CUCoreLib.dll` в `BepInEx/plugins` игры. Они должны лежать рядом, а не один внутри другого.

   ![Куда копировать папку Together и файл CUCoreLib.dll](./docs/icons/guide_how_to_install_the_mod_v2.png)

5. Запусти игру из Steam. В главном меню должны появиться кнопки мультиплеера.

</details>

<details>
<summary><b>Linux / Steam Deck (Proton)</b></summary>

Шаги те же. Используй версию BepInEx для Windows x64. Перед запуском открой **Свойства > Общие > Параметры запуска** в Steam и добавь:

```sh
WINEDLLOVERRIDES="winhttp.dll=n,b" %command%
```

Так Proton сможет загрузить BepInEx. Подробнее в [инструкции BepInEx для Proton](https://docs.bepinex.dev/articles/advanced/proton_wine.html).

</details>

## 04 / Если что-то не работает

- **Нет кнопок мультиплеера?** Проверь, что BepInEx установлен в папку с `.exe` игры, а `Together/CasualtiesMP.dll` и `CUCoreLib.dll` лежат в `BepInEx/plugins`, как на скриншоте выше.
- **Не видишь лобби или не можешь зайти?** Запусти игру из библиотеки Steam и проверь, что у всех игроков одна и та же сборка.
- **Хочешь вернуться в одиночную игру?** Нажми **Settings > General > Deactivate MP Mod**.
- **Хочешь перенести сохранение из другого мода?** Импорт сохранений QoL Unknown не поддерживается.

> [!IMPORTANT]
> О проблемах с этим форком пиши **`someevilace` в Discord**, а не команде Together или разработчику самой игры. Укажи версию форка, что случилось и как это повторить. Логи и скриншоты помогут.

## 05 / Как работает кооператив

Эти возможности пришли из оригинального Together. Изменения форка описаны выше.

| Система | Возможности |
| --- | --- |
| Мультиплеер | Лобби Steam и поддержка выделенных серверов (не полностью без графического интерфейса) |
| Общение | Голосовой и текстовый чат, игровые эффекты голоса, метки на местности |
| Выживание | Обмен теплом между игроками, более медленный рост голода и жажды, перенос игроков, которые не могут двигаться сами |
| Взаимодействие | Лечение, доступ к инвентарю другого игрока, кормление |
| Смерть | Режим наблюдателя, возрождение на следующем слое, воскрешение у торговцев |
| Правила | Хост может настраивать правила; в этом форке по умолчанию используется его настройка **Unchipped** |

<details>
<summary><b>Подробнее о механиках и правилах</b></summary>

### Выживание и общение

- Сон по умолчанию отключён (`EnableSleep`).
- Кнопки изменения скорости времени отключены.
- Урон по своим можно включить через `PVP`.
- Нажми среднюю кнопку мыши, чтобы поставить метку для других игроков.
- Держись рядом с другими игроками, чтобы делиться теплом.
- Текстовый и голосовой чат зависят от того, может ли персонаж говорить. Искажения речи влияют и на сообщения.
- MP3-плеер работает как переносная колонка, а не заменяет фоновую музыку.

### Взаимодействие с игроками

Нажми правой кнопкой мыши на другого игрока, чтобы открыть меню взаимодействия:

- Осмотри его панель здоровья и выполни доступные действия.
- Открой его инвентарь и возьми предметы.
- Используй на нём подходящие предметы, в том числе еду.

### Смерть и переход между слоями

- Погибшие игроки переходят в режим наблюдателя.
- Когда выжившие добираются до следующего слоя, погибшие возрождаются, если не включён `Permadeath`.
- Торговцы могут воскрешать игроков.
- По умолчанию до выхода должна дойти половина игроков, чтобы перейти на следующий слой (`LayerFinishConditionPlayerPercent`).
- Игроки, которые слишком сильно отстали и не успели догнать группу, погибают.
- Запрос на продолжение забега видит только хост.
- Для продолжения все игроки должны находиться внутри DrillPod.

### Здоровье и другие механики

- Без напарников поблизости здоровье убывает намного быстрее (`AdditionalHealthDecay`).
- Здоровье восстанавливается быстрее (`AdditionalHealthRegen`).
- Игроки могут съесть погибших напарников.
- `CanAmputateHealthyPlayers` позволяет ампутировать конечности живым игрокам.
- Первое впечатление торговца о группе зависит от самого привлекательного игрока.

Большинство механик можно настроить через игровую консоль. Менять правила может только хост:

```text
rule [rule name] [new value]
```

</details>

## 06 / Консоль и разработка

<details>
<summary><b>Как включить все консольные команды</b></summary>

Хост должен ввести:

```text
rule sv_cheats 1
```

Клиентам для доступа к серверной консоли нужны права администратора. Команды оригинального мода: `adminpriv [player]` или `adminpriv-password`.

</details>

<details>
<summary><b>Сборка из исходников</b></summary>

1. Склонируй репозиторий и прочитай [CONTRIBUTING.md](./CONTRIBUTING.md).
2. Из корня репозитория запусти `python scripts/prepare_workspace.py` и выбери `Fullgame`. Скрипт подготовит локальную копию игры и установит в неё BepInEx.
3. Открой `CasualtiesTogether.sln` в Visual Studio 2022 и собери решение. Для тестов используй локальную копию игры.

</details>

## 07 / Авторы

### <img src="./docs/icons/hearticon.png" width="20" alt=""> Без команды Casualties: Together этого форка бы не было. Список авторов также есть в меню **About** внутри игры.

### Форк

[SomeEvilAce](https://github.com/SomeEvilAce): разработка форка, новые функции, исправления и переработки.

### <img src="./docs/icons/CraftingV2.png" width="20" alt=""> Оригинальный проект

- [Creature](https://github.com/creaturefeaturelarry): владелец оригинального проекта (по его README).
- [Krokosha666](https://github.com/Krokosha666): разработчик оригинального мода (больше не участвует в разработке).

### <img src="./docs/icons/star.png" width="20" alt=""> Участники оригинального проекта

- [Dune](https://github.com/Jyan-sei): синхронизация, оптимизация, перенос наработок по оптимизации, инвентарю и скинам (MSR), исправления утечек памяти и багов, сетевой код, обновление для полной версии игры и сайт редактора скинов.
- [VtLoader](https://github.com/vtloader): исправления и локализация.
- [Sharkmare](https://github.com/Sharkmare): исправления и улучшения скинов (MSR), исправления интерфейса, сетевого кода и других багов.
- [Dogederp](https://github.com/dogederp): Multiplayer Sprite Replacer (MSR) и его поддержка.

[Gary the Cat](https://github.com/GarytheCat89), [Dannad](https://github.com/danxnader), [Meow](https://github.com/SprightlyHawk8), [Jimmyking](https://github.com/jimmyking9999999), [Kidihh](https://github.com/Kidihh), [Dawn](https://github.com/hehdawn), [mayzmae](https://github.com/mayzmae), ItsVoidSK и все, кто тестировал мод.

<details>
<summary><b>Те, кто поддержал оригинальный проект</b></summary>

`Bleh :P, EthanTheProtogen, RoyMartini, Jazun, Alexx__, vega, Zmechol1337, plasterjello, Doctor Callico, vivikat, Ariyah, killthebudget, _stuck_, ShaoAZ, JameisonAus, Kidi, BluBerryToaster, Katomou, Nemean_Lion732, Locko2265, Trenchburner, TheBoathead, Diesel, Malbyte, KaliVasquez, Mitirich, Shiro, ChrisTheDragon`

</details>

---

<div align="center">

**Casualties: Unethical**  
На основе работы оригинальной команды. Развитие форка: SomeEvilAce.

[Оригинальный Together](https://github.com/creaturefeaturelarry/casualties-together) · [Лицензия](./LICENSE) · [English](./README.md)

</div>
