SELECT Ad, Fiyat, Tarih, Saat FROM GOSTERI WHERE Fiyat > 220 ORDER BY Fiyat DESC;

SELECT H.HayvanKod, H.Ad AS Hayvan_Adi, H.Irk, E.Ad AS Egitmen_Adi 
FROM HAYVAN AS H INNER JOIN EGITMEN AS E ON H.KimlikNo = E.KimlikNo;

SELECT AlanNo, Adres, OturmaKapasitesi FROM GOSTERI_ALANI WHERE OturmaKapasitesi > 400;