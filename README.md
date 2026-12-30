# GEMORA

Enchanted Kingdom temalı, mobil dikey Match-3 prototipi.

- Unity: 6000.7.1f1
- Render: URP 2D
- Girdi: New Input System
- Yönelim: Portrait 1080x1920
- Tahta: 8x8, 6 taş rengi

## Durum

| Faz | Durum | Commit |
|---|---|---|
| Faz 1 — Denetim ve yedek | Tamamlandı | `7976810` baseline |
| Faz 2 — Mimari, mobil girdi, VFX, testler | Tamamlandı | `92537f3` |
| Faz 3 — Özel taşlar, skor, ipucu, deadlock | Tamamlandı | `cb064d4` |
| Faz 4 — Seviye, hedef, yıldız, ilerleme | Tamamlandı | `f6f0967` + seviye asset entegrasyonu |
| Faz 5.1 — Gem görsel entegrasyonu | Tamamlandı | `f5e5023` |
| Faz 5.2 — Mystic Crystal tahta | Tamamlandı | `93526c4` |
| Faz 5.2A.1 — Frozen Tile engelleri | Tamamlandı | — |
| Faz 5.2A.2 — Frozen Tile görselleri | Tamamlandı | `d6736ba` |
| Faz 5.3 — Enchanted Kingdom arka plan | Tamamlandı | `413af1b` |
| Faz 5.4 — Türkçe oynanış HUD | Tamamlandı | `414a2ba` |
| Faz 5.5 — Sonuç ekranları | Tamamlandı | `6c7e01a` |
| Faz 5.6 — VFX ve animasyon cilası | Tamamlandı | `a710d28` |
| Faz 5.7 — Ses ve müzik | Tamamlandı | `d3a011f` |
| Faz 6 — Ana menü ve krallık haritası | Tamamlandı | `1108e87` |
| Faz 7 — Ayarlar paneli ve kalıcı tercihler | Tamamlandı | `b56e2d7` |
| Faz 7.1 — Ayarlar görsel cilası | Tamamlandı | `b56e2d7` |
| Faz 8.1 — Sürüm engeli düzeltmeleri | Tamamlandı | `0500fc3` |
| Faz 8.2 — Uygulama kimliği ve ikon | Tamamlandı | — |

Faz 4 kullanıcı doğrulaması:

- Unity derlemesi başarılı
- EditMode testleri: 67/67
- Console: 0 hata, 0 uyarı
- Kazanma, kaybetme, hedef ilerlemesi, yıldız, Restart, Next Level ve ilerleme kaydı doğrulandı
- Phase 4 setup sonrası `Level_01`–`Level_10` ve `LevelCatalog` oluşturuldu
- `Gameplay` sahnesindeki Level Catalog bağlantısı doğrulandı
- Kurulum sonrası EditMode testleri yeniden çalıştırıldı: 67/67

Faz 5.1 kullanıcı doğrulaması:

- 6 normal ve 4 özel taş görseli tahtada doğru göründü
- Seçim, takas, eşleşme, düşme ve kaskad çalıştı
- Skor, hamle ve object pooling doğrulandı
- Collider düzeltmesinden sonra taşlar mouse/touch girdisine yanıt verdi
- EditMode testleri: 73/73
- Console: 0 hata, 0 uyarı

Faz 5.2 kullanıcı doğrulaması:

- Tahta görselleri doğru göründü
- Çerçeve ve karolar hizalıydı
- Taşlar girdi ve harekete doğru yanıt verdi
- EditMode testleri: 81/81
- Console: 0 hata, 0 uyarı

Faz 5.2A.1 kullanıcı doğrulaması:

- Frozen tile geliştirme testi çalıştı
- Normal oynanış geri yüklenebildi
- EditMode testleri: 105/105

Faz 5.2A.2 kullanıcı doğrulaması:

- Altı yeni sade taş sprite’ı doğru göründü
- Normal oynanış, eşleşme ve seviye ilerlemesi çalıştı
- Üç buz dayanıklılık sprite’ı doğru göründü
- Buz hasarı, shard efektleri ve kırılan buz görsellerinin kalkması doğrulandı
- ClearIce hedefi doğru güncellendi
- Frozen tile geliştirme testi çalıştı; normal oynanış geri yüklenebildi
- Geliştirme modu üretim kayıt verisini değiştirmedi
- EditMode testleri: 109/109
- Console: 0 hata, 0 uyarı

Faz 5.3 kullanıcı doğrulaması:

- Background setup başarıyla tamamlandı
- Enchanted Kingdom arka planı doğru göründü
- Tahta ve taşlar görünür kaldı
- Oynanış doğru çalıştı
- EditMode testleri: 115/115
- Failed: 0, Skipped: 0

Faz 5.4 kullanıcı doğrulaması:

- Unity EditMode testleri: 130/130
- Failed: 0, Skipped: 0
- Manuel oynanış doğru çalıştı
- Türkçe HUD onaylandı

Faz 5.5 kullanıcı doğrulaması:

- Zafer ve yenilgi ekranları görsel olarak onaylandı
- Metin, yıldız, skor ve düğme hizası onaylandı
- Hedef ilerlemesi doğru değerleri gösterdi
- Sonraki bölüm geçişi ve manuel oynanış çalıştı
- Unity EditMode testleri: 141/141
- Failed: 0, Skipped: 0

Faz 5.6 kullanıcı doğrulaması:

- Phase 5.6 setup başarıyla tamamlandı
- VFX, animasyon ve oynanış geri bildirimi doğrulandı
- Unity EditMode testleri: 149/149
- Failed: 0, Skipped: 0

