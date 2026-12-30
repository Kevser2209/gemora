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
| Faz 5.6 — VFX ve animasyon cilası | Tamamlandı | — |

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

Bir seviyede birden fazla hedef olabilir. Sonuç, animasyonlar, özel taş zincirleri ve kaskadlar bittikten sonra verilir. Son hamlede hedefler tamamlanırsa kazanma önceliklidir. Won veya Lost durumunda girdi kilitlenir.

Yıldızlar yalnızca kazanılan seviyede, skor eşiklerine göre 1, 2 veya 3 olarak hesaplanır. İlerleme yerel ve sürümlü kaydedilir. Tekrar oynanınca en iyi skor ve yıldız düşmez.

### İlk 10 seviye

Bu değerler geçici dengelemedir. Hamle, hedef ve yıldız eşikleri Faz 5 ve sonraki dengeleme turlarında değişebilir.

| Seviye | Hamle | Hedef | Geçici yıldız eşikleri |
|---|---|---|---|
| 1 | 30 | 500 puan | 500 / 900 / 1400 |
| 2 | 28 | 20 kırmızı | 400 / 800 / 1200 |
| 3 | 28 | 20 mavi + 15 yeşil | 500 / 900 / 1400 |
| 4 | 26 | 1500 puan | 1500 / 2200 / 3000 |
| 5 | 25 | 30 mor + 20 sarı | 600 / 1100 / 1700 |
| 6 | 25 | 2500 puan | 2500 / 3400 / 4500 |
| 7 | 24 | 3 Magic Rocket aktivasyonu | 700 / 1200 / 1800 |
| 8 | 24 | 3 Arcane Bomb aktivasyonu | 800 / 1400 / 2100 |
| 9 | 22 | 2 Royal Orb aktivasyonu | 900 / 1500 / 2300 |
| 10 | 25 | 4000 puan + 35 kırmızı | 4000 / 5200 / 6800 |

Tüm seviyeler mevcut 6 taş rengiyle uyumludur. Seviye 5 mor ve sarı kullanır; bu renkler palette vardır.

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
13. `Assets/Scenes/Gameplay.unity` sahnesinde Play Mode’a girin.

Oyun içi HUD Türkçedir. Seviye, hamle, skor, hedef, yıldız, Tekrar Oyna ve Sonraki Bölüm Canvas üzerinde gösterilir.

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

Faz 4 kapanışında doğrulanan sonuç: 67/67. Faz 5.1 sonrası doğrulanan sonuç: 73/73. Faz 5.2 sonrası doğrulanan sonuç: 81/81. Faz 5.2A.1 sonrası kullanıcı tarafından doğrulanan sonuç: 105/105. Faz 5.2A.2 sonrası kullanıcı tarafından doğrulanan sonuç: 109/109. Faz 5.3 sonrası kullanıcı tarafından doğrulanan sonuç: 115/115. Faz 5.4 sonrası kullanıcı tarafından doğrulanan sonuç: 130/130. Faz 5.5 sonrası kullanıcı tarafından doğrulanan sonuç: 141/141. Faz 5.6 sonrası kullanıcı tarafından doğrulanan sonuç: 149/149. `Library_UniformScaleFitsContentAndPreservesAspect` sprite tuval oranı ile görünür içerik oranını ayırarak geçer. `DevelopmentTestMode_DoesNotAlterProductionSave` mevcut üretim kaydından bağımsız çalışır ve test sonunda PlayerPrefs yedeğini geri yükler.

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

## Faz 5.4 Türkçe oynanış HUD

HUD `Canvas` + TextMeshPro kullanır. Referans çözünürlük 1080x1920’dir. Üst panel Gemora, bölüm, kalan hamle, skor, en yüksek skor ve yıldız eşiğini gösterir. Alt panel hedefleri mevcut taş, buz ve özel taş sprite’ları ile gösterir. Tamamlanan hedef onay işareti alır. Can ve ayar için yer ayrılmıştır; sahte can veya çalışmayan ayar düğmesi yoktur. Kazanma ve kaybetme ekranları Faz 5.5 sonuç panellerini kullanır.

Seviye asset adları ve kimlikleri değişmez. Görünen adlar `GameLocalization` üzerinden Türkçeleştirilir.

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

## Faz 5 kalan görsel tasarım gereksinimleri

- İsteğe bağlı özel HUD çerçeve artwork’ü

## Bilinen sınırlar

- Geçici OnGUI HUD kapatılmıştır; buz testi editör menüsünden başlar.
- Geliştirme modunda **Tekrar Oyna** mevcut Frozen Tile test seviyesi `9001` akışını yeniden başlatır. Üretim seviyelerinde aynı bölüm yeniden yüklenir. Bu davranış final inceleme maddesidir.
- Karıştırma animasyonsuzdur.
- Manuel deadlock senaryosu Faz 3 kapanışında ayrıca doğrulanmadı; otomatik shuffle testleri geçti.
- İlk 10 seviyenin skor, hamle ve yıldız eşikleri geçici dengeleme değerleridir.
