# PluginYG modules — 2026-11-06

## Result: BLOCKED

Official module archives could not be downloaded. No modules were installed or modified; no placeholder implementations or unverified third-party mirrors were substituted.

Existing: PluginYG2 v2.0092, YandexGames v1.0091, RewardedAdv v1.011. Existing plugin LICENSE.txt is CC0 1.0 Universal. The official owner/source is max-games.ru, as linked by the installed module manager manifest. No installation scripts were executed, global settings changed, or editor/build operations run.

Required archives from Assets/PluginYourGames/Editor/ServerInfoYG2.json (manifest versions, archive content/version NOT verified):

| Module | Manifest version | Purpose |
|---|---|---|
| Localization | 1.02 | YG2.lang and switching language |
| EnvirData | 1.0031 | Raw SDK language/environment (alternative language source) |
| InterstitialAdv | 1.02 | Interstitial API |
| Payments | 1.02 | Catalog, purchase and consumption |
| Storage | 1.021 | Cloud progress required for real-money purchases |

Official URL pattern: https://max-games.ru/public/pluginYG2/modules/<Module>.unitypackage . Must inspect archive scripts, dependencies, network calls, version and license before importing when access returns. No hash can be supplied because no archive was received. Storage dependencies require inspecting its downloaded package; do not infer installation success from documentation.

## Actual checks

- curl HTTPS max-games.ru Payments: SSL connection timeout (12 s).
- curl HTTP max-games.ru Payments: operation timed out (12 s), zero response bytes.
- curl HTTPS www.max-games.ru Payments: SSL connection timeout.
- curl IPv4 HTTPS max-games.ru InterstitialAdv: SSL connection timeout.
- Direct documentation web fetch: TimeoutError. Search-indexed official documentation was readable.
- Downloads searched to depth two for unitypackage: no requested official modules found.
- No tests/build/editor validation run for missing modules. Compilation with their actual APIs remains BLOCKED.

## Verified documented contracts

[Localization](https://max-games.ru/plugin-yg/doc/lang/): YG2.lang, SwitchLanguage(string), onSwitchLang(string), onCorrectLang(string). Module define follows PluginYG convention Localization_yg. [Environment](https://max-games.ru/plugin-yg/doc/envir/): YG2.envir.language is SDK language; browserLang is a different field.

[Payments](https://max-games.ru/plugin-yg/doc/pay/): BuyPayments(string), onPurchaseSuccess(string productId), onPurchaseFailed(string productId), onGetPayments, PurchaseByID, purchases. ConsumePurchases and ConsumePurchaseByID have an onPurchaseSuccess boolean parameter; false suppresses reward callback. Documentation requires Storage or PlayerStats cloud saves. Public documentation does not specify per-transaction token access or an acknowledged cloud-save contract. Do not claim crash-safe exactly-once delivery solely from product ID or PlayerPrefs.Save.

## Remaining work

Download and inspect modules from the official source; import preserving package GUIDs; refresh PluginYG defines through its module manager; verify against actual API sources; configure purchase catalog in Yandex console; test pending-purchase recovery, repeated callbacks, cloud-save failure, consume failure, and interruption between save/consume using an isolated profile. WebGL build/publication remain paused per project instructions.