Faz 5.7 kullanıcı doğrulaması:

- Arka plan müziği ve ses efektleri onaylandı
- Metalik çınlama giderildi
- Unity EditMode testleri: 158/158
- Failed: 0, Skipped: 0

Faz 6 kullanıcı doğrulaması:

- Ana menü ve krallık haritası doğrulandı
- Unity EditMode testleri: 171/171
- Failed: 0, Skipped: 0

Faz 7 kullanıcı doğrulaması:

- EditMode testleri: 185/185
- Ayarlar paneli, ses, dil, kayıt ve yaşam döngüsü doğrulandı
- Console: 0 hata, 0 uyarı

Faz 7.1 kullanıcı doğrulaması:

- Ayarlar paneli görseli onaylandı
- Tüm düğmeler ve ayar işlevleri doğrulandı
- Unity EditMode testleri: 189/189
- Failed: 0, Skipped: 0
- Console: 0 hata, 0 uyarı

Faz 8.1 kullanıcı doğrulaması:

- Unity EditMode testleri: 193/193
- Failed: 0, Skipped: 0
- Ana menü müziği, sahne geçişinde müzik sürekliliği ve oynanış sesleri doğrulandı
- Oynanış ana menü düğmesi doğrulandı
- Kayıtlı ilerleme ve tercihler korundu
- Console: 0 hata, 0 uyarı

Faz 8.2 kullanıcı doğrulaması:

- Unity EditMode testleri: 198/198
- Failed: 0, Skipped: 0
- Uygulama kimliği ve 8 Standalone ikon yuvası doğrulandı
- Özgün ikon SHA256 korundu
- Kayıtlı ilerleme ve tercihler korundu
- Console: 0 hata, 0 uyarı

## Faz 8.2 uygulama kimliği ve ikon

Onaylanan kimlik:

- Product Name: `Gemora`
- Company Name: `Kevser Unaldi`
- Android / iOS / Standalone ID: `com.kevserunaldi.gemora`
- Version: `1.0.0`
- Android Version Code: `1`
- iOS Build Number: `1`
- Orientation: Portrait
- Minimum Android SDK: `26`

Özgün ikon `Assets/Art/AppIcon/app_icon.png` değiştirilmedi. SHA256: `56ea0c1781bef64f1f286443fa37c349b622eb1493dd53f53d04977d8ca034c4`. Kaynak 1254x1254 RGB, alfa yok, köşeler siyah.

Üretilen kopyalar `Assets/Art/AppIcon/Generated` altındadır:

- `app_icon_ios_1024.png` — 1024x1024 opak, siyah köşeler doldurulmuş
- `app_icon_default_1024.png` — varsayılan ikon
- `app_icon_android_legacy_512.png` — şeffaf köşeli legacy ikon
- `app_icon_android_adaptive_bg_432.png` — opak adaptive arka plan
- `app_icon_android_adaptive_fg_432.png` — güvenli bölgede adaptive ön plan

Kurulum menüsü: **Gemora > Phase 8.2 > Apply Identity And Icons**

Varsayılan ikon yuvası ve Unity’nin bildirdiği tüm Standalone yuvaları `app_icon_default_1024.png` kopyasına bağlanır. Standalone için yuva sayısı ve boyutlar `PlayerSettings.GetIconSizes` ile okunur. Android ve iOS derleme modülleri kurulu değildir. `m_BuildTargetPlatformIcons` boş bırakıldı. Platform ikon yuvalarının Unity tarafından doldurulması modül kurulumundan sonra doğrulanmalıdır. Mobil derleme yapılmadı.

Şirket adı değişince Editor PlayerPrefs yolu `unity.DefaultCompany.Gemora` yerine `unity.Kevser Unaldi.Gemora` olur. Mevcut kayıt silinmedi. Eski plist korundu ve yeni yola kopyalandı.

## Oynanış

Geçerli takas eşleşme üretir. Geçersiz takas geri alınır. Eşleşmeler temizlenir, taşlar düşer, boşluklar dolar ve kaskad devam eder.

Özel taşlar:

- Magic Rocket: düz 4’lü eşleşmeden oluşur. Yatay roket satır, dikey roket sütun temizler.
- Arcane Bomb: L veya T eşleşmeden oluşur. Başlangıç alanı 3x3’tür.
- Royal Orb: düz 5+ eşleşmeden oluşur. Seçilen rengin tüm taşlarını temizler.

Üretim önceliği: 5+ Royal Orb, L/T Bomb, 4 Rocket. Aynı kümede tek özel taş üretilir. Takas edilen hücre kümedeyse o hücre tercih edilir.

## Kombinasyonlar

| Kombinasyon | Etki |
|---|---|
| Rocket + Rocket | Hedefte tam satır + tam sütun |
| Rocket + Bomb | Hedefte 3 satır + 3 sütun |
| Bomb + Bomb | Hedefte 5x5 |
| Royal Orb + Rocket | Partner rengindeki taşlar rokete dönüşür ve patlar |
| Royal Orb + Bomb | Partner rengindeki taşlar bombaya dönüşür ve patlar |
| Royal Orb + Royal Orb | Tüm tahta temizlenir |

Her özel taş bir çözümleme dalgasında yalnızca bir kez aktive olur.

## Seviye, hedef ve ilerleme

Seviyeler `Assets/ScriptableObjects/Levels` altındaki ScriptableObject `LevelData` asset’leri ile tanımlanır. `LevelCatalog` bu 10 seviyeyi sırayla referanslar. Katalog yoksa oyun `DefaultLevelLibrary` yedeğini kullanır.

Hedef türleri:

