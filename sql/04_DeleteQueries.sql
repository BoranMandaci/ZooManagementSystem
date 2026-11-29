-- 1. 103 numarali gosterinin 3 numarali alandaki planlamasini siler
DELETE FROM GOSTERI_ALAN
WHERE GosteriNo = 103 AND AlanNo = 3;

-- 2. 00000000001 kimlik numarali egitmenin ikinci telefon numarasini siler
DELETE FROM EGITMEN_TELEFON
WHERE KimlikNo = '00000000001' AND TelefonNo = '00000000002';

-- 3. H003 kodlu hayvanin 102 numarali gosterideki katilim kaydini siler
DELETE FROM HAYVAN_GOSTERI
WHERE HayvanKod = 'H003' AND GosteriNo = 102;
