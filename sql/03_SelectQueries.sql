-- 1. Bilet fiyati 80 TL uzerinde olan gosterileri fiyata gore azalan sirada listeler
SELECT Ad, Fiyat, Tarih, Saat
FROM GOSTERI
WHERE Fiyat > 80
ORDER BY Fiyat DESC;

-- 2. Her hayvanin bilgilerini sorumlu oldugu egitmenin adi ile birlikte listeler
SELECT H.HayvanKod, H.Ad AS Hayvan_Adi, H.Irk, E.Ad AS Egitmen_Adi
FROM HAYVAN AS H INNER JOIN EGITMEN AS E ON H.KimlikNo = E.KimlikNo
ORDER BY H.HayvanKod;

-- 3. Oturma kapasitesi 70 uzerinde olan gosteri alanlarini kapasiteye gore azalan sirada listeler
SELECT AlanNo, Adres, OturmaKapasitesi
FROM GOSTERI_ALANI
WHERE OturmaKapasitesi > 70
ORDER BY OturmaKapasitesi DESC;