- ReachScore
- CollectColor
- ActivateSpecialGem
- ClearIce

Üretimdeki 10 seviye buz hedefi kullanmaz. `ClearIce` buz geliştirme testi ve kural katmanı içindir.

Bir seviyede birden fazla hedef olabilir. Sonuç, animasyonlar, özel taş zincirleri ve kaskadlar bittikten sonra verilir. Son hamlede hedefler tamamlanırsa kazanma önceliklidir. Won veya Lost durumunda girdi kilitlenir.

Yıldızlar yalnızca kazanılan seviyede, skor eşiklerine göre 1, 2 veya 3 olarak hesaplanır. İlerleme yerel ve sürümlü kaydedilir. Tekrar oynanınca en iyi skor ve yıldız düşmez.

### Üretim seviyeleri

Üretim kataloğu 10 seviyedir. Kimlikler `1`–`10` arasındadır. Bu seviyelerde buz engeli yoktur.

| Seviye | Kimlik | Hamle | Hedef | Yıldız eşikleri |
|---|---|---|---|---|
| 1 | 1 | 30 | 500 puan | 500 / 900 / 1400 |
| 2 | 2 | 28 | 20 kırmızı | 400 / 800 / 1200 |
| 3 | 3 | 28 | 20 mavi + 15 yeşil | 500 / 900 / 1400 |
| 4 | 4 | 26 | 1500 puan | 1500 / 2200 / 3000 |
| 5 | 5 | 25 | 30 mor + 20 sarı | 600 / 1100 / 1700 |
| 6 | 6 | 25 | 2500 puan | 2500 / 3400 / 4500 |
| 7 | 7 | 24 | 3 Magic Rocket aktivasyonu | 700 / 1200 / 1800 |
| 8 | 8 | 24 | 3 Arcane Bomb aktivasyonu | 800 / 1400 / 2100 |
| 9 | 9 | 22 | 2 Royal Orb aktivasyonu | 900 / 1500 / 2300 |
| 10 | 10 | 25 | 4000 puan + 35 kırmızı | 4000 / 5200 / 6800 |

Tüm üretim seviyeleri mevcut 6 taş rengiyle uyumludur. Seviye 5 mor ve sarı kullanır; bu renkler palette vardır.

### Geliştirme seviyesi 9001

`FrozenTileTestLibrary` kimliği `9001` olan buz test seviyesini üretir. Bu seviye `LevelCatalog` içinde yoktur, ana menüde ve krallık haritasında görünmez, Continue/Play yolundan başlamaz. Editörde **Gemora > Phase 5.2A.1 > Start Frozen Tile Test** ile açılır. Geliştirme oturumu `Gemora.Progress` kaydını yazmaz.

## Skor ve hamle

- Temel skor: taş başına 10
- Combo çarpanı: kaskad indeksi
- Roket +40, bomba +70, orb +120; bonus da combo ile çarpılır
- Başlangıç hamlesi seviyeden gelir
- Geçerli oyuncu hamlesi 1 hak düşürür
- Geçersiz takas, kaskad ve otomatik karıştırma ek hamle düşürmez
- Hamle 0 olduğunda sonuç, kaskad ve özel taş zinciri bittikten sonra verilir
- Son hamlede hedefler tamamlanırsa kazanma önceliklidir

## İpucu ve deadlock

- 5 saniye işlem olmazsa geçerli bir hamle ipucu gösterilir
- Oyuncu etkileşimi ipucunu hemen kapatır
- Tahta oturduktan sonra geçerli hamle yoksa karıştırma yapılır
- Karıştırma mevcut taşları koruyarak eşleşmesiz ve en az bir hamleli tahta üretir
- Deneme sayısı sınırlıdır; başarısız karıştırma başarı olarak raporlanmaz

## Mimari

Saf kurallar `Assets/Scripts/Core` altındadır:

- `BoardModel`, `MatchDetector`, `BoardGenerator`
- `SpecialMatchAnalyzer`, `SpecialEffectResolver`
- `ScoreModel`, `ValidMoveFinder`, `BoardShuffler`
- `LevelDefinition`, `ObjectiveTracker`, `LevelSession`
- `StarCalculator`, `ProgressSaveService`

`BoardManager` çözümleme, animasyon ve havuzu yönetir. `GameManager` seviye akışını yönetir. Görsel katman skor kurallarından ayrıdır.

Faz 5.1 görselleri `Assets/ScriptableObjects/Visuals/GemVisualLibrary.asset` üzerinden bağlanır. Normal taşlar renk tipine, özel taşlar `SpecialGemType` değerine göre sprite alır. Kristal ölçeği `Gem` kökünden ayrı `Visual` child üzerinde uygulanır. `CircleCollider2D` kökte kalır; böylece görsel sığdırma tıklama alanını küçültmez.

## Kurulum

1. Projeyi Unity 6000.7.1f1 ile açın.
2. Gerekirse **Gemora > Phase 2 > Setup Scene And Prefabs**
3. Gerekirse **Gemora > Phase 3 > Setup Scene**
4. **Gemora > Phase 4 > Setup Scene**
5. **Gemora > Phase 5.1 > Setup Gem Visuals**
6. **Gemora > Phase 5.2 > Setup Board Visuals**
7. **Gemora > Phase 5.2A.1 > Setup Frozen Tile Test**
8. **Gemora > Phase 5.2A.2 > Setup Frozen Tile Visuals**
9. **Gemora > Phase 5.3 > Setup Background**
10. **Gemora > Phase 5.4 > Setup Gameplay HUD**
11. **Gemora > Phase 5.5 > Setup Result Screens**
12. **Gemora > Phase 5.6 > Setup Visual Effects**
13. **Gemora > Phase 5.7 > Setup Audio**
14. **Gemora > Phase 6 > Setup Main Menu and Level Map**
15. **Gemora > Phase 7 > Setup Settings Panel**
16. `Assets/Scenes/MainMenu.unity` sahnesini açıp Play Mode’a girin.

