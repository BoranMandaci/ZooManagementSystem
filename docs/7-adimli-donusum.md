
# 7 Adımlı Dönüşüm Algoritması

Bu bölümde hayvanat bahçesi yönetim sisteminin ER
diyagramı, 7 adımlı dönüşüm algoritması kullanılarak
ilişkisel veri tabanı modeline dönüştürülmüştür.

## Adım 1: Güçlü Varlıkların Dönüştürülmesi

Her güçlü varlık için ayrı bir tablo oluşturulur.
Basit nitelikler tablonun sütunları olarak eklenir
ve birincil anahtarlar belirlenir.

- HAYVAN (**HayvanKod**, Ad, Irk, Cinsiyet, Yas)
- EGITMEN (**KimlikNo**, Ad, Yas)
- GOSTERI (**GosteriNo**, Ad, Fiyat, Tarih, Saat)
- GOSTERI_ALANI (**AlanNo**, Adres, OturmaKapasitesi)

TelefonNo çok değerli nitelik olduğundan bu adımda
tabloya eklenmemiştir.

## Adım 2: Zayıf Varlıkların Dönüştürülmesi

Zayıf varlıklar, bağlı oldukları güçlü varlığın
birincil anahtarı kullanılarak tabloya dönüştürülür.

Senaryoda zayıf varlık bulunmadığından bu adımda
herhangi bir işlem yapılmamıştır.

## Adım 3: 1:1 İlişkilerin Dönüştürülmesi

1:1 ilişkilerde bir varlığın birincil anahtarı,
diğer varlığın tablosuna benzersiz yabancı anahtar
olarak eklenebilir.

Senaryoda 1:1 ilişki bulunmadığından bu adımda
herhangi bir işlem yapılmamıştır.

## Adım 4: 1:N İlişkilerin Dönüştürülmesi

1 tarafındaki varlığın birincil anahtarı,
N tarafındaki tabloya yabancı anahtar olarak eklenir.

EGITMEN ve HAYVAN arasında 1:N EĞİTİR ilişkisi vardır.

EGITMEN tablosunun KimlikNo niteliği, HAYVAN
tablosuna yabancı anahtar olarak eklenmiştir.

- HAYVAN (**HayvanKod**, Ad, Irk, Cinsiyet, Yas, KimlikNo)

PK: HayvanKod
FK: KimlikNo -> EGITMEN(KimlikNo)

Her hayvanın bir eğitmeni olmak zorunda olduğundan
KimlikNo boş bırakılamaz (NOT NULL).

## Adım 5: M:N İlişkilerin Dönüştürülmesi

Her M:N ilişki için yeni bir ara tablo oluşturulur.
İlişkiye katılan varlıkların birincil anahtarları
bu tabloya yabancı anahtar olarak eklenir.

### Hayvan - Gösteri

- HAYVAN_GOSTERI (**HayvanKod, GosteriNo**)

PK: (HayvanKod, GosteriNo)
FK: HayvanKod -> HAYVAN(HayvanKod)
FK: GosteriNo -> GOSTERI(GosteriNo)

### Eğitmen - Gösteri

- EGITMEN_GOSTERI (**KimlikNo, GosteriNo**)

PK: (KimlikNo, GosteriNo)
FK: KimlikNo -> EGITMEN(KimlikNo)
FK: GosteriNo -> GOSTERI(GosteriNo)

### Gösteri - Gösteri Alanı

- GOSTERI_ALAN (**GosteriNo, AlanNo**)

PK: (GosteriNo, AlanNo)
FK: GosteriNo -> GOSTERI(GosteriNo)
FK: AlanNo -> GOSTERI_ALANI(AlanNo)

## Adım 6: Çok Değerli Niteliklerin Dönüştürülmesi

Her çok değerli nitelik için ayrı bir tablo oluşturulur.

EGITMEN varlığının TelefonNo niteliği çok değerlidir.

- EGITMEN_TELEFON (**KimlikNo, TelefonNo**)

PK: (KimlikNo, TelefonNo)
FK: KimlikNo -> EGITMEN(KimlikNo)

## Adım 7: Çoklu İlişkilerin Dönüştürülmesi

Üçlü ve daha yüksek dereceli ilişkiler için
ayrı bir tablo oluşturulur.

Hazırlanan ER modelinde üçlü veya daha yüksek
dereceli ilişki bulunmadığından bu adımda herhangi
bir işlem yapılmamıştır.

## Sonuç

7 adımlı dönüşüm algoritması sonucunda
toplam 8 tablo elde edilmiştir.
