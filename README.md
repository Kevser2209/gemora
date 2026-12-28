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
| Faz 3 — Özel taşlar, skor, ipucu, deadlock | Tamamlandı | Bu commit |
| Faz 4 | Başlamadı | — |

Faz 3 kullanıcı doğrulaması:

- Unity derlemesi başarılı
- EditMode testleri: 50/50
- Console: 0 hata, 0 uyarı
- Play Mode regresyonu başarılı
- Otomatik karıştırma regresyon testleri başarılı
- Manuel deadlock senaryosu ayrıca doğrulanmadı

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

## Skor ve hamle

- Temel skor: taş başına 10
- Combo çarpanı: kaskad indeksi
- Roket +40, bomba +70, orb +120; bonus da combo ile çarpılır
- Başlangıç hamlesi: 30
- Geçerli oyuncu hamlesi 1 hak düşürür
- Geçersiz takas, kaskad ve otomatik karıştırma ek hamle düşürmez
- Hamle 0 olduğunda prototip oynanış devam eder; kazanma/kaybetme sonraki faza bırakıldı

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

`BoardManager` çözümleme, animasyon ve havuzu yönetir. Görsel katman skor kurallarından ayrıdır.

## Kurulum

1. Projeyi Unity 6000.7.1f1 ile açın.
2. Gerekirse **Gemora > Phase 2 > Setup Scene And Prefabs**
3. Gerekirse **Gemora > Phase 3 > Setup Scene**
4. `Assets/Scenes/Gameplay.unity` sahnesinde Play Mode’a girin.

Debug HUD sol üstte skor, combo ve kalan hamleyi gösterir. Özel taş görselleri geçicidir.

## Testler

Unity Test Runner:

**Window > General > Test Runner > EditMode > Run All**

Beklenen sonuç: 50/50.

## Bilinen sınırlar

- Final sanat ve arayüz henüz yok; Enchanted Kingdom görselleri sonraki fazlara aittir.
- Debug HUD `OnGUI` kullanır.
- Karıştırma animasyonsuzdur.
- Manuel deadlock senaryosu Faz 3 kapanışında ayrıca doğrulanmadı; otomatik shuffle testleri geçti.
- Seviye hedefi, kazanma/kaybetme ve kalıcı ilerleme henüz yok.