Oyun içi HUD Türkçe ve İngilizce destekler. Seviye, hamle, skor, hedef, yıldız, Tekrar Oyna ve Sonraki Bölüm Canvas üzerinde gösterilir.

Phase 4 setup tamamlandı. `Assets/ScriptableObjects/Levels` altında `Level_01`–`Level_10` ve `LevelCatalog.asset` vardır. `Gameplay` sahnesindeki `GameManager` bu kataloga bağlıdır.

Phase 5.1 setup tamamlandı. Sprite import ayarları Single, 100 PPU, Full Rect, Center pivot, max size 512 ve sıkıştırmasızdır. `Gem.prefab` `GemVisualLibrary` referansına ve `Visual` child’ına sahiptir.

Phase 5.2 setup tamamlandı. Tahta sprite import ayarları Single, 100 PPU, Full Rect, Center pivot, max size 2048 ve sıkıştırmasızdır. `BoardVisualLibrary.asset` dört tahta sprite’ını referanslar. `Gameplay` sahnesindeki `BoardManager` üzerinde tek bir `BoardVisualRenderer` vardır. Backplate, dama düzenindeki karolar ve altın çerçeve gerçek tahta boyutuna göre kurulur. Hücre boyutu 0.6, taş konumları ve collider davranışı değişmez.

Phase 5.2A.1 frozen tile testi üretim katalogundan ayrıdır. Play Mode’da **Gemora > Phase 5.2A.1 > Start Frozen Tile Test** ile başlar, **Restore Normal Gameplay** ile üretim akışına döner. Bu test üretim kayıt verisini yazmaz.

Phase 5.2A.2 setup, buz PNG’lerini Single Sprite olarak içe aktarır, alfa sınırlarını PNG baytlarından ölçer, `ObstacleVisualLibrary` eşlemesini ve `Gameplay` sahnesindeki ice shard referansını günceller. Ölçüm sonrası dokular yeniden okunamaz kalır. Setup Play Mode sırasında çalışmaz.

Phase 5.3 setup, `background_enchanted_kingdom.png` dosyasını Single Sprite olarak içe aktarır, `Gameplay` sahnesinde tek bir `EnchantedKingdomBackground` nesnesi oluşturur ve sprite’ı atar. Setup Play Mode sırasında çalışmaz. Kamera boyutu ve tahta konumu değişmez.

Phase 5.4 setup, Screen Space Overlay Canvas, güvenli alan, `GameplayHud` ve EventSystem oluşturur. Geçici OnGUI HUD kapatılır. Setup Play Mode sırasında çalışmaz. Aynı menü tekrar çalışınca kopya Canvas oluşmaz.

Phase 5.5 setup, sonuç paneli PNG’lerini UI sprite olarak içe aktarır, zafer ve yenilgi ekranlarını `GameplayHud` üzerine bağlar ve sahneyi kaydeder. Setup Play Mode sırasında çalışmaz. Aynı menü tekrar çalışınca kopya sonuç paneli oluşmaz. Orijinal `victory_panel.png` ve `defeat_panel.png` dosyaları değiştirilmez.

Phase 5.6 setup, `Gameplay` sahnesindeki `VisualEffectsController` referanslarını, buz shard sprite’ını ve isteğe bağlı `GemoraVfxOverlay` nesnesini bağlar. Setup Play Mode sırasında çalışmaz. Aynı menü tekrar çalışınca kopya efekt denetleyicisi oluşmaz. Kamera boyutu ve tahta konumu değişmez.

## Testler

Unity Test Runner:

**Window > General > Test Runner > EditMode > Run All**

Son kullanıcı tarafından doğrulanan EditMode sonucu responsive yerleşim kapanışında **207/207** idi. Failed: 0, Skipped: 0.

EditMode testleri `GamePrefs` bellek deposunu kullanır. `Gemora.Progress`, `Gemora.Language` ve `Gemora.Audio.*` üretim PlayerPrefs anahtarları test sırasında yazılmaz. Üretim çalışma zamanı aynı anahtarlarla PlayerPrefs kullanmaya devam eder.

`Library_UniformScaleFitsContentAndPreservesAspect` sprite tuval oranı ile görünür içerik oranını ayırarak geçer. `DevelopmentTestMode_DoesNotAlterProductionSave` üretim kaydını değiştirmez.

## Faz 5.1 gem görselleri

Normal taşlar:

- `Assets/Art/Gems/gem_red.png`
- `Assets/Art/Gems/gem_blue.png`
- `Assets/Art/Gems/gem_green.png`
- `Assets/Art/Gems/gem_yellow.png`
- `Assets/Art/Gems/gem_purple.png`
- `Assets/Art/Gems/gem_orange.png`

Özel taşlar:

- `Assets/Art/SpecialGems/rocket_horizontal.png`
- `Assets/Art/SpecialGems/rocket_vertical.png`
- `Assets/Art/SpecialGems/arcane_bomb.png`
- `Assets/Art/SpecialGems/royal_orb.png`

Görünür boyut, PNG tuvali yerine alfa içerik sınırına göre hesaplanır. Sarı ve turuncu taşlar renk ve silüet ile ayrılır. SpriteRenderer tint uygulanmaz.

## Faz 5.2A.1 frozen tile

