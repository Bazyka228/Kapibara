using System;
using System.Collections.Generic;
namespace Capybara67.Idle
{
    [Serializable] public sealed class IdleSave
    {
        // Additive presentation flag. Existing profiles are excluded by the loader,
        // not by guessing whether they have already earned/spent any currency.
        public bool birthIntroSeen;
        // Empty means platform language; old profiles keep automatic selection.
        public string languageOverride="";
        public bool birthNamePending;
        public string petName="Капи";
        public int wardrobeVersion;
        public int growthGiftMask;
        public MandarinProgress mandarins=new MandarinProgress();
        public IdleActivity activity;
        public int activitySerial;
        public bool activityCompleted;
        public int[] activityRuns=new int[6],activityBest=new int[6];
        public int careVersion,careTutorial;
        public double fullness,comfort,mood,careBuffUntil,careActionUntil,lastPet=-100,lastPlay=-100,lastInteraction,restRemaining,returnGiftUtc;
        public bool resting;
        public int tapPower,tapMultiplier,tapBonus,tapCombo,autoAdCount,autoAdSerial,autoAdRewardSerial;
        public double autoRemaining,autoPhase,autoAdNextUtc;
        public int surprisePity,surprisePaid,surpriseTickets,surpriseTotal,surpriseRun;
        public double surpriseBudget,surpriseSpent,surpriseBuffUntil,surpriseBreakUntil;
        public string surpriseDate="",surpriseGiftDate="",surpriseAdDate="",seedDate="";
        public bool surpriseAds=true;
        public List<GardenReward> surpriseResults=new List<GardenReward>();
        public int version=1,bed,feeds,cares,pity,dailyCount,quest,premiumFood;
        public int stars; // Legacy save input only; converted to coins and cleared during Repair.
        public double coins,growth,activeSeconds,lastCare=-100,lastFeed=-100,lastRoll=-100,lastUtc,totalCoins;
        public uint randomState=2463534242;
        public bool starter,sound=true,music,calm,memeVisuals=true;
        public string dailyDate="",form="",eventDate="",visitorDate="";
        public List<string> owned=new List<string>(),forms=new List<string>();
        public string[] equipped={"","","moon","","","classic"};
    }
    public sealed class IdleFood
    {
        public string name,color;public double price,growth;public int stage,fullness;public bool fruit;
        public IdleFood(string n,string c,double p,double g,int s,int fill=40,bool isFruit=false){name=n;color=c;price=p;growth=g;stage=s;fullness=fill;fruit=isFruit;}
    }
    public sealed class IdleForm
    {
        public string id,name,color,bonus;public int art;
        public IdleForm(string i,string n,string c,string b,int a){id=i;name=n;color=c;bonus=b;art=a;}
    }
    public sealed partial class IdleModel
    {
        public readonly IdleSave S;
        public const int PetNameLimit=20;
        public const string DefaultPetName="Капи";
        internal static bool IsPetNameCharacter(char c)=>c==' '||c=='-'||c>='0'&&c<='9'||c>='A'&&c<='Z'||c>='a'&&c<='z'||c>='А'&&c<='я'||c=='Ё'||c=='ё';
        // BMP-only alphabet intentionally excludes markup, controls, invisible characters
        // and surrogate halves. This makes both storage and uGUI's UTF-16 limit safe.
        internal static string FilterPetNameInput(string value){
            if(string.IsNullOrEmpty(value))return "";
            var name=new System.Text.StringBuilder(PetNameLimit);
            foreach(char c in value){if(!IsPetNameCharacter(c))continue;if(name.Length==PetNameLimit)break;name.Append(c);}
            return name.ToString();
        }
        public static string NormalizePetName(string value){
            string name=FilterPetNameInput(value).Trim();
            while(name.Contains("  "))name=name.Replace("  "," ");
            return name.Length==0?DefaultPetName:name;
        }
        public const int StageCount=5;
        // Growth is stored as points, not an age index. Existing saves need no destructive migration.
        public static readonly double[] Growth={0,6,360,14000,150000};
        public static readonly string[] Stages={"Новорождённый","Малыш","Любопытный","Молодой взрослый","Хранитель сада"};
        // Original atlas poses retained by the five-stage design: 1, 2, 3, 6, 9.
        public static int SourcePose(int stage)=>stage<=3?Math.Max(1,stage):stage==4?6:9;
        public static int StageFromLegacy(int stage)=>stage<=2?Math.Max(1,stage):stage<=5?3:stage<=8?4:5;
        public static readonly double[] BedPrices={10,100,700,3000,7000,14000,28000,56000};
        // Balance v2 hypotheses: marginal payback grows from 50 seconds to under two hours.
        static readonly double[] Rates={0,.2,.7,1.6,3,5.5,9,14,22};
        static readonly int[] BedStages={2,2,3,3,4,4,5,5};
        static readonly double[] CareBase={1,1.15,1.3,1.75,2.2};
        static readonly double[] VisitorGifts={30,40,50,80,110};
        public const int PremiumMeal=100;
        public static readonly IdleFood[] Foods={
            new IdleFood("Зелёная миска","77C6A5",10,2,1,30),new IdleFood("Хрустящий обед","FFAD62",50,24,2,40),
            new IdleFood("Мандариновый микс","FF9F1C",150,180,3,50,true),new IdleFood("Пикник","ED9BAD",800,1000,3,60),
            new IdleFood("Ягодная миска","D184A0",90,48,2,40,true),new IdleFood("Огуречный хруст","86B887",120,136,3,45),
            new IdleFood("Тыквенный суп","E7A65D",260,304,3,50),new IdleFood("Фруктовый салат","E9B97D",420,512,3,55,true),
            new IdleFood("Кукурузный обед","E4BD61",1200,2280,4,60),new IdleFood("Рис с овощами","AFCCA0",2400,4680,4,65),
            new IdleFood("Лесное ассорти","AD947B",6000,12000,4,70),new IdleFood("Праздник урожая","DFAB69",18000,37200,5,80)};
        public static readonly IdleForm[] Forms={
            new IdleForm("sixseven","Шесть-Семыч","DDA779","+7% к пассиву",0),new IdleForm("chill","Капи на чиле","B6A79F","+10% офлайн",1),
            new IdleForm("grin","Улыбака","E5B28C","+8% за заботу",2),new IdleForm("pixelpuff","Пиксель-Пух","CBAA79","+5% роста от еды",3),
            new IdleForm("disco","Диско-Топот","DCA5C8","+6% к монетам",5),
            new IdleForm("ninja","Мандариндзюцу","BACA96","+8% роста от фруктов",6),new IdleForm("professor","Профессор Плюх","BFAE96","+10% за задачи",7)};
        public IdleModel(IdleSave save=null){S=save??new IdleSave();Repair();}
        static double Clean(double x,double max=1e12)=>double.IsNaN(x)||double.IsInfinity(x)?0:Math.Max(0,Math.Min(max,x));
        public void Repair(){
            S.petName=NormalizePetName(S.petName);
            S.coins=Clean(S.coins);S.growth=Clean(S.growth,1e9);S.activeSeconds=Clean(S.activeSeconds);S.lastUtc=Clean(S.lastUtc,253402300799);
            S.growthGiftMask=Math.Max(0,S.growthGiftMask)&511;
            S.bed=Math.Max(0,Math.Min(8,S.bed));S.pity=Math.Max(0,Math.Min(66,S.pity));S.feeds=Math.Max(0,S.feeds);S.cares=Math.Max(0,S.cares);
            S.stars=Math.Max(0,S.stars);S.premiumFood=Math.Max(0,S.premiumFood);S.dailyCount=Math.Max(0,S.dailyCount);S.quest=Math.Max(0,S.quest);S.totalCoins=Clean(S.totalCoins);
            if(S.randomState==0)S.randomState=2463534242;
            if(S.owned==null)S.owned=new List<string>();if(S.forms==null)S.forms=new List<string>();
            if(S.forms.Remove("cosmos")){S.coins=Clean(S.coins+250);if(S.form=="cosmos")S.form="";}
            S.owned.RemoveAll(id=>IdleCatalog.Find(id)==null);S.forms.RemoveAll(id=>Form(id)==null);
            S.owned=new List<string>(new HashSet<string>(S.owned));S.forms=new List<string>(new HashSet<string>(S.forms));
            Grant("moon");Grant("classic");
            if(S.equipped==null || S.equipped.Length!=6)S.equipped=new[]{"","","moon","","","classic"};
            for(int n=0;n<6;n++){var i=IdleCatalog.Find(S.equipped[n]);if(i==null || i.slot!=n || !S.owned.Contains(i.id))S.equipped[n]=n==2?"moon":n==5?"classic":"";}
            CapyCompleteSets.Migrate(S);GrantDailyMilestones();
            if(!S.forms.Contains(S.form??""))S.form="";
            if(double.IsNaN(S.lastCare)||double.IsInfinity(S.lastCare))S.lastCare=S.activeSeconds;
            if(double.IsNaN(S.lastFeed)||double.IsInfinity(S.lastFeed))S.lastFeed=S.activeSeconds;
            if(double.IsNaN(S.lastRoll)||double.IsInfinity(S.lastRoll))S.lastRoll=S.activeSeconds;
            S.lastCare=Math.Min(S.activeSeconds,S.lastCare);S.lastFeed=Math.Min(S.activeSeconds,S.lastFeed);S.lastRoll=Math.Min(S.activeSeconds,S.lastRoll);
            if(!ValidDate(S.eventDate,out _))S.eventDate="";if(!ValidDate(S.visitorDate,out _))S.visitorDate="";
            if(S.careVersion<1){
                S.fullness=S.comfort=S.mood=75;S.careVersion=1;
                S.careTutorial=S.starter?3:0;S.lastInteraction=S.activeSeconds;S.lastPet=S.lastPlay=-100;
            }
            S.fullness=Clean(S.fullness,100);S.comfort=Clean(S.comfort,100);S.mood=Clean(S.mood,100);
            S.careTutorial=Math.Max(0,Math.Min(3,S.careTutorial));
            S.careBuffUntil=Math.Min(Clean(S.careBuffUntil),S.activeSeconds+30);
            S.careActionUntil=Math.Min(Clean(S.careActionUntil),S.activeSeconds+3);
            S.lastInteraction=Math.Min(Clean(S.lastInteraction),S.activeSeconds);
            if(double.IsNaN(S.lastPet)||double.IsInfinity(S.lastPet))S.lastPet=-100;
            if(double.IsNaN(S.lastPlay)||double.IsInfinity(S.lastPlay))S.lastPlay=-100;
            S.lastPet=Math.Min(S.lastPet,S.activeSeconds);S.lastPlay=Math.Min(S.lastPlay,S.activeSeconds);
            S.restRemaining=Clean(S.restRemaining,30);S.returnGiftUtc=Clean(S.returnGiftUtc,253402300799);
            RepairTapProgress();
            RepairActivities();
            RepairMandarins();
            // Older profiles kept only the latest run. A second run implies the first finished.
            S.activityCompleted|=S.activity!=null&&S.activity.complete||S.activitySerial>1;
            RepairSurprises();
            // Do not count a currency conversion as newly earned coins or replay old reward receipts.
            S.coins=Clean(S.coins+25.0*S.stars);S.stars=0;
        }
        // Read-only guidance: purchases made out of order count, and no tutorial reward is paid.
        public int FirstSessionStep=>!S.starter?(S.cares>0||S.careTutorial>0?1:0):S.bed==0?2:
            S.tapPower+S.tapMultiplier+S.tapBonus==0?3:!S.activityCompleted&&!(S.activity!=null&&S.activity.complete)&&S.activitySerial<=1?4:5;
        public int Stage {get{int n=1;while(n<Growth.Length && S.growth>=Growth[n])n++;return n;}}
        public double StageFraction=>Stage==StageCount?1:(S.growth-Growth[Stage-1])/(Growth[Stage]-Growth[Stage-1]);
        // Nine finite gifts at 25/50/75% of stages 2–4. Old profiles can claim earned gifts too.
        public static double GrowthGiftAt(int index){int stage=1+index/3;return Math.Ceiling(Growth[stage]+(Growth[stage+1]-Growth[stage])*(index%3+1)/4.0);}
        int PendingGrowthMask {get{int mask=0;for(int i=0;i<9;i++)if(S.growth>=GrowthGiftAt(i)&&(S.growthGiftMask&(1<<i))==0)mask|=1<<i;return mask;}}
        public int PendingGrowthGifts {get{int count=0,mask=PendingGrowthMask;for(int i=0;i<9;i++)if((mask&(1<<i))!=0)count++;return count;}}
        public double GrowthGiftCoins {get{double coins=0;int mask=PendingGrowthMask;for(int i=0;i<9;i++)if((mask&(1<<i))!=0)coins+=i<3?50:i<6?125:425;return coins;}}
        public double NextGrowthGift {get{for(int i=0;i<9;i++)if(S.growth<GrowthGiftAt(i))return GrowthGiftAt(i);return 0;}}
        public bool ClaimGrowthGifts(){int mask=PendingGrowthMask;if(mask==0)return false;double coins=GrowthGiftCoins;S.growthGiftMask|=mask;Earn(coins);return true;}
        public static IdleForm Form(string id){foreach(var f in Forms)if(f.id==id)return f;return null;}
        public int FormArt=>Form(S.form)?.art??-1;
        double OutfitBonus(int slot){var i=IdleCatalog.Find(S.equipped[slot==1&&CapyCompleteSets.IsSet(S.equipped[0])?0:slot]);return i==null?0:i.bonus;}
        public double BaseCareValue=>(CareBase[Stage-1]+S.bed*.25+S.tapPower)*(1+S.tapMultiplier*.1)*(1+OutfitBonus(0)+OutfitBonus(2)+(FormArt==2?.08:FormArt==5?.06:0));
        double PassiveBonus=>1+OutfitBonus(1)+OutfitBonus(2)+(FormArt==0?.07:FormArt==4||FormArt==5?.06:0);
        public double BasePassive=>Rates[S.bed]*PassiveBonus;
        public double BedIncomeGain=>S.bed<8?(Rates[S.bed+1]-Rates[S.bed])*PassiveBonus*(Happy?1.05:1):0;
        public bool Happy=>S.fullness>70+1e-8&&S.comfort>70+1e-8&&S.mood>70+1e-8;
        public double CareMultiplier=>S.careBuffUntil>S.activeSeconds+1e-8?1.2:Happy?1.1:1;
        public double CareValue=>BaseCareValue*CareMultiplier*(SurpriseBuffLeft>1e-8?1.1:1);
        public double Passive=>BasePassive*(Happy?1.05:1);
        public double ActionWait=>Math.Max(0,S.careActionUntil-S.activeSeconds);
        public double Need(int index)=>index==0?S.fullness:index==1?S.comfort:S.mood;
        public double LastAbsence {get;private set;}
        public bool ReturnGift {get;private set;}
        public double BedPrice=>S.bed<8?BedPrices[S.bed]:0;
        public int BedStage=>S.bed<8?BedStages[S.bed]:StageCount;
        public bool CanBed=>CanBuyBed();
        public bool CanBuyBed(bool mandarins=false)=>S.bed<8&&Stage>=BedStage&&CanPay(BedPrice,mandarins);
        public double FeedWait=>Math.Max(0,8-(S.activeSeconds-S.lastFeed));
        public double RollWait=>Math.Max(0,60-(S.activeSeconds-S.lastRoll));
        public int PityLimit=>S.forms.Count==0?12:67;
        public void Tick(double dt){
            if(double.IsNaN(dt)||double.IsInfinity(dt)||dt<=0)return;
            dt=Math.Min(dt,86400);
            while(dt>1e-8&&S.autoRemaining>1e-8){
                double step=Math.Min(dt,Math.Min(S.autoRemaining,1-S.autoPhase));
                TickCore(step);dt-=step;S.autoRemaining=Math.Max(0,S.autoRemaining-step);S.autoPhase+=step;
                if(S.autoPhase>=1-1e-8){S.autoPhase=0;Earn(CareValue);}
            }
            if(S.autoRemaining<=1e-8){S.autoRemaining=0;S.autoPhase=0;}
            if(dt>0)TickCore(dt);
        }
        void TickCore(double dt){
            // At most two analytic segments: remaining rest, then ordinary decay.
            double rest=S.resting?Math.Min(dt,S.restRemaining):0;
            if(rest>0){TickNeeds(rest,true);S.restRemaining=Math.Max(0,S.restRemaining-rest);}
            if(dt>rest)TickNeeds(dt-rest,false);
            S.activeSeconds+=dt;
        }
        void TickNeeds(double dt,bool rest){
            double a=-.5/60,b=-.3/60+(rest?1.0/3:0),c=-.4/60+(rest?1.0/3:0);
            double from=0,to=dt;
            HappyInterval(S.fullness,a,ref from,ref to);HappyInterval(S.comfort,b,ref from,ref to);HappyInterval(S.mood,c,ref from,ref to);
            Earn(BasePassive*(dt+.05*Math.Max(0,to-from)));
            S.fullness=Clean(S.fullness+a*dt,100);S.comfort=Clean(S.comfort+b*dt,100);S.mood=Clean(S.mood+c*dt,100);
        }
        static void HappyInterval(double value,double slope,ref double from,ref double to){
            double crossing=(70-value)/slope;
            if(slope>0)from=Math.Max(from,crossing);else to=Math.Min(to,crossing);
        }
        public void Wake(){S.resting=false;S.restRemaining=0;S.lastInteraction=S.activeSeconds;}
        public double LastTapEarned {get;private set;}
        public bool Care(){if(S.activeSeconds-S.lastCare<.5-1e-8)return false;Wake();S.lastCare=S.activeSeconds;S.cares++;S.careTutorial=Math.Max(1,S.careTutorial);S.tapCombo=(S.tapCombo+1)%10;LastTapEarned=ManualCareValue*(S.tapCombo==0?1+S.tapBonus*.5:1);Earn(LastTapEarned);return true;}
        // Effects never count as growth feeds or roll a form. Runtime buttons use PurchaseCare.
        public static int CarePrice(int action){switch(action){case 0:case 3:return 5;case 1:return 20;case 2:return 15;case 4:case 5:return 10;default:return -1;}}
        public bool CanCareAction(int action)=>action>=0&&action<=5&&ActionWait<=1e-8&&!(action==3&&S.activeSeconds-S.lastPet<10)&&!(action==5&&S.resting);
        public bool PurchaseCare(int action,bool mandarins=false){
            int price=CarePrice(action);if(!CanCareAction(action)||!CanPay(price,mandarins))return false;
            // No asynchronous work between revalidation, debit and the deterministic effect.
            if(!Pay(price,mandarins))return false;return CareAction(action);
        }
        public bool CareAction(int action){
            if(action<0||action>5||ActionWait>1e-8||action==3&&S.activeSeconds-S.lastPet<10)return false;
            Wake();S.careActionUntil=S.activeSeconds+(action==1?2.4:action==2?2.5:action==0?1.8:1.2);
            double before=action==0?S.fullness:action==1||action==4?S.comfort:S.mood;
            switch(action){
                case 0:S.fullness=Clean(S.fullness+25,100);break;
                case 1:S.comfort=Clean(S.comfort+40,100);S.mood=Clean(S.mood+5,100);break;
                case 2:S.mood=Clean(S.mood+30,100);if(S.activeSeconds-S.lastPlay>=60){S.comfort=Math.Max(0,S.comfort-2);S.lastPlay=S.activeSeconds;}break;
                case 3:S.mood=Clean(S.mood+8,100);S.lastPet=S.activeSeconds;break;
                case 4:S.comfort=Clean(S.comfort+15,100);S.mood=Clean(S.mood+5,100);break;
                case 5:S.resting=true;S.restRemaining=30;break;
            }
            if((action==1||action==2)&&before<70)S.careBuffUntil=S.activeSeconds+30;
            if(action==1||action==2)S.careTutorial=3;
            M.careActions=Math.Min(1000000000,M.careActions+1);
            return true;
        }
        void MealCare(int index){
            double before=S.fullness;S.fullness=Clean(S.fullness+MealFullness(index),100);S.mood=Clean(S.mood+5,100);
            if(before<70)S.careBuffUntil=S.activeSeconds+30;
            S.careTutorial=Math.Max(2,S.careTutorial);Wake();
        }
        void Earn(double value){S.coins=Math.Min(1e12,S.coins+value);S.totalCoins=Math.Min(1e12,S.totalCoins+value);}
        public bool BuyBed(bool mandarins=false){if(!CanBuyBed(mandarins)||!Pay(BedPrice,mandarins))return false;S.bed++;return true;}
        public bool Starter(){if(S.starter)return false;S.starter=true;S.growth+=6;S.feeds++;S.lastFeed=S.activeSeconds;MealCare(-1);return true;}
        public int MealFullness(int index)=>index==-1?30:index==PremiumMeal?60:index>=0&&index<Foods.Length?Foods[index].fullness:0;
        double BaseMealGrowth(int index){if(index!=PremiumMeal&&(index<0||index>=Foods.Length))return 0;double growth=index==PremiumMeal?240:Foods[index].growth;
            return growth*(1+(FormArt==3?.05:FormArt==6&&index!=PremiumMeal&&Foods[index].fruit?.08:0)+(index==FeaturedFood?.1:0));}
        public double MealGrowth(int index){double growth=BaseMealGrowth(index);return growth+MandarinGrowthBonus(growth);}
        public bool Feed(int index,out string newForm,bool mandarins=false){
            newForm=null;if(FeedWait>1e-8)return false;
            if(index==PremiumMeal){if(S.premiumFood<=0 || Stage<3)return false;S.premiumFood--;}
            else {if(index<0||index>=Foods.Length)return false;var food=Foods[index];if(Stage<food.stage||!Pay(food.price,mandarins))return false;}
            double gained=MealGrowth(index);
            if(M.growthCharges>0&&M.growthStage==Stage){M.growthLeft=Math.Max(0,M.growthLeft-MandarinGrowthBonus(BaseMealGrowth(index)));M.growthCharges--;}
            S.growth+=gained;S.feeds++;S.lastFeed=S.activeSeconds;MealCare(index);
            if(M.growthStage!=Stage){M.growthCharges=0;M.growthLeft=0;}
            if(Stage>=3 && RollWait<=1e-8 && S.forms.Count<Forms.Length){
                S.lastRoll=S.activeSeconds;bool success=Next()<.02 || S.pity>=PityLimit-1;
                if(success){var left=new List<IdleForm>();foreach(var f in Forms)if(!S.forms.Contains(f.id))left.Add(f);
                    newForm=left[Math.Min(left.Count-1,(int)(Next()*left.Count))].id;S.forms.Add(newForm);S.form=newForm;S.pity=0;
                }else S.pity++;
            }return true;
        }
        double Next(){uint x=S.randomState;x^=x<<13;x^=x>>17;x^=x<<5;S.randomState=x;return x/4294967296.0;}
        public double Arrive(double utc){
            ReturnGift=false;LastAbsence=0;
            utc=Clean(utc,253402300799);if(utc<=S.lastUtc)return 0;
            LastAbsence=S.lastUtc<=0?0:utc-S.lastUtc;S.lastUtc=utc;
            double award=Math.Min(14400,LastAbsence)*BasePassive*(Happy?1.05:1)*(FormArt==1?1.1:1);Earn(award);
            if(LastAbsence>=3600){
                double loss=LastAbsence>86400?15:LastAbsence>=14400?10:5;
                S.fullness=Math.Max(50,S.fullness-loss);S.comfort=Math.Max(50,S.comfort-loss);S.mood=Math.Max(50,S.mood-loss);
            }
            if(LastAbsence>86400&&utc-S.returnGiftUtc>86400){Earn(25);S.returnGiftUtc=utc;ReturnGift=true;}
            if(LastAbsence>1){S.careBuffUntil=0;S.careActionUntil=0;Wake();}
            return award;
        }
        public void Stamp(double utc){if(utc>S.lastUtc)S.lastUtc=utc;}
        public void Grant(string id){if(IdleCatalog.Find(id)!=null&&!S.owned.Contains(id))S.owned.Add(id);}
        public bool Purchase(string id,bool mandarins=false){var i=IdleCatalog.Find(id);if(i==null)return false;
            if(!S.owned.Contains(id)){if(i.TreeOnly || i.RewardDay>0 || Stage<i.stage || !Pay(i.price,mandarins))return false;Grant(id);}
            S.equipped[i.slot]=id;
            if(i.IsSet)S.equipped[1]="";
            // Fur colour and a complete outfit are independent equipment slots.
            return true;
        }
        public bool SelectForm(string id){if(id!=""&&!S.forms.Contains(id))return false;S.form=id;return true;}
        static bool ValidDate(string date,out DateTime parsed)=>DateTime.TryParseExact(date,"yyyy-MM-dd",System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.None,out parsed);
        public bool RefreshDay(string date){RefreshMandarins(date);if(!ValidDate(date,out _)||string.CompareOrdinal(date,S.eventDate)<=0)return false;S.eventDate=date;return true;}
        public int FeaturedFood {get{
            if(!ValidDate(S.eventDate,out var day))return -1;
            int count=0;foreach(var f in Foods)if(f.stage<=Stage)count++;
            int selected=(int)(day.Ticks/TimeSpan.TicksPerDay%count);
            for(int n=0;n<Foods.Length;n++)if(Foods[n].stage<=Stage&&selected--==0)return n;
            return 0;
        }}
        public int VisitorKind=>ValidDate(S.eventDate,out var day)?(int)(day.Ticks/TimeSpan.TicksPerDay%3):0;
        public string VisitorName=>new[]{"Лучик","Плюшка","Тихоня"}[VisitorKind];
        public bool CanVisit=>S.feeds>=3&&ValidDate(S.eventDate,out _)&&string.CompareOrdinal(S.visitorDate,S.eventDate)<0;
        public double VisitorReward=>VisitorGifts[Stage-1];
        public bool WelcomeVisitor(){if(!CanVisit)return false;S.visitorDate=S.eventDate;Earn(VisitorReward);return true;}
        public void GrantDailyMilestones(){if(S.dailyCount>=3)Grant("firefly_garden");if(S.dailyCount>=7)Grant("set_dawn");}
        public bool ClaimDaily(string utcDate){
            if(S.feeds==0 || !DateTime.TryParseExact(utcDate,"yyyy-MM-dd",System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.None,out var parsed) || string.CompareOrdinal(S.dailyDate,utcDate)>=0)return false;
            S.dailyDate=utcDate;int day=S.dailyCount++%7;Earn(new[]{25,50,100,150,250,400,675}[day]);if(day==6)S.premiumFood++;GrantDailyMilestones();return true;
        }
        public int QuestType=>S.quest%5;
        public int QuestGoal=>QuestType==0?10+(S.quest/5)*100:QuestType==1?3+(S.quest/5)*15:QuestType==2?Math.Min(8,1+S.quest/5):QuestType==3?Math.Min(52,5+S.quest/5*4):StageFromLegacy(Math.Min(9,3+S.quest/5));
        public int QuestValue=>QuestType==0?S.cares:QuestType==1?S.feeds:QuestType==2?S.bed:QuestType==3?S.owned.Count:Stage;
        public bool QuestDone=>S.quest<40 && QuestValue>=QuestGoal;
        public string QuestName=>S.quest>=40?"Все поручения выполнены":new[]{"Погладь капибару","Накорми капибару","Улучши подстилку","Собери предметы","Достигни стадии"}[QuestType];
        public double QuestReward=>Math.Min(1000,20+S.quest*25)*(FormArt==7?1.1:1)+25;
        public bool ClaimQuest(){if(!QuestDone)return false;Earn(QuestReward);S.quest++;S.surpriseTickets=Math.Min(100,S.surpriseTickets+1);return true;}
    }
}



