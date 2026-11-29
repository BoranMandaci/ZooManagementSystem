-- 1. 101 numarali gosterinin bilet fiyatini 80 TL'den 95 TL'ye gunceller
UPDATE GOSTERI
SET Fiyat = 95
WHERE GosteriNo = 101;

-- 2. 1 numarali gosteri alaninin oturma kapasitesini 120'den 140'a gunceller
UPDATE GOSTERI_ALANI
SET OturmaKapasitesi = 140
WHERE AlanNo = 1;

-- 3. H003 kodlu hayvanin sorumlu egitmenini 00000000003 (Arda Yilmaz) olarak gunceller
UPDATE HAYVAN
SET KimlikNo = '00000000003'
WHERE HayvanKod = 'H003';