Buz, taş örneğine değil tahta koordinatına aittir. Geçerli eşleşme veya özel taş etkisi aynı çözümleme dalgasında bir hücreye en fazla bir kat hasar verir. `ClearIce` yalnızca tamamen kırılan buz hücrelerini sayar.

## Faz 5.2A.2 frozen tile görselleri

- `Assets/Art/Obstacles/ice_layer_1.png`
- `Assets/Art/Obstacles/ice_layer_2.png`
- `Assets/Art/Obstacles/ice_layer_3.png`
- `Assets/Art/Obstacles/ice_shard.png`

Kalan dayanıklılık sprite eşlemesi: 3 → `ice_layer_3`, 2 → `ice_layer_2`, 1 → `ice_layer_1`, 0 → görsel kaldırılır. Buz taşların üstünde, yarı saydam çizilir; taş renkleri ve şekilleri görünür kalır. Her geçerli vuruş sprite’ı hemen günceller ve `ice_shard` ile kısa bir kırılma efekti oynatır. Tam kırılma daha büyük ve daha uzun bir shard efekti kullanır. Buz görselleri collider taşımaz ve girdiyi kesmez.

## Faz 5.3 Enchanted Kingdom arka plan

- `Assets/Art/Backgrounds/background_enchanted_kingdom.png`

Arka plan 1024x1536 pikseldir. `BackgroundRenderer` görüntüyü orthographic kameranın tüm görüş alanına cover ölçeklemesiyle yerleştirir; en-boy oranı korunur, gerekirse merkezden kırpılır. Sorting order `-100` değerindedir. Nesnede collider yoktur. 9:16, 9:19.5 ve 9:20 dikey oranlar desteklenir.

Oynanış kamerası `BoardCameraFitter` ile cihaz en-boy oranına, güvenli alana ve üst/alt HUD yüksekliğine göre sığdırılır. Sığdırma, sprite’ların şeffaf kenarları yerine görünen altın çerçeve genişliğini kullanır. Dikey alan yettiğinde çerçeve ekran genişliğinin yaklaşık %90–91’ini kaplar. 8x8 hücreler ve görünen çerçevenin tamamı ekranda kalır. Hücre dünya konumları ve dokunma collider hizası değişmez.

Responsive yerleşim kullanıcı doğrulaması:

- EditMode testleri: 207/207
- Failed: 0, Skipped: 0
- iPhone 12 Pro Game View doğrulandı
- Güncel iOS derlemesi fiziksel iPhone’a kuruldu
- Görünen tahta çerçevesi ekran genişliğinin yaklaşık %90–91’ini kapladı
- 64 hücre ve altın çerçevenin tamamı görünür kaldı
- HUD kenar boşlukları, tahta konumu, dokunma ve oynanış doğrulandı

## Faz 5.4 oynanış HUD ve dil

HUD `Canvas` + TextMeshPro kullanır. Referans çözünürlük 1080x1920’dir. Üst panel ve alt hedef paneli her iki yanda `HudLayout.BarHorizontalMargin` kadar içeri alınır. Üst panel Gemora, bölüm, kalan hamle, skor, en yüksek skor ve yıldız eşiğini gösterir. Alt panel hedefleri mevcut taş, buz ve özel taş sprite’ları ile gösterir. Tamamlanan hedef onay işareti alır. Can ve ayar için yer ayrılmıştır; sahte can veya çalışmayan ayar düğmesi yoktur. Kazanma ve kaybetme ekranları Faz 5.5 sonuç panellerini kullanır. Oynanıştaki ana menü düğmesi `home_button_ui.png` sprite’ını `GameplayHud` üzerinde serileştirilmiş olarak kullanır.

Seviye asset adları ve kimlikleri değişmez. Arayüz `GameLocalization` üzerinden Türkçe ve İngilizce destekler. Varsayılan dil Türkçedir. Seçim `Gemora.Language` anahtarında saklanır.

## Faz 5.2 tahta görselleri

- `Assets/Art/Board/board_backplate.png`
- `Assets/Art/Board/board_frame.png`
- `Assets/Art/Board/board_tile.png`
- `Assets/Art/Board/board_tile_alt.png`

Görünür boyut, PNG tuvali yerine alfa içerik sınırına göre hesaplanır. Çerçeve açıklığı oynanabilir hücrelerin dışında kalacak şekilde ölçeklenir. Dekoratif nesnelere collider eklenmez.

## Faz 5.5 sonuç ekranları

- `Assets/Art/UI/Results/victory_panel.png`
- `Assets/Art/UI/Results/defeat_panel.png`
- `Assets/Art/UI/Results/defeat_panel_transparent.png`

Zafer ekranı `victory_panel.png` kullanır; kazanılan yıldızları, skoru ve en yüksek skoru gösterir. Yenilgi ekranı şeffaf UI kopyasını kullanır; gerçek hedef ilerlemesini gösterir. Metinler artwork üzerindeki şerit, ayırıcı ve iç çerçeveye göre normalize yerleşir. **Sonraki Bölüm** birincil altın düğmedir. Orijinal yenilgi PNG’si RGB ve dama zeminlidir; şeffaf kopya yalnızca UI için üretilmiştir. Sonuç açıkken tahta girdisi kilitlenir. Son seviyede **Sonraki Bölüm** gizlenir. Sahte can, ödül veya satın alma yoktur.

## Faz 5.6 VFX ve animasyon cilası

