INSERT INTO [EGITMEN] ([KimlikNo], [Ad], [Yas])
VALUES ('00000000001', 'Deniz Kaya', 31);
INSERT INTO [EGITMEN] ([KimlikNo], [Ad], [Yas])
VALUES ('00000000002', 'Ece Demir', 28);
INSERT INTO [EGITMEN] ([KimlikNo], [Ad], [Yas])
VALUES ('00000000003', 'Arda Yılmaz', 36);
INSERT INTO [EGITMEN] ([KimlikNo], [Ad], [Yas])
VALUES ('00000000004', 'Selin Aydın', 33);

INSERT INTO [GOSTERI] ([GosteriNo], [Ad], [Fiyat], [Tarih], [Saat])
VALUES (101, 'Kuşları Tanıyalım', 80, #12/07/2026#, #10:30:00#);
INSERT INTO [GOSTERI] ([GosteriNo], [Ad], [Fiyat], [Tarih], [Saat])
VALUES (102, 'Memelilerle Tanışma', 100, #12/07/2026#, #13:00:00#);
INSERT INTO [GOSTERI] ([GosteriNo], [Ad], [Fiyat], [Tarih], [Saat])
VALUES (103, 'Hayvan Beslenmesi', 90, #12/08/2026#, #11:00:00#);
INSERT INTO [GOSTERI] ([GosteriNo], [Ad], [Fiyat], [Tarih], [Saat])
VALUES (104, 'Hayvan Bakımı', 75, #12/08/2026#, #14:30:00#);

INSERT INTO [GOSTERI_ALANI] ([AlanNo], [Adres], [OturmaKapasitesi])
VALUES (1, 'Kuzey Alanı, A Bölümü', 120);
INSERT INTO [GOSTERI_ALANI] ([AlanNo], [Adres], [OturmaKapasitesi])
VALUES (2, 'Bahçe Alanı, B Bölümü', 80);
INSERT INTO [GOSTERI_ALANI] ([AlanNo], [Adres], [OturmaKapasitesi])
VALUES (3, 'Eğitim Alanı, C Bölümü', 60);

INSERT INTO [HAYVAN] ([HayvanKod], [Ad], [Irk], [Cinsiyet], [Yas], [KimlikNo])
VALUES ('H001', 'Mavi', 'Mavi-sarı ara', 'Dişi', 6, '00000000001');
INSERT INTO [HAYVAN] ([HayvanKod], [Ad], [Irk], [Cinsiyet], [Yas], [KimlikNo])
VALUES ('H002', 'Poyraz', 'Sultan papağanı', 'Erkek', 4, '00000000001');
INSERT INTO [HAYVAN] ([HayvanKod], [Ad], [Irk], [Cinsiyet], [Yas], [KimlikNo])
VALUES ('H003', 'Tarçın', 'Alpaka', 'Dişi', 5, '00000000002');
INSERT INTO [HAYVAN] ([HayvanKod], [Ad], [Irk], [Cinsiyet], [Yas], [KimlikNo])
VALUES ('H004', 'Çakıl', 'Shetland midillisi', 'Erkek', 8, '00000000003');
INSERT INTO [HAYVAN] ([HayvanKod], [Ad], [Irk], [Cinsiyet], [Yas], [KimlikNo])
VALUES ('H005', 'Zeytin', 'Hollanda lop tavşanı', 'Dişi', 3, '00000000004');
INSERT INTO [HAYVAN] ([HayvanKod], [Ad], [Irk], [Cinsiyet], [Yas], [KimlikNo])
VALUES ('H006', 'Fındık', 'Alpaka', 'Erkek', 4, '00000000002');

INSERT INTO [EGITMEN_TELEFON] ([KimlikNo], [TelefonNo])
VALUES ('00000000001', '00000000001');
INSERT INTO [EGITMEN_TELEFON] ([KimlikNo], [TelefonNo])
VALUES ('00000000001', '00000000002');
INSERT INTO [EGITMEN_TELEFON] ([KimlikNo], [TelefonNo])
VALUES ('00000000002', '00000000003');
INSERT INTO [EGITMEN_TELEFON] ([KimlikNo], [TelefonNo])
VALUES ('00000000003', '00000000004');
INSERT INTO [EGITMEN_TELEFON] ([KimlikNo], [TelefonNo])
VALUES ('00000000004', '00000000005');

INSERT INTO [HAYVAN_GOSTERI] ([HayvanKod], [GosteriNo])
VALUES ('H001', 101);
INSERT INTO [HAYVAN_GOSTERI] ([HayvanKod], [GosteriNo])
VALUES ('H002', 101);
INSERT INTO [HAYVAN_GOSTERI] ([HayvanKod], [GosteriNo])
VALUES ('H003', 102);
INSERT INTO [HAYVAN_GOSTERI] ([HayvanKod], [GosteriNo])
VALUES ('H004', 102);
INSERT INTO [HAYVAN_GOSTERI] ([HayvanKod], [GosteriNo])
VALUES ('H006', 102);
INSERT INTO [HAYVAN_GOSTERI] ([HayvanKod], [GosteriNo])
VALUES ('H001', 103);
INSERT INTO [HAYVAN_GOSTERI] ([HayvanKod], [GosteriNo])
VALUES ('H003', 103);
INSERT INTO [HAYVAN_GOSTERI] ([HayvanKod], [GosteriNo])
VALUES ('H005', 104);
INSERT INTO [HAYVAN_GOSTERI] ([HayvanKod], [GosteriNo])
VALUES ('H004', 104);

INSERT INTO [EGITMEN_GOSTERI] ([KimlikNo], [GosteriNo])
VALUES ('00000000001', 101);
INSERT INTO [EGITMEN_GOSTERI] ([KimlikNo], [GosteriNo])
VALUES ('00000000002', 102);
INSERT INTO [EGITMEN_GOSTERI] ([KimlikNo], [GosteriNo])
VALUES ('00000000003', 102);
INSERT INTO [EGITMEN_GOSTERI] ([KimlikNo], [GosteriNo])
VALUES ('00000000001', 103);
INSERT INTO [EGITMEN_GOSTERI] ([KimlikNo], [GosteriNo])
VALUES ('00000000002', 103);
INSERT INTO [EGITMEN_GOSTERI] ([KimlikNo], [GosteriNo])
VALUES ('00000000004', 104);
INSERT INTO [EGITMEN_GOSTERI] ([KimlikNo], [GosteriNo])
VALUES ('00000000003', 104);

INSERT INTO [GOSTERI_ALAN] ([GosteriNo], [AlanNo])
VALUES (101, 1);
INSERT INTO [GOSTERI_ALAN] ([GosteriNo], [AlanNo])
VALUES (102, 2);
INSERT INTO [GOSTERI_ALAN] ([GosteriNo], [AlanNo])
VALUES (103, 1);
INSERT INTO [GOSTERI_ALAN] ([GosteriNo], [AlanNo])
VALUES (103, 3);
INSERT INTO [GOSTERI_ALAN] ([GosteriNo], [AlanNo])
VALUES (104, 3);
