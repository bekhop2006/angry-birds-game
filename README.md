# 2D Angry Birds Game

Учебный проект на Unity — клон механики Angry Birds с доработками.

## Авторы (студенты)

- **Бекнұр Таниберген** — Beknur Tanibergen  
- **Нұрдана Молдабай** — Nurdana Moldabay  

## Возможности

1. Запуск птиц с рогатки (физика 2D, траектория полёта)
2. Чёрная птица с взрывом (Black Bird)
3. Жёлтая птица с ускорением (Yellow Bird)
4. 2 уровня (Level1, Level2)
5. UI: победа / поражение, повтор игры, переход между уровнями
6. **Главное меню** с выбором уровня
7. **ESC** — пауза (меню); повторный **ESC** — продолжить уровень
8. **Регулятор громкости** музыки в меню
9. **День / Ночь** — смена неба (оригинальный фон + ночной оттенок)
10. **Камера** следует за птицей во время полёта
11. Фоновая музыка

## Управление

| Действие | Клавиша / мышь |
|----------|----------------|
| Натянуть рогатку | Зажать ЛКМ на рогатке, потянуть |
| Выстрел | Отпустить ЛКМ |
| Способность птицы (жёлтая / чёрная) | Тап по экрану после выстрела |
| Меню (пауза) | **ESC** |
| Продолжить игру из меню | **ESC** (если зашли из уровня) |

## Технологии

* [Unity](https://unity.com/) 6 (рекомендуется **6000.3.x** или новее)
* C#, Unity 2D Physics, uGUI

## Структура проекта

```
Assets/
  Scenes/          — Menu, Level1, Level2
  Scripts/         — игровая логика, меню, музыка, камера, день/ночь
  Prefabs/         — окружение, эффекты
  Resources/       — музыка, спрайты неба
```

## Установка и запуск

1. Установить [Unity Hub](https://unity.com/download) и редактор Unity 6.
2. **Add project from disk** → выбрать папку проекта.
3. Открыть сцену `Assets/Scenes/Menu.unity` или нажать **Play** (первая сцена в Build Settings — Menu).
4. В **File → Build Settings** должны быть сцены: Menu, Level1, Level2.

## Скриншоты

### Game Preview
<img src="Preview/main.png" width="400" height="200"> <img src="Preview/level1.png" width="400" height="200"> <img src="Preview/level2.png" width="400" height="200"> <img src="Preview/trail.png" width="400" height="200"> <img src="Preview/lose.png" width="400" height="200"> <img src="Preview/win.png" width="400" height="200">

### Demo
<img src="Preview/demo.gif" width="400" height="200">

## Основные скрипты

| Скрипт | Назначение |
|--------|------------|
| `GameController` | Уровень, птицы, враги, победа/поражение |
| `SlingShooter` / `Bird` | Рогатка и полёт |
| `MenuUI` | Главное меню, громкость, день/ночь |
| `PauseNavigation` / `MenuEscapeInput` | Пауза и возврат ESC |
| `MusicManager` / `AudioSettings` | Музыка и сохранение громкости |
| `SkyController` / `VisualThemeSettings` | День и ночь |
| `CameraFollow` | Камера за птицей |

## Лицензия

Код распространяется по лицензии MIT. См. [LICENSE](LICENSE).

Проект основан на открытом репозитории Angry Birds; доработки выполнены студентами, указанными выше.