Mevcut `VisualEffectsController`, `PooledParticleEffect`, `ObjectPool` ve buz shard efektleri korunur. Normal taş yok oluşları taş rengine göre parçacık üretir. Seçili taş hafif bir parıltı alır. Takas yumuşak kalır; düşüş hızlanır ve inişte kısa bir sekme oynar. Geçersiz takas taşları yerinde sallar, hamle düşürmez.

Özel taş efektleri:

- Magic Rocket: yönlü ışık izi
- Arcane Bomb: mor patlama ve şok dalgası
- Royal Orb: renkli enerji ışınları
- Özel taş kombinasyonları birleşik patlama kullanır
- Frozen Tile buz vuruş ve kırılma efektleri aynı kalır

Kaskad geri bildirimi Türkçe etiketler kullanır: 2. dalga **Harika!**, 3. dalga **Muhteşem!**, 4+ dalga **İnanılmaz!** Zaferde altın konfeti ve kazanılan yıldızlarda kıvılcım oynar. Yenilgi geçişi kısa ve düşük yoğunlukludur. Efekt nesneleri collider taşımaz, havuzdan yeniden kullanılır ve Restart veya bölüm geçişinde temizlenir. Oynanış girdisi efektlerin bitmesini beklemez.

## Faz 5.7 ses ve müzik

Ses dosyaları `Tools/generate_audio.py` betiğiyle üretilir. Betik başlığı osilatör, zarf ve filtrelenmiş gürültü kullanıldığını, harici örnek, kayıt veya telifli melodi kullanılmadığını yazar. WAV dosyaları `Assets/Audio` altındadır. `AudioLibrary.asset` klipleri referanslar. `MainMenu`, `LevelMap` ve `Gameplay` sahnelerindeki `GemoraAudioManager` bu kütüphaneye bağlıdır. Kalıcı `AudioManager` sahne geçişinde kütüphaneyi korur. Çalışma zamanı klipleri `AssetDatabase` ile yüklemez. Yeniden üretmek için:

```bash
python3 Tools/generate_audio.py
```

Müzik ve efekt kanalları ayrıdır. `AudioManager` tek örnektir, `AudioSource` havuzunu yeniden kullanır ve sahne geçişinde yaşar. Varsayılan müzik seviyesi `0.42`, efekt seviyesi `0.72` değerindedir. Ses tercihleri `Gemora.Audio.*` PlayerPrefs anahtarlarında saklanır; `Gemora.Progress` kaydı değişmez. HUD yeniden tasarlanmamıştır. Ayar API’leri `SetMusicVolume`, `SetSfxVolume`, `SetMusicMuted` ve `SetSfxMuted` metodlarıdır.

Kurulum menüsü: **Gemora > Phase 5.7 > Setup Audio**

### Üretilen varlıklar

| Dosya | Kaynak | SHA256 |
|---|---|---|
| `Assets/Audio/Music/enchanted_kingdom_loop.wav` | Özgün prosedürel döngü | `642d6d65fa44ab0b7b1f365cc8d6573e735df9b1d3de09896c22095ed8a68346` |
| `Assets/Audio/SFX/gem_select.wav` | Özgün prosedürel SFX | `b42cabb568b6e31bfe8fb15919fd7c7bf67f31a6d974e655881b5a841ef4c895` |
| `Assets/Audio/SFX/gem_swap.wav` | Özgün prosedürel SFX | `1d4b99fd435c29e130465545fd8b2db54a2e6ad36781655c45f3d419c8f3270a` |
| `Assets/Audio/SFX/invalid_swap.wav` | Özgün prosedürel SFX | `cec0c8ade9bd3c2b40c886f058c6ec9ba62fb485b619ff8d939cf1561a2cbb39` |
| `Assets/Audio/SFX/gem_match.wav` | Özgün prosedürel SFX | `3b534873d82b1525e23adbd8cf8d37ffb0113d0e9bda5e37263fe746261532d0` |
| `Assets/Audio/SFX/magic_rocket.wav` | Özgün prosedürel SFX | `544212a76c6023aa27f1d3a49be6a914db46d60b3f69a13c0219d172fe80b95e` |
| `Assets/Audio/SFX/arcane_bomb.wav` | Özgün prosedürel SFX | `b12f6c818e18196cc2f2cffb071c5a0ec2b2174793fefd892f286409fcc0a8fc` |
| `Assets/Audio/SFX/royal_orb.wav` | Özgün prosedürel SFX | `23fcc910e2abe5b2758b40e828d249d8b7954b156f33d1ed11be10fa4c061f12` |
| `Assets/Audio/SFX/special_combo.wav` | Özgün prosedürel SFX | `d4e8ac00f144895acd5c687036bffa73fdb7c66af28250049d54fd592ad4ca55` |
| `Assets/Audio/SFX/cascade.wav` | Özgün prosedürel SFX | `e9ec7b12161aca9971cb7163456975d5eb0aa9df49132d454e32ca879e172343` |
| `Assets/Audio/SFX/frozen_tile.wav` | Özgün prosedürel SFX | `5364bb203698b8043093907757d35bdc4049d170f0161fbcdcdb052bd1f36ea3` |
| `Assets/Audio/SFX/victory.wav` | Özgün prosedürel SFX | `e621528854e2811a6ebd1861fb4e45aaee020ac68648f6223a04b07ddca3326d` |
| `Assets/Audio/SFX/defeat.wav` | Özgün prosedürel SFX | `dc6ee01cb2f396b2f4c12b021a955063498d4067ab03d00f4fca8229065114c2` |
| `Assets/Audio/SFX/ui_click.wav` | Özgün prosedürel SFX | `9dea96f85b0421570fb4c71f760a06d4177863af6bb670c6ddbe9d58c90bc698` |

