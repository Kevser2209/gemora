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
| Faz 5.1 — Gem görsel entegrasyonu | Tamamlandı | Bu commit |
| Faz 5.2 — Görsel tasarım ve UI | Başlamadı | — |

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
- Mevcut ve yeni EditMode testleri kullanıcı tarafından çalıştırıldı ve geçti
- Console: 0 hata, 0 uyarı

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
6. `Assets/Scenes/Gameplay.unity` sahnesinde Play Mode’a girin.

Geçici HUD seviye, hamle, skor, hedef ilerlemesi, Restart ve Next Level gösterir.

Phase 4 setup tamamlandı. `Assets/ScriptableObjects/Levels` altında `Level_01`–`Level_10` ve `LevelCatalog.asset` vardır. `Gameplay` sahnesindeki `GameManager` bu kataloga bağlıdır.

Phase 5.1 setup tamamlandı. Sprite import ayarları Single, 100 PPU, Full Rect, Center pivot, max size 512 ve sıkıştırmasızdır. `Gem.prefab` `GemVisualLibrary` referansına ve `Visual` child’ına sahiptir.

## Testler

Unity Test Runner:

**Window > General > Test Runner > EditMode > Run All**

Faz 4 kapanışında doğrulanan sonuç: 67/67. Faz 5.1 ile görsel eşleme, havuz sıfırlama ve collider bağımsızlığı testleri eklendi. Kullanıcı mevcut ve yeni EditMode testlerinin geçtiğini doğruladı.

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

## Faz 5 kalan görsel tasarım gereksinimleri

Bu maddeler Faz 5.1 sonrasına aittir:

- Profesyonel mobil UI
- Geçici Debug HUD’un değiştirilmesi
- Arka plan, tahta ve HUD görsellerinin entegrasyonu

## Bilinen sınırlar

- Final arayüz henüz yok; HUD, arka plan ve tahta görselleri sonraki Faz 5 işlerine aittir.
- Debug HUD `OnGUI` kullanır.
- Karıştırma animasyonsuzdur.
- Manuel deadlock senaryosu Faz 3 kapanışında ayrıca doğrulanmadı; otomatik shuffle testleri geçti.
- İlk 10 seviyenin skor, hamle ve yıldız eşikleri geçici dengeleme değerleridir.
