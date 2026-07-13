-- Tüm çalışanlar için son 3 ay bordro verisi
-- Mevcut kayıtlar korunarak sadece eksik olanlar ekleniyor

-- ÇALIŞAN 3: Tarık Doğan (Güvenlik ve Koruma, 45000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(3, 'Mart 2026', 22, 45000, 0),
(3, 'Nisan 2026', 22, 47500, 2500),
(3, 'Mayıs 2026', 21, 45000, 0);

-- ÇALIŞAN 5: Ali Kaya (Bina Yönetimi, 29000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(5, 'Mart 2026', 22, 29000, 0),
(5, 'Nisan 2026', 21, 29000, 0),
(5, 'Mayıs 2026', 22, 30500, 1500);

-- ÇALIŞAN 6: Emre Demir (Yazılım, 95000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(6, 'Mart 2026', 22, 95000, 0),
(6, 'Nisan 2026', 22, 100000, 5000),
(6, 'Mayıs 2026', 22, 97000, 2000);

-- ÇALIŞAN 7: Kaan Yıldırım (Yazılım, 85000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(7, 'Mart 2026', 21, 85000, 0),
(7, 'Nisan 2026', 22, 88500, 3500),
(7, 'Mayıs 2026', 22, 85000, 0);

-- ÇALIŞAN 8: Selin Arslan (Yazılım, 75000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(8, 'Mart 2026', 22, 75000, 0),
(8, 'Nisan 2026', 22, 78000, 3000),
(8, 'Mayıs 2026', 20, 75000, 0);

-- ÇALIŞAN 9: Deniz Kurt (Yazılım, 70000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(9, 'Mart 2026', 22, 70000, 0),
(9, 'Nisan 2026', 22, 73000, 3000),
(9, 'Mayıs 2026', 22, 70000, 0);

-- ÇALIŞAN 10: Berk Yılmaz (Yazılım, 65000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(10, 'Mart 2026', 21, 65000, 0),
(10, 'Nisan 2026', 22, 67500, 2500),
(10, 'Mayıs 2026', 22, 65000, 0);

-- ÇALIŞAN 11: Özge Şahin (Yazılım, 60000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(11, 'Mart 2026', 22, 60000, 0),
(11, 'Nisan 2026', 22, 62000, 2000),
(11, 'Mayıs 2026', 22, 60000, 0);

-- ÇALIŞAN 12: Volkan Çelik (Yazılım, 55000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(12, 'Mart 2026', 22, 55000, 0),
(12, 'Nisan 2026', 22, 57000, 2000),
(12, 'Mayıs 2026', 21, 55000, 0);

-- ÇALIŞAN 13: İpek Güneş (Üst Yönetim, 220000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(13, 'Mart 2026', 22, 220000, 0),
(13, 'Nisan 2026', 22, 230000, 10000),
(13, 'Mayıs 2026', 22, 220000, 0);

-- ÇALIŞAN 14: Ulaşım 1 (35000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(14, 'Mart 2026', 22, 35000, 0),
(14, 'Nisan 2026', 22, 36500, 1500),
(14, 'Mayıs 2026', 22, 35000, 0);

-- ÇALIŞAN 15: Murat Kılıç (Ulaşım, 35000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(15, 'Mart 2026', 22, 35000, 0),
(15, 'Nisan 2026', 21, 35000, 0),
(15, 'Mayıs 2026', 22, 36000, 1000);

-- ÇALIŞAN 16: Orhan Genç (Ulaşım, 35000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(16, 'Mart 2026', 22, 35000, 0),
(16, 'Nisan 2026', 22, 35000, 0),
(16, 'Mayıs 2026', 22, 35000, 0);

-- ÇALIŞAN 18: Serkan Aslan (Güvenlik, 40000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(18, 'Mart 2026', 22, 40000, 0),
(18, 'Nisan 2026', 22, 42000, 2000),
(18, 'Mayıs 2026', 22, 40000, 0);

-- ÇALIŞAN 19: Bekir Korkmaz (Güvenlik, 40000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(19, 'Mart 2026', 22, 40000, 0),
(19, 'Nisan 2026', 22, 40000, 0),
(19, 'Mayıs 2026', 21, 40000, 0);

-- ÇALIŞAN 20: Kemal Çetin (Güvenlik, 40000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(20, 'Mart 2026', 22, 40000, 0),
(20, 'Nisan 2026', 22, 41500, 1500),
(20, 'Mayıs 2026', 22, 40000, 0);

-- ÇALIŞAN 21: Ramazan Uyanık (Güvenlik, 40000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(21, 'Mart 2026', 22, 40000, 0),
(21, 'Nisan 2026', 22, 40000, 0),
(21, 'Mayıs 2026', 22, 40000, 0);

-- ÇALIŞAN 22: Yasin Güler (Güvenlik, 40000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(22, 'Mart 2026', 21, 40000, 0),
(22, 'Nisan 2026', 22, 40000, 0),
(22, 'Mayıs 2026', 22, 41000, 1000);

-- ÇALIŞAN 23: Kerem Aslan (IoT Müdür, 90000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(23, 'Mart 2026', 22, 90000, 0),
(23, 'Nisan 2026', 22, 95000, 5000),
(23, 'Mayıs 2026', 22, 90000, 0);

-- ÇALIŞAN 24: Ali Kılıç (IoT, 40000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(24, 'Mart 2026', 22, 40000, 0),
(24, 'Nisan 2026', 22, 41500, 1500),
(24, 'Mayıs 2026', 22, 40000, 0);

-- ÇALIŞAN 25: Samed Tekin (IoT, 75000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(25, 'Mart 2026', 22, 75000, 0),
(25, 'Nisan 2026', 22, 78000, 3000),
(25, 'Mayıs 2026', 22, 75000, 0);

-- ÇALIŞAN 26: Yavuz Çelik (IoT, 45000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(26, 'Mart 2026', 22, 45000, 0),
(26, 'Nisan 2026', 21, 45000, 0),
(26, 'Mayıs 2026', 22, 46500, 1500);

-- ÇALIŞAN 27: Osman Gündüz (IoT, 40000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(27, 'Mart 2026', 22, 40000, 0),
(27, 'Nisan 2026', 22, 40000, 0),
(27, 'Mayıs 2026', 22, 40000, 0);

-- ÇALIŞAN 28: Melih Aydın (IoT, 40000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(28, 'Mart 2026', 22, 40000, 0),
(28, 'Nisan 2026', 22, 42000, 2000),
(28, 'Mayıs 2026', 22, 40000, 0);

-- ÇALIŞAN 29: Ceren Öztürk (Bulut Müdür, 102000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(29, 'Mart 2026', 22, 102000, 0),
(29, 'Nisan 2026', 22, 107000, 5000),
(29, 'Mayıs 2026', 22, 102000, 0);

-- ÇALIŞAN 30: Umut Deniz (Bulut, 70000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(30, 'Mart 2026', 22, 70000, 0),
(30, 'Nisan 2026', 22, 73000, 3000),
(30, 'Mayıs 2026', 22, 70000, 0);

-- ÇALIŞAN 31: Melis Yaman (Bilgi İşlem, 110000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(31, 'Mart 2026', 22, 110000, 0),
(31, 'Nisan 2026', 22, 116000, 6000),
(31, 'Mayıs 2026', 22, 110000, 0);

-- ÇALIŞAN 32: Arda Bulut (Bulut, 70000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(32, 'Mart 2026', 22, 70000, 0),
(32, 'Nisan 2026', 22, 72500, 2500),
(32, 'Mayıs 2026', 22, 70000, 0);

-- ÇALIŞAN 33: Ece Aydın (Satış Müdür, 85000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(33, 'Mart 2026', 22, 85000, 0),
(33, 'Nisan 2026', 22, 90000, 5000),
(33, 'Mayıs 2026', 22, 88000, 3000);

-- ÇALIŞAN 34: Sertan Uçar (Satış, 55000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(34, 'Mart 2026', 22, 55000, 0),
(34, 'Nisan 2026', 22, 57500, 2500),
(34, 'Mayıs 2026', 22, 55000, 0);

-- ÇALIŞAN 35: Gaye Sönmez (Satış, 52000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(35, 'Mart 2026', 22, 52000, 0),
(35, 'Nisan 2026', 22, 54000, 2000),
(35, 'Mayıs 2026', 22, 52000, 0);

-- ÇALIŞAN 36: Levent Erdem (Satış, 50000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(36, 'Mart 2026', 22, 50000, 0),
(36, 'Nisan 2026', 21, 50000, 0),
(36, 'Mayıs 2026', 22, 51500, 1500);

-- ÇALIŞAN 37: Aslı Tandoğan (Satış, 55000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(37, 'Mart 2026', 22, 55000, 0),
(37, 'Nisan 2026', 22, 57000, 2000),
(37, 'Mayıs 2026', 22, 55000, 0);

-- ÇALIŞAN 38: Ayşe Pehlivan (Mutfak Müdür, 60000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(38, 'Mart 2026', 22, 60000, 0),
(38, 'Nisan 2026', 22, 62500, 2500),
(38, 'Mayıs 2026', 22, 60000, 0);

-- ÇALIŞAN 39: Mehmet Yıldız (Mutfak, 29000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(39, 'Mart 2026', 22, 29000, 0),
(39, 'Nisan 2026', 22, 30000, 1000),
(39, 'Mayıs 2026', 22, 29000, 0);

-- ÇALIŞAN 40: Fatma Özkan (Mutfak, 29000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(40, 'Mart 2026', 22, 29000, 0),
(40, 'Nisan 2026', 22, 29000, 0),
(40, 'Mayıs 2026', 22, 29000, 0);

-- ÇALIŞAN 41: Zehra Çetin (Bina, 29000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(41, 'Mart 2026', 22, 29000, 0),
(41, 'Nisan 2026', 22, 29000, 0),
(41, 'Mayıs 2026', 22, 30500, 1500);

-- ÇALIŞAN 42: Burcu Güler (İK Müdür, 60000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(42, 'Mart 2026', 22, 60000, 0),
(42, 'Nisan 2026', 22, 63000, 3000),
(42, 'Mayıs 2026', 22, 60000, 0);

-- ÇALIŞAN 43: Hande Yılmaz (Resepsiyon, 35000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(43, 'Mart 2026', 22, 35000, 0),
(43, 'Nisan 2026', 22, 36500, 1500),
(43, 'Mayıs 2026', 22, 35000, 0);

-- ÇALIŞAN 44: Aylin Can (İK, 60000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(44, 'Mart 2026', 22, 60000, 0),
(44, 'Nisan 2026', 22, 62000, 2000),
(44, 'Mayıs 2026', 22, 60000, 0);

-- ÇALIŞAN 45: Elif Akça (Sağlık, 45000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(45, 'Mart 2026', 22, 45000, 0),
(45, 'Nisan 2026', 22, 46500, 1500),
(45, 'Mayıs 2026', 22, 45000, 0);

-- ÇALIŞAN 46: Sinan Koç (Sağlık, 50000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(46, 'Mart 2026', 22, 50000, 0),
(46, 'Nisan 2026', 22, 52000, 2000),
(46, 'Mayıs 2026', 22, 50000, 0);

-- ÇALIŞAN 47: Rıza Sönmez (Teknik, 39000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(47, 'Mart 2026', 22, 39000, 0),
(47, 'Nisan 2026', 22, 40500, 1500),
(47, 'Mayıs 2026', 22, 39000, 0);

-- ÇALIŞAN 48: Ahmet Topal (Teknik, 40000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(48, 'Mart 2026', 22, 40000, 0),
(48, 'Nisan 2026', 22, 40000, 0),
(48, 'Mayıs 2026', 22, 42000, 2000);

-- ÇALIŞAN 49: Metin Şahin (Satın Alma, 60000)
INSERT INTO dbo.PAYROLL (emp_id, pay_month, worked_days, net_paid, bonus) VALUES
(49, 'Mart 2026', 22, 60000, 0),
(49, 'Nisan 2026', 22, 63000, 3000),
(49, 'Mayıs 2026', 22, 60000, 0);