Müzik 32 saniyelik stereo döngüdür; uçlar çapraz geçişle birleştirilir. Efektler mono ve kısadır. Mobil içe aktarma: efektler Decompress On Load + ADPCM, müzik Compressed In Memory + Vorbis.

## Faz 6 ana menü ve krallık haritası

Üretim açılış sahnesi `MainMenu` olur. **OYNA** kayıtlı ilerlemedeki en son açılmış üretim seviyesini başlatır; yeni oyuncu seviye 1’e girer. **SEVİYELER** krallık haritasını açar. Harita 10 düğümü `level_map_background.png` üzerindeki yola normalize konumlarla yerleştirir. Kilitli seviyeler başlatılamaz; kilitli düğümlerde seviye numarası kilit simgesinin altında, taş kaidede okunur. Tamamlanan seviyeler yeniden oynanabilir. Yıldızlar `ProgressSaveService` kaydından okunur ve toplam `0 / 30` biçiminde, mevcut altın yıldız görseliyle gösterilir. Geliştirme seviyesi `9001` menüde ve haritada yer almaz. `LevelNodeView` kendi dosyasında durur; harita sahnesi bu betiğe GUID ile bağlanır.

Ayarlar düğmesi `MenuSettingsHook` olayını yayınlar. Faz 7 paneli bu olayı dinleyerek açılır.

Orijinal menü PNG’leri değiştirilmedi. Logo, düğme ve düğüm görsellerinde kroma saçakları bulunduğu için şeffaf UI kopyaları üretildi:

- `Assets/Art/UI/MainMenu/gemora_logo_ui.png`
- `Assets/Art/UI/MainMenu/menu_button_ui.png`
- `Assets/Art/UI/MainMenu/level_node_ui.png`
- `Assets/Art/UI/MainMenu/level_node_locked_ui.png`
- `Assets/Art/UI/MainMenu/settings_button_ui.png`
- `Assets/Art/UI/MainMenu/home_button_ui.png`

Arka planlar cover ölçeklemesiyle en-boy oranını korur. Canvas Scaler referansı 1080x1920’dir. Güvenli alan `HudSafeArea` ile uygulanır.

Kurulum menüsü: **Gemora > Phase 6 > Setup Main Menu and Level Map**

Bu kurulum `MainMenu` ve `LevelMap` sahnelerini oluşturur, tekrar çalışınca kopya üretmez ve Build Settings sırasını `MainMenu`, `LevelMap`, `Gameplay` yapar. Eksik düğüm betiklerini onarır, logoyu Edit Mode’da görünür bırakır ve yerleşimi yeniden uygular. `Packages` değişmez. Gerekli tek ProjectSettings değişikliği sahne listesidir.

### Özgün menü görselleri

| Dosya | SHA256 |
|---|---|
| `Assets/Art/UI/MainMenu/main_menu_background.png` | `7ed942e3eda87f8ebaefffe23b6c916fa8b4dfd04429868ba4ed24da7b44d3a5` |
| `Assets/Art/UI/MainMenu/gemora_logo.png` | `32e603863ebf13e6e6683beb0b35727e5bc9387512fa5e13cc2efe74558f8f7d` |
| `Assets/Art/UI/MainMenu/level_map_background.png` | `647083d17f1b95f325ca195371aa5ede52456c9b2f12a94547f96d8d415a758a` |
| `Assets/Art/UI/MainMenu/menu_button.png` | `ee80de0ab8c9ace911126e29571dc62a8cb8f20d14820000242bbefef84cbec9` |
| `Assets/Art/UI/MainMenu/level_node.png` | `87cbfd23890d7ea07bf7748e1cf35c685d7ca8477252296bb3b59c3356a58181` |
| `Assets/Art/UI/MainMenu/level_node_locked.png` | `66260dcf4eda4514690196bcf1b6fe23ea896fc20bd066073e0e0aa708d2ff1a` |
| `Assets/Art/UI/MainMenu/settings_button.png` | `cf6b0017986160a496afd4e7c39147d30d43527c71596115d66a785427beff60` |
| `Assets/Art/UI/MainMenu/home_button.png` | `853ed98b2213e42c2f7dc09c8383d1cf0209c305ad47094e2ace854d96ce076a` |

## Faz 7 ayarlar paneli ve kalıcı tercihler

Ana menüdeki ayarlar düğmesi mevcut `MenuSettingsHook` üzerinden modal ayarlar panelini açar. Panel müzik ve ses efektlerini bağımsız yönetir; varsayılanlar müzik `%42`, efekt `%72` kalır. Sessize alma önceki seviyeyi korur ve müziği yeniden başlatmaz. Tercihler mevcut `Gemora.Audio.*` anahtarlarına yazılır. Dil `GameLocalization` üzerinden Türkçe varsayılanıyla `Gemora.Language` anahtarında saklanır. Dil değişince ana menü, harita, HUD, sonuç ekranı ve ayarlar paneli yeniden başlatmadan güncellenir. Sürüm etiketi `Application.version` değerini kullanır. İlerleme kaydı `Gemora.Progress` değişmez.

Kurulum menüsü: **Gemora > Phase 7 > Setup Settings Panel**

Bu kurulum `MainMenu` sahnesine tek bir ayarlar paneli ekler ve tekrar çalışınca kopya üretmez. `Packages` ve ilgisiz ProjectSettings değişmez.

## Faz 7.1 ayarlar görsel cilası

