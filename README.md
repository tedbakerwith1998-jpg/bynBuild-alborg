# البرج — مشروع Unity كامل

لعبة موبايل بضغطة واحدة: قطعة بتتحرك يمين وشمال، تضغط في الوقت المناسب فتنزل فوق اللي قبلها، والجزء اللي برّه بيتقطع وبيقع. كل ما تعلّى، السرعة بتزيد والقطعة بتبقى أضيق.

المشروع كامل وجاهز للبناء، ومفيهوش أي ملفات مشاهد أو رسومات مرفوعة، عشان مفيش حاجة تتكسر عند أول فتح: كل الرسم بيتعمل بالكود وقت التشغيل.

## اللي جوه

| المسار | إيه ده |
| --- | --- |
| `Assets/Scripts/Game.cs` | اللعبة كلها: الحركة، النزول، القطع، الكاميرا، النقاط |
| `Assets/Scripts/Art.cs` | بيرسم المستطيلات المتدورة والخلفية بالكود |
| `Assets/Scripts/DigitRow.cs` | بيعرض الرقم من صور الأرقام |
| `Assets/Scripts/Boot.cs` | بيشغّل اللعبة من أي مشهد (حتى مشهد فاضي) |
| `Assets/Editor/BuildScript.cs` | بيبني الـ APK، وهو اللي GameCI بينادي عليه |
| `Assets/Resources/Text/*.png` | النصوص العربية جاهزة كصور |
| `.github/workflows/android.yml` | بناء تلقائي على GitHub (GameCI) |
| `preview/` | تصور تقريبي للشكل، مش سكرين شوت من Unity |

ليه النصوص صور؟ لأن Unity مش بيدعم تشكيل الحروف العربية في النص الديناميكي، فطبعت النصوص هنا بخط عربي سليم وحطيتها كصور. لو عايز تغيّر كلام، استبدل الصورة بنفس الاسم.

## خطوات البناء على GitHub (الطريق اللي اخترناه)

1. اعمل ريبو جديد على GitHub.
   - Public: دقايق البناء مجانية وغير محدودة.
   - Private: 2000 دقيقة شهرياً مجاناً، والبناء الواحد بياخد 30–45 دقيقة أول مرة (وبعدها أسرع مع الكاش).
2. ارفع محتويات الفولدر ده (مش الفولدر نفسه): `Assets`, `Packages`, `ProjectSettings`, `.github`, `.gitignore`, `README.md`.
3. نزّل Unity Hub، اعمل حساب Unity مجاني، وسجّل دخول.
4. فعّل ترخيص Personal: `Unity Hub` > `Preferences` > `Licenses` > `Add` > `Get a free personal license`.
5. هات ملف الترخيص `Unity_lic.ulf`:
   - Windows: `C:\ProgramData\Unity\Unity_lic.ulf`
   - Mac: `/Library/Application Support/Unity/Unity_lic.ulf`
   - Linux: `~/.local/share/unity3d/Unity/Unity_lic.ulf`
6. في الريبو: `Settings` > `Secrets and variables` > `Actions` > `New repository secret`، وضيف 3 أسرار:
   - `UNITY_LICENSE`: محتوى ملف `Unity_lic.ulf` كله نص
   - `UNITY_EMAIL`: إيميل حساب Unity
   - `UNITY_PASSWORD`: باسورد الحساب
7. `Actions` > `Build Android APK` > `Run workflow`.
8. بعد ما يخلص، نزّل الـ artifact اسمه `AlBorg-apk`، فك الضغط هتلاقي `AlBorg.apk`.
9. انقله للموبايل وثبّته (لازم تسمح بالتثبيت من مصدر غير معروف).

## البناء على جهازك (بديل)

1. Unity Hub > نزّل Unity **6000.3.30f1** + `Android Build Support` (ومعاه OpenJDK و Android SDK/NDK).
2. افتح فولدر المشروع من Hub.
3. من القائمة: `Tools` > `AlBorg` > `Build Android APK`. الـ APK هيطلع في `build/Android/AlBorg.apk`.
4. للتجربة السريعة: اضغط `Play` من أي مشهد، اللعبة بتبدأ لوحدها.

## تعديل اللعبة

- السرعة: `BaseSpeed` و `SpeedGain` في `Game.cs`.
- الألوان: دالة `Palette()` في `Game.cs`.
- صعوبة التطابق: `PerfectTolerance` و `MinWidth`.
- اسم التطبيق واسم الحزمة: في `BuildScript.ApplyPlayerSettings` (`com.mujtaba.alborg`).

## حاجات لازم تعرفها

- الـ APK موقّع بمفتاح debug. ينفع تجربه على موبايلك، لكن مش ينفع ترفعه على Play Store.
- المشروع مااتشغّلش ولا اتبنى على Unity هنا (مفيش محرر ولا رام كفاية على الجهاز اللي بشتغل عليه). اتأكدت إن كود C# سليم لغوياً بالكامل، لكن أول بناء حقيقي هيكون عندك.
- مفيش موسيقى ولا مؤثرات صوتية، ومفيش أيقونة مخصصة للتطبيق.
