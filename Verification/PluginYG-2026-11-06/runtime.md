# Runtime — 2026-11-06

## Изменено
- `Assets/Capybara67/Idle/IdleModel.cs`: additive `languageOverride`, пустая строка/отсутствующее legacy-поле = автоматический язык. Save version 1, ключ, backup и ID не изменены.
- `CapyIdleGame.cs`: применение языка после Load и SDK ready; включение interstitial tick; настройки RU/EN/Auto; предупреждение учитывается общей паузой; очистка при disable.
- `CapyIdlePlatformFeatures.cs` + meta: приоритет ручного ru/en, иначе SDK `YG2.lang` (Localization) либо `YG2.envir.language` (EnvirData); неподдерживаемые SDK языки переходят на en. Пока модули отсутствуют, automatic fallback ru.
- Перевод Text после обновления динамических счётчиков; оригиналы сохранены для переключения обратно. Поля ввода и точное имя питомца не переводятся. Helper принадлежит отдельному агенту.
- Interstitial: 60 секунд активного времени, ожидание безопасной паузы в settings/shop/mandarins, блокирующее предупреждение 3 секунды. Фон/SDK pause отменяет countdown. Доступность и фактический показ определяет SDK. Код закрыт `InterstitialAdv_yg`, без официального модуля показ отсутствует.

## Ограничение установки и покупок
Официальные модули не удалось скачать (см. modules.md). Реализация платформенной части не может считаться рабочей до установки и browser QA. Не добавлены фальшивые модули или второй SDK мост.

Покупки остаются недоступны. Публичная документация описывает success по product ID и ConsumePurchaseByID, но без исходников нельзя подтвердить доступ к уникальному purchase token и режиму auto-consume. Сохранение PlayerPrefs.Save не подтверждает завершение записи IndexedDB WebGL. Поэтому не добавлен опасный обработчик «выдать и сразу consume» или дедупликация по ID продукта (она запретила бы повторную законную покупку). Требуется установить Payments + Storage/PlayerStats, проверить токены и подтверждение сохранения и реализовать recovery до включения кнопок. Существующие mandarin_10/32/66/138/240/500 не изменены.

Rewarded уже реализован: opt-in, onRewardAdv с проверкой request ID/serial и adCredited; close/error не выдают награду. Этот код оставлен без изменений.

## Реальные проверки
- Прочитаны текущие Load/Save/Repair и reward callback.
- Статические проверки 10/10 PASS в runtime-static-checks.txt: save version/key/backup, additive field, override priority, compile guard, 60-second interval, countdown, callback-only reward guard.
- Снимки до правок — before-runtime (только код; не профиль игрока).
- Общую компиляцию выполняет интегратор после helper. Это не PlayMode тест.

## Не проверено
Legacy JSON round-trip в Unity, смена языка живого UI/перезагрузка, 320×568, 360×640, 390×844, 412×915, desktop resize, browser SDK, touch/background/audio, платежи/consumption/recovery. WebGL сборка и публикация не запускались. Защищённая графика не изменялась.