Ayarlar paneli `Assets/Art/UI/Settings/settings_panel.png` özgün görselini kullanır. Özgün PNG korunur. Dış zemin temizlenmiş şeffaf UI kopyası `Assets/Art/UI/Settings/settings_panel_ui.png` dosyasındadır. Başlık üst plakette, kapatma düğmesi görseldeki X üzerinde, TAMAM alt plakette, sürüm etiketi onun altındadır. Müzik ve efekt kaydırıcıları mor iz, altın dolgu, mücevher tutamaç, yüzde etiketi ve ayrı sessize alma düğmesi kullanır. Seçili dil altın ile vurgulanır. Panel en-boy oranını ve güvenli alanı korur.

Kurulum menüsü yine **Gemora > Phase 7 > Setup Settings Panel** olur. Kurulum ayar görsellerini içe aktarır ve paneli yeni yerleşimle yeniden kurar.

## Faz 8.1 sürüm engeli düzeltmeleri

- `AudioLibrary` üç üretim sahnesine bağlandı.
- Kalıcı ses yöneticisi kütüphanesi olmayan kopyadan kütüphaneyi devralır.
- Oynanış ana menü düğmesi sprite’ı sahneye serileştirildi.
- EditMode testleri bellek deposu kullanır.
- Kullanılmayan Unity 2D şablon varlıkları kaldırıldı: `Assets/TutorialInfo`, `Assets/Readme.asset`, `Assets/Settings/Lit2DSceneTemplate.scenetemplate`, `Assets/Settings/Scenes/URP2DSceneTemplate.unity`.
- Paketler ve `ProjectSettings` değiştirilmedi.

## Görsel ve ses kaynağı

Depodaki oynanış, menü, sonuç ve ayar PNG’leri `Assets/Art` altındadır. Özgün dosyalar korunur. Şeffaf UI kopyaları `_ui` veya `_transparent` sonekiyle ayrı dosyalardır. Bu görsellerin üretim yöntemi ve üçüncü taraf lisansları depoda ayrıca belgelenmemiştir. Bu README bir sahiplik veya lisans iddiası eklemez.

Ses üretimi `Tools/generate_audio.py` ile yapılır. Betik kendi başlığında prosedürel sentez kullandığını yazar.

## Üçüncü taraf bildirimleri

- **Liberation Sans.** `Assets/TextMesh Pro/Fonts/LiberationSans.ttf` ve türevi TMP varlıkları. Lisans metni `Assets/TextMesh Pro/Fonts/LiberationSans - OFL.txt` dosyasındadır. Dosya, yazı tipinin SIL Open Font License 1.1 ile dağıtıldığını ve Google Corporation ile Red Hat, Inc. telif bildirimlerini içerir. OFL, yazılımla birlikte dağıtımda telif bildirimi ve lisans metninin bulunmasını ister.
- **TextMesh Pro / Unity paketleri.** `Packages/manifest.json` içindeki Unity paketleri Unity’nin kendi lisans koşullarına tabidir. Bu README o paket lisanslarını yeniden yazmaz.
- Proje için ayrı bir `LICENSE` dosyası yoktur.

## Mobil doku denetimi

İçe aktarma ayarları bu fazda değiştirilmedi. Android ve iOS geçersiz kılmalarında `textureCompression: 0` duruyor. Tahmini bellek, içe aktarılan boyutta sıkıştırmasız RGBA32 içindir.

En büyük dokular yaklaşık 6 MiB:

- `gemora_logo.png` / `gemora_logo_ui.png` 1774x887
- `level_map_background.png` ve `main_menu_background.png` 941x1672
- `level_node*.png`, sonuç panelleri, ayar panelleri, buz katmanları, tahta karoları yaklaşık 6 MiB
- `menu_button.png` / `menu_button_ui.png` 2172x724, max 2048 sonrası yaklaşık 5.34 MiB
- taş ve özel taşlar max 512 ile yaklaşık 0.67–1.00 MiB

38 PNG’nin tamamı aynı anda yüklenirse kaba toplam yaklaşık 176.25 MiB olur. Özgün + UI kopyası çiftleri bu toplamı yükseltir; sahneler UI kopyalarını kullanır.

Öneri, henüz uygulanmadı: Android için UI ve arka planlarda ASTC 6x6 veya 4x4, taşlarda ASTC 4x4; iOS için ASTC. Görsel kalite cihaz üzerinde doğrulanmadan sıkıştırma açılmamalıdır.

## Bilinen sınırlar

- Son doğrulanmış EditMode sonucu 207/207’dir. Failed: 0, Skipped: 0.
- Güncel iOS derlemesi fiziksel iPhone’da kuruldu ve responsive tahta yerleşimi doğrulandı.
- Android derlemesi bu kapanışta doğrulanmadı.
- Varsayılan ve 8 Standalone ikon yuvası bağlandı. Android/iOS platform ikon yuvaları ilgili Build Support olmadan tamamlanmış sayılmaz.
- `ProjectSettings` içinde `cloudProjectId` ve `organizationId` duruyor. Unity Connect kapalıdır. Herkese açık depo öncesi bu kimliklerin temizlenmesi onay ister.
- Ayarlar paneli ana menüden açılır. Oynanış HUD’unda ayrı bir ayarlar düğmesi yoktur.
- Harita düğüm konumları artwork yoluna göre yerleştirildi; farklı cihaz oranlarında ek görsel kontrol gerekebilir.
- Geliştirme buz testi editör menüsünden başlar. Üretim **Tekrar Oyna** gerçek mevcut üretim seviyesini yeniden yükler.
- Karıştırma animasyonsuzdur.
- Manuel deadlock senaryosu Faz 3 kapanışında ayrıca doğrulanmadı; otomatik shuffle testleri geçti.
- Doku sıkıştırması henüz açılmadı.
