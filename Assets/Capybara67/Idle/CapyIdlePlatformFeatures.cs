using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
#if PLUGIN_YG_2
using YG;
#endif
namespace Capybara67.Idle {
 public sealed partial class CapyIdleGame {
  sealed class TranslatedLabel { public string source, rendered; }
  readonly Dictionary<Text,TranslatedLabel> translatedLabels=new Dictionary<Text,TranslatedLabel>();
  readonly List<Text> localizationTexts=new List<Text>();
  readonly List<Text> removedLabels=new List<Text>();
  bool interstitialWarning;
  double interstitialAge,interstitialWarningAge;
  RectTransform interstitialOverlay;
  Text interstitialCountdown;
  string platformLanguage="ru";
  void ApplyGameLanguage(){
#if PLUGIN_YG_2 && Localization_yg
   if(YG2.isSDKEnabled&&!string.IsNullOrEmpty(YG2.lang))platformLanguage=YG2.lang;
#elif PLUGIN_YG_2 && EnvirData_yg
   if(YG2.isSDKEnabled&&!string.IsNullOrEmpty(YG2.envir.language))platformLanguage=YG2.envir.language;
#endif
   string chosen=Model?.S.languageOverride;
   if(chosen!="ru"&&chosen!="en")chosen=platformLanguage;
   CapyLocalization.Language=chosen!=null&&chosen.StartsWith("ru",StringComparison.OrdinalIgnoreCase)?"ru":"en";
  }
  void SelectGameLanguage(string code){Model.S.languageOverride=code;ApplyGameLanguage();Save();Show("settings");}
  void BuildLanguageSettings(){
   Label(panel,"Language heading","ЯЗЫК / LANGUAGE",24,550,432,35,22,align:TextAnchor.MiddleCenter);
   string selected=Model.S.languageOverride;
   Button(panel,"Language auto",(string.IsNullOrEmpty(selected)?"✓ ":"")+"АВТО",24,594,138,60,()=>SelectGameLanguage(""),size:20);
   Button(panel,"Language Russian",(selected=="ru"?"✓ ":"")+"Русский",171,594,138,60,()=>SelectGameLanguage("ru"),size:20);
   Button(panel,"Language English",(selected=="en"?"✓ ":"")+"English",318,594,138,60,()=>SelectGameLanguage("en"),size:20);
   Label(panel,"Language description","Авто — язык Яндекс Игр.\nТвои вещи и прогресс сохраняются.",24,670,432,64,20,align:TextAnchor.MiddleCenter);
  }
  void LateUpdate(){
   if(!loaded||Model==null)return;
   // LateUpdate follows the live counters: retain source text for reversible switching.
   GetComponentsInChildren<Text>(true,localizationTexts);
   foreach(var text in localizationTexts){
    if(!text||text.GetComponentInParent<InputField>()!=null||text.text==Model.S.petName)continue;
    if(!translatedLabels.TryGetValue(text,out var state)){state=new TranslatedLabel{source=text.text};translatedLabels.Add(text,state);}
    if(text.text!=state.rendered)state.source=text.text;
    state.rendered=CapyLocalization.Translate(state.source);
    if(text.text!=state.rendered)text.text=state.rendered;
   }
   removedLabels.Clear();foreach(var pair in translatedLabels)if(!pair.Key)removedLabels.Add(pair.Key);
   foreach(var text in removedLabels)translatedLabels.Remove(text);
  }
  void CloseInterstitialWarning(){
   interstitialWarning=false;interstitialWarningAge=0;
   if(interstitialOverlay)Destroy(interstitialOverlay.gameObject);
   interstitialOverlay=null;interstitialCountdown=null;UpdateAudioState();
  }
  void TickInterstitial(){
#if PLUGIN_YG_2 && InterstitialAdv_yg
   if(!loaded||Model==null)return;
   float dt=Mathf.Min(Time.unscaledDeltaTime,1);
   if(interstitialWarning){
    if(suspended||platformPaused||!YG2.isSDKEnabled||YG2.nowAdsShow){CloseInterstitialWarning();return;}
    interstitialWarningAge+=dt;
    if(interstitialCountdown)interstitialCountdown.text="Рекламная пауза через "+Math.Max(0,3-(int)interstitialWarningAge)+"…";
    if(interstitialWarningAge<3)return;
    CloseInterstitialWarning();interstitialAge=0;
    try{YG2.InterstitialAdvShow();}catch(Exception){Debug.LogWarning("Idle: interstitial unavailable.");}
    return;
   }
   if(PresentationPaused||!YG2.isSDKEnabled||YG2.nowAdsShow)return;
   interstitialAge+=dt;
   // Wait for a menu break instead of interrupting taps, drag, rewards or a mini-game.
   if(interstitialAge<60||FoodDragging||currencyChoice||sectionHelp||
      (Page!="settings"&&Page!="shop"&&Page!="mandarins"))return;
   Release();Save();interstitialWarning=true;UpdateAudioState();
   interstitialOverlay=Rect(board,"Interstitial warning",0,0,480,850);
   Shape(interstitialOverlay,"Ad input shield",0,0,480,850,"172B24E8",0).raycastTarget=true;
   interstitialCountdown=Label(interstitialOverlay,"Ad countdown","Рекламная пауза через 3…",24,350,432,130,28,align:TextAnchor.MiddleCenter);
#endif
  }
 }
}
