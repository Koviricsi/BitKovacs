-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Gép: 127.0.0.1
-- Létrehozás ideje: 2026. Dec 07. 19:27
-- Kiszolgáló verziója: 10.4.32-MariaDB
-- PHP verzió: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";
SET FOREIGN_KEY_CHECKS = 0;


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Adatbázis: `bitkovacs_verb`
--
CREATE DATABASE IF NOT EXISTS `bitkovacs_verb` DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_hungarian_ci;
USE `bitkovacs_verb`;

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `alkatresz`
--

DROP TABLE IF EXISTS `alkatresz`;
CREATE TABLE `alkatresz` (
  `id` int(10) UNSIGNED NOT NULL,
  `kategoria_id` int(10) UNSIGNED NOT NULL,
  `nev` varchar(150) NOT NULL,
  `keszlet` int(10) UNSIGNED NOT NULL DEFAULT 0,
  `netto_ar` int(10) UNSIGNED NOT NULL,
  `afa` tinyint(3) UNSIGNED NOT NULL DEFAULT 27,
  `pontszam` decimal(3,2) UNSIGNED NOT NULL DEFAULT 0.00,
  `adatok` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_bin NOT NULL CHECK (json_valid(`adatok`))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `alkatresz`
--

INSERT INTO `alkatresz` (`id`, `kategoria_id`, `nev`, `keszlet`, `netto_ar`, `afa`, `pontszam`, `adatok`) VALUES
(1, 1042, 'AMD Ryzen 7 7800X3D Box', 16, 142000, 27, 5.00, '{\"foglalat\": \"AM5\", \"magok\": 8, \"szalak\": 16, \"l3_cache\": \"96MB\", \"alap_ora\": \"4.2GHz\", \"boost_ora\": \"5.0GHz\", \"tdp\": \"120W\"}'),
(2, 1045, 'AMD Ryzen 7 9800X3D Box', 8, 195000, 27, 5.00, '{\"foglalat\": \"AM5\", \"architektura\": \"Zen 5\", \"magok\": 8, \"szalak\": 16, \"l3_cache\": \"96MB\", \"tdp\": \"120W\"}'),
(3, 1035, 'AMD Ryzen 7 5800X Box', 12, 62000, 27, 5.00, '{\"foglalat\": \"AM4\", \"architektura\": \"Zen 3\", \"magok\": 8, \"szalak\": 16, \"boost_ora\": \"4.7GHz\", \"tdp\": \"105W\"}'),
(4, 1035, 'AMD Ryzen 5 5600 Box', 24, 38000, 27, 5.00, '{\"foglalat\": \"AM4\", \"architektura\": \"Zen 3\", \"magok\": 6, \"szalak\": 12, \"huto_mellekelve\": true, \"tdp\": \"65W\"}'),
(5, 1162, 'Intel Core i5-14600K', 15, 108000, 27, 4.00, '{\"foglalat\": \"LGA1700\", \"p_mag\": 6, \"e_mag\": 8, \"szalak\": 20, \"alap_tdp\": \"125W\", \"max_turbo\": \"5.3GHz\"}'),
(6, 1171, 'Intel Core Ultra 7 265K', 6, 168000, 27, 4.00, '{\"foglalat\": \"LGA1851\", \"p_mag\": 8, \"e_mag\": 12, \"szalak\": 20, \"npu\": \"13 TOPS\", \"alap_tdp\": \"125W\"}'),
(7, 1102, 'Intel Core 2 Quad Q6600 (Kentsfield)', 3, 4500, 27, 5.00, '{\"foglalat\": \"LGA775\", \"magok\": 4, \"ora_jel\": \"2.40GHz\", \"fsb\": \"1066MHz\", \"tdp\": \"105W\"}'),
(8, 1121, 'Intel Core i7-2600K (Sandy Bridge)', 5, 12000, 27, 5.00, '{\"foglalat\": \"LGA1155\", \"magok\": 4, \"szalak\": 8, \"alap_ora\": \"3.40GHz\", \"boost_ora\": \"3.80GHz\"}'),
(9, 2012, 'MSI MAG B650 TOMAHAWK WIFI', 11, 71000, 27, 5.00, '{\"formatum\": \"ATX\", \"foglalat\": \"AM5\", \"chipset\": \"B650\", \"memoria_tipus\": \"DDR5\", \"m2_helyek\": 3, \"wifi\": \"Wi-Fi 6E\"}'),
(10, 2015, 'ASUS ROG STRIX X870-E GAMING WIFI', 4, 185000, 27, 5.00, '{\"formatum\": \"ATX\", \"foglalat\": \"AM5\", \"chipset\": \"X870E\", \"pcie_5\": true, \"wifi\": \"Wi-Fi 7\"}'),
(11, 2003, 'ASRock B550M Pro4', 14, 35000, 27, 4.00, '{\"formatum\": \"Micro-ATX\", \"foglalat\": \"AM4\", \"chipset\": \"B550\", \"memoria_tipus\": \"DDR4\", \"m2_helyek\": 2}'),
(12, 2152, 'ASUS TUF GAMING B760-PLUS WIFI D4', 9, 64000, 27, 4.00, '{\"formatum\": \"ATX\", \"foglalat\": \"LGA1700\", \"chipset\": \"B760\", \"memoria_tipus\": \"DDR4\", \"m2_helyek\": 3}'),
(13, 2162, 'MSI MEG Z890 ACE', 2, 240000, 27, 5.00, '{\"formatum\": \"E-ATX\", \"foglalat\": \"LGA1851\", \"chipset\": \"Z890\", \"thunderbolt_4\": true, \"pcie_5\": true}'),
(14, 2102, 'Gigabyte GA-EP45-UD3R (Rev 1.1)', 2, 8500, 27, 5.00, '{\"formatum\": \"ATX\", \"foglalat\": \"LGA775\", \"chipset\": \"Intel P45\", \"memoria_tipus\": \"DDR2\", \"ultra_durable\": \"3\"}'),
(15, 3083, 'ASUS TUF Gaming GeForce RTX 4070 SUPER 12GB', 7, 265000, 27, 5.00, '{\"vram\": \"12GB GDDR6X\", \"csatolo\": \"PCIe 4.0\", \"hossz\": \"301mm\", \"ajanlott_tap\": \"650W\"}'),
(16, 3084, 'Gigabyte GeForce RTX 4070 Ti SUPER GAMING OC 16GB', 5, 315000, 27, 5.00, '{\"vram\": \"16GB GDDR6X\", \"csatolo\": \"PCIe 4.0\", \"hossz\": \"300mm\", \"ajanlott_tap\": \"750W\"}'),
(17, 3092, 'MSI GeForce RTX 5070 VENTUS 3X OC 12GB', 4, 275000, 27, 5.00, '{\"architektura\": \"Blackwell\", \"vram\": \"12GB GDDR7\", \"csatolo\": \"PCIe 5.0\", \"ajanlott_tap\": \"650W\"}'),
(18, 3173, 'Sapphire PULSE Radeon RX 7800 XT 16GB', 10, 198000, 27, 5.00, '{\"vram\": \"16GB GDDR6\", \"csatolo\": \"PCIe 4.0\", \"hossz\": \"280mm\", \"ajanlott_tap\": \"700W\"}'),
(19, 3162, 'Sapphire Radeon RX 6700 XT Pulse 12GB', 6, 125000, 27, 4.00, '{\"vram\": \"12GB GDDR6\", \"csatolo\": \"PCIe 4.0\", \"hossz\": \"260mm\", \"ajanlott_tap\": \"650W\"}'),
(20, 3053, 'MSI GeForce GTX 1060 GAMING X 6G', 8, 32000, 27, 5.00, '{\"vram\": \"6GB GDDR5\", \"csatolo\": \"PCIe 3.0\", \"huto\": \"Twin Frozr VI\", \"ajanlott_tap\": \"400W\"}'),
(21, 3102, 'Sapphire Radeon HD 3850 512MB AGP', 1, 12000, 27, 5.00, '{\"csatolo\": \"AGP 8X\", \"vram\": \"512MB GDDR3\", \"directx\": \"10.1\", \"retro\": true}'),
(22, 3203, 'Intel Arc A750 Limited Edition 8GB', 5, 82000, 27, 4.00, '{\"vram\": \"8GB GDDR6\", \"csatolo\": \"PCIe 4.0\", \"xe_magok\": 28, \"xmx_motor\": true}'),
(23, 4302, 'Kingston FURY Beast 32GB (2x16GB) DDR5 6000MHz CL30', 25, 41000, 27, 5.00, '{\"kapacitas\": \"32GB\", \"kit\": \"2x16GB\", \"ora_jel\": \"6000MHz\", \"idozites\": \"CL30-36-36\", \"profil\": \"AMD EXPO / Intel XMP\"}'),
(24, 4203, 'G.Skill Ripjaws V 32GB (2x16GB) DDR4 3600MHz CL18', 20, 26000, 27, 4.00, '{\"kapacitas\": \"32GB\", \"kit\": \"2x16GB\", \"ora_jel\": \"3600MHz\", \"idozites\": \"CL18\", \"feszultseg\": \"1.35V\"}'),
(25, 4202, 'Kingston FURY Beast 16GB (2x8GB) DDR4 3200MHz CL16', 35, 14000, 27, 4.00, '{\"kapacitas\": \"16GB\", \"kit\": \"2x8GB\", \"ora_jel\": \"3200MHz\", \"idozites\": \"CL16\"}'),
(26, 4101, 'Corsair Vengeance 16GB (2x8GB) DDR3 1600MHz CL9', 12, 9500, 27, 4.00, '{\"kapacitas\": \"16GB\", \"kit\": \"2x8GB\", \"ora_jel\": \"1600MHz\", \"feszultseg\": \"1.5V\"}'),
(27, 4001, 'Kingston 4GB (2x2GB) DDR2 800MHz', 6, 3200, 27, 4.00, '{\"kapacitas\": \"4GB\", \"kit\": \"2x2GB\", \"ora_jel\": \"800MHz\", \"szabvany\": \"PC2-6400\"}'),
(28, 5202, 'Samsung 990 PRO 2TB PCIe 4.0 NVMe M.2 SSD', 22, 65000, 27, 5.00, '{\"kapacitas\": \"2TB\", \"formatum\": \"M.2 2280\", \"olvasas\": \"7450 MB/s\", \"iras\": \"6900 MB/s\", \"tbw\": 1200}'),
(29, 5201, 'Kingston NV2 1TB PCIe 3.0/4.0 NVMe M.2 SSD', 30, 21000, 27, 4.00, '{\"kapacitas\": \"1TB\", \"formatum\": \"M.2 2280\", \"olvasas\": \"3500 MB/s\", \"iras\": \"2100 MB/s\"}'),
(30, 5101, 'Crucial MX500 1TB 2.5\" SATA SSD', 28, 24000, 27, 5.00, '{\"kapacitas\": \"1TB\", \"formatum\": \"2.5 hüvelyk\", \"csatolo\": \"SATA 6Gb/s\", \"olvasas\": \"560 MB/s\"}'),
(31, 5002, 'Seagate IronWolf 4TB 3.5\" 5900/7200 RPM NAS HDD', 15, 39000, 27, 5.00, '{\"kapacitas\": \"4TB\", \"formatum\": \"3.5 hüvelyk\", \"puffer\": \"256MB\", \"cmr\": true}'),
(32, 5301, 'Western Digital Caviar Blue 320GB 3.5\" IDE', 4, 3000, 27, 3.00, '{\"kapacitas\": \"320GB\", \"csatolo\": \"PATA / IDE 100\", \"fordulat\": \"7200 RPM\"}'),
(33, 61, 'Corsair RM850e 850W ATX 3.0 Gold', 12, 46000, 27, 5.00, '{\"teljesitmeny\": \"850W\", \"szabvany\": \"ATX 3.0 / PCIe 5.0\", \"tanusitvany\": \"80 PLUS Gold\", \"modularis\": true}'),
(34, 60, 'Seasonic FOCUS GX-650 650W Gold', 16, 36000, 27, 5.00, '{\"teljesitmeny\": \"650W\", \"szabvany\": \"ATX 2.4\", \"tanusitvany\": \"80 PLUS Gold\", \"modularis\": true}'),
(35, 74, 'NZXT H9 Flow Dual-Chamber Fehér', 5, 59000, 27, 5.00, '{\"formatum\": \"ATX Kétkamrás\", \"uveg_panelek\": \"Előlap és oldal\", \"max_gpu_hossz\": \"435mm\"}'),
(36, 71, 'Fractal Design Pop Air Black Solid', 10, 31000, 27, 5.00, '{\"formatum\": \"Midi Tower ATX\", \"mesh_elolap\": true, \"beepitett_venti\": 3}'),
(37, 81, 'Thermalright Peerless Assassin 120 SE', 25, 14500, 27, 5.00, '{\"tipus\": \"Dual Tower Léghűtés\", \"ventilatorok\": \"2x120mm PWM\", \"magassag\": \"155mm\", \"heatpipe\": 6}'),
(38, 84, 'ARCTIC Liquid Freezer III 360 ARGB', 9, 36000, 27, 5.00, '{\"tipus\": \"AIO Vízhűtés\", \"radiator\": \"360mm\", \"vrm_ventilator\": true, \"vilagitas\": \"A-RGB\"}');

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `cim`
--

DROP TABLE IF EXISTS `cim`;
CREATE TABLE `cim` (
  `id` int(10) UNSIGNED NOT NULL,
  `felh_id` int(10) UNSIGNED NOT NULL,
  `orszag` varchar(100) NOT NULL DEFAULT 'Magyarország',
  `telepules` varchar(100) NOT NULL,
  `iranyitoszam` varchar(16) NOT NULL,
  `kozterulet_nev` varchar(100) NOT NULL,
  `kozterulet_tipus` varchar(50) NOT NULL,
  `hazszam` varchar(20) NOT NULL,
  `epulet` varchar(20) DEFAULT NULL,
  `emelet` varchar(20) DEFAULT NULL,
  `ajto` varchar(20) DEFAULT NULL,
  `adoszam` varchar(20) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `cim`
--

INSERT INTO `cim` (`id`, `felh_id`, `orszag`, `telepules`, `iranyitoszam`, `kozterulet_nev`, `kozterulet_tipus`, `hazszam`, `epulet`, `emelet`, `ajto`, `adoszam`) VALUES
(1, 1, 'Magyarország', 'Szombathely', '9700', 'Rohonci', 'út', '32', 'B', '4', '12', NULL),
(2, 1, 'Magyarország', 'Szombathely', '9700', 'Fő', 'tér', '5', NULL, '1', '2', '12345678'),
(3, 2, 'Magyarország', 'Sárvár', '9600', 'Batthyány', 'utca', '14', NULL, NULL, NULL, NULL),
(4, 4, 'Magyarország', 'Budapest', '1117', 'Október huszonharmadika', 'utca', '8', 'A', '2', '6', '87654321'),
(5, 5, 'Magyarország', 'Győr', '9022', 'Baross Gábor', 'út', '21', NULL, NULL, NULL, NULL);

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `felhasznalo`
--

DROP TABLE IF EXISTS `felhasznalo`;
CREATE TABLE `felhasznalo` (
  `id` int(10) UNSIGNED NOT NULL,
  `vezeteknev` varchar(100) NOT NULL,
  `keresztnev` varchar(100) NOT NULL,
  `email` varchar(255) NOT NULL,
  `szerepkor` varchar(30) NOT NULL DEFAULT 'User',
  `jelszo` blob NOT NULL,
  `telefonszam` varchar(20) NOT NULL,
  `token` text DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `felhasznalo`
--

INSERT INTO `felhasznalo` (`id`, `vezeteknev`, `keresztnev`, `email`, `szerepkor`, `jelszo`, `telefonszam`, `token`) VALUES
(1, 'Kovács', 'Bence', 'kovacs.bence@tesztmail.hu', 'User', 0x871b32b5f4e1b9ac25237dc7e4e175954c2dc6098aade48a8abefb585cbd53f2, '362012345', NULL),
(2, 'Horváth', 'Anna', 'horvath.anna@tesztmail.hu', 'User', 0x871b32b5f4e1b9ac25237dc7e4e175954c2dc6098aade48a8abefb585cbd53f2, '363098765', NULL),
(3, 'Tóth', 'Gábor', 'toth.gabor@tesztmail.hu', 'User', 0x871b32b5f4e1b9ac25237dc7e4e175954c2dc6098aade48a8abefb585cbd53f2, '367055512', NULL),
(4, 'Varga', 'Dániel', 'varga.dani@tesztmail.hu', 'User', 0x871b32b5f4e1b9ac25237dc7e4e175954c2dc6098aade48a8abefb585cbd53f2, '363044433', NULL),
(5, 'Balogh', 'Zoltán', 'balogh.zoli@tesztmail.hu', 'User', 0x871b32b5f4e1b9ac25237dc7e4e175954c2dc6098aade48a8abefb585cbd53f2, '362077788', NULL),
(6, 'Admin', 'Rendszergazda', 'admin@admin.hu', 'Admin', 0x8c6976e5b5410415bde908bd4dee15dfb167a9c873fc4bb8a81f6f2ab448a918, '363000000', NULL);

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `felh_alk_velemenyez`
--

DROP TABLE IF EXISTS `felh_alk_velemenyez`;
CREATE TABLE `felh_alk_velemenyez` (
  `felh_id` int(10) UNSIGNED NOT NULL,
  `alk_id` int(10) UNSIGNED NOT NULL,
  `pontszam` tinyint(3) UNSIGNED DEFAULT NULL,
  `kedvencnek_jelol` tinyint(1) NOT NULL DEFAULT 0,
  `datum` datetime NOT NULL DEFAULT current_timestamp(),
  `szoveg` varchar(500) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `felh_alk_velemenyez`
--

INSERT INTO `felh_alk_velemenyez` (`felh_id`, `alk_id`, `pontszam`, `kedvencnek_jelol`, `datum`, `szoveg`) VALUES
(1, 1, 5, 1, '2026-03-01 10:14:00', 'Abszolút csúcs játékteljesítmény, léghűtéssel is tökéletesen hűvös marad.'),
(1, 16, 5, 1, '2026-03-05 18:22:15', 'Brutális erő 1440p-n, a DLSS 3 és a 16GB VRAM hosszú távon is elég lesz.'),
(1, 17, NULL, 1, '2026-05-10 11:20:00', NULL),
(2, 3, NULL, 1, '2026-05-12 14:05:30', NULL),
(2, 11, 4, 0, '2026-02-20 15:45:10', 'Remek lap, de a BIOS frissítés elengedhetetlen volt az 5000-es sorozathoz.'),
(3, 7, NULL, 1, '2026-06-01 09:15:00', NULL),
(3, 14, 5, 0, '2026-07-02 20:10:00', NULL),
(4, 28, NULL, 1, '2026-06-15 17:40:00', NULL),
(5, 5, 4, 0, '2026-04-18 20:30:45', 'Termelékenységben és renderelésben szörnyeteg, de legalább egy jó 240-es AIO kell rá.');

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `kategoria`
--

DROP TABLE IF EXISTS `kategoria`;
CREATE TABLE `kategoria` (
  `id` int(10) UNSIGNED NOT NULL,
  `szulo_id` int(10) UNSIGNED DEFAULT NULL,
  `nev` varchar(150) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `kategoria`
--

INSERT INTO `kategoria` (`id`, `szulo_id`, `nev`) VALUES
(2, NULL, 'Alaplap'),
(5, NULL, 'Háttértár (SSD / HDD)'),
(8, NULL, 'Hűtés (CPU / Ház)'),
(4, NULL, 'Memória (RAM)'),
(1, NULL, 'Processzor (CPU)'),
(7, NULL, 'Számítógépház'),
(6, NULL, 'Tápegység (PSU)'),
(3, NULL, 'Videokártya (GPU)'),
(10, 1, 'AMD Processzor'),
(11, 1, 'Intel Processzor'),
(20, 2, 'AMD Alaplap'),
(21, 2, 'Intel Alaplap'),
(31, 3, 'AMD / ATI Radeon'),
(32, 3, 'Intel Arc'),
(30, 3, 'NVIDIA GeForce'),
(40, 4, 'DDR2 SDRAM (2004-2009)'),
(41, 4, 'DDR3 SDRAM (2007-2015)'),
(42, 4, 'DDR4 SDRAM (2014-)'),
(43, 4, 'DDR5 SDRAM (2021-)'),
(51, 5, '2.5\" SATA Merevlemez / SSD'),
(50, 5, '3.5\" SATA Merevlemez (HDD)'),
(53, 5, 'Klasszikus PATA / IDE és Egyéb retro tárolók'),
(52, 5, 'M.2 NVMe PCIe SSD'),
(60, 6, 'ATX 2.3 / 2.4 Szabvány (Hagyományos PCIe 6+2 pin)'),
(61, 6, 'ATX 3.0 / ATX 3.1 Szabvány (12VHPWR / 12V-2x6 natív csatlakozóval)'),
(62, 6, 'SFX / SFX-L Kisméretű tápegységek (ITX rendszerekhez)'),
(63, 6, 'TFX / Flex ATX / Speciális tápegységek'),
(70, 7, 'Full Tower (E-ATX támogatás)'),
(74, 7, 'Kétkamrás / Akvárium dizájnú panoráma házak'),
(71, 7, 'Midi Tower (Szabványos ATX)'),
(72, 7, 'Mini Tower (Micro-ATX)'),
(73, 7, 'Small Form Factor (SFF / Mini-ITX)'),
(85, 8, '120mm Rendszerhűtő ventilátorok (PWM / ARGB)'),
(86, 8, '140mm Rendszerhűtő ventilátorok (PWM / ARGB)'),
(83, 8, 'AIO Vízhűtés 240mm'),
(84, 8, 'AIO Vízhűtés 280mm / 360mm / 420mm'),
(87, 8, 'Hővezető paszták, folyékony fémek és termikus párnák'),
(80, 8, 'Léghűtés - Egylapkás toronyhűtő (Single Tower 120mm)'),
(81, 8, 'Léghűtés - Kétlapkás óriás toronyhűtő (Dual Tower pl. Peerless Assassin, NH-D15)'),
(82, 8, 'Léghűtés - Low Profile / Alacsony profilú hűtő (SFF / HTPC gépekhez)'),
(100, 10, 'Socket AM2 / AM2+'),
(101, 10, 'Socket AM3 / AM3+'),
(103, 10, 'Socket AM4'),
(104, 10, 'Socket AM5'),
(102, 10, 'Socket FM2 / FM2+'),
(105, 10, 'Socket TR4 / sTRX4 (Threadripper)'),
(113, 11, 'LGA 1150'),
(114, 11, 'LGA 1151'),
(112, 11, 'LGA 1155'),
(115, 11, 'LGA 1200'),
(111, 11, 'LGA 1366 / 1156'),
(116, 11, 'LGA 1700'),
(117, 11, 'LGA 1851'),
(110, 11, 'LGA 775'),
(202, 20, 'AM3+ / AM2+ Alaplapok (Retro)'),
(200, 20, 'AM4 Alaplapok'),
(201, 20, 'AM5 Alaplapok'),
(212, 21, 'LGA 1150 Alaplapok'),
(213, 21, 'LGA 1151 Alaplapok'),
(211, 21, 'LGA 1155 Alaplapok (Retro)'),
(214, 21, 'LGA 1200 Alaplapok'),
(215, 21, 'LGA 1700 Alaplapok'),
(216, 21, 'LGA 1851 Alaplapok'),
(210, 21, 'LGA 775 Alaplapok (Retro)'),
(300, 30, 'GeForce 6 / 7 széria (AGP / PCIe retro)'),
(301, 30, 'GeForce 8 / 9 / 200 széria (Tesla)'),
(305, 30, 'GeForce GTX 10-es széria (Pascal)'),
(302, 30, 'GeForce GTX 400 / 500 széria (Fermi)'),
(303, 30, 'GeForce GTX 600 / 700 széria (Kepler)'),
(304, 30, 'GeForce GTX 900 széria (Maxwell)'),
(306, 30, 'GeForce RTX 20-as és GTX 16-os széria (Turing)'),
(307, 30, 'GeForce RTX 30-as széria (Ampere)'),
(308, 30, 'GeForce RTX 40-es széria (Ada Lovelace)'),
(309, 30, 'GeForce RTX 50-es széria (Blackwell)'),
(311, 31, 'AMD Radeon HD 5000 / 6000 / 7000 széria (TeraScale / GCN 1.0)'),
(312, 31, 'AMD Radeon R7 / R9 200 / 300 / Fury széria'),
(313, 31, 'AMD Radeon RX 400 / 500 széria (Polaris)'),
(315, 31, 'AMD Radeon RX 5000 széria (RDNA 1)'),
(316, 31, 'AMD Radeon RX 6000 széria (RDNA 2)'),
(317, 31, 'AMD Radeon RX 7000 széria (RDNA 3)'),
(318, 31, 'AMD Radeon RX 8000 széria (RDNA 4)'),
(314, 31, 'AMD Radeon RX Vega / Radeon VII'),
(310, 31, 'ATI Radeon X / HD 2000-4000 (AGP / PCIe retro)'),
(320, 32, 'Intel Arc Alchemist (1. gen)'),
(321, 32, 'Intel Arc Battlemage (2. gen)'),
(4001, 40, 'DDR2 Asztali (DIMM - 667 / 800 / 1066 MHz)'),
(4002, 40, 'DDR2 Laptop (SO-DIMM)'),
(4101, 41, 'DDR3 Asztali (DIMM - 1333 / 1600 / 1866 / 2133 / 2400 MHz)'),
(4103, 41, 'DDR3 Laptop (SO-DIMM)'),
(4102, 41, 'DDR3L Alacsony feszültségű (1.35V)'),
(4201, 42, 'DDR4 Belépő / Standard (2133 - 2666 MHz)'),
(4203, 42, 'DDR4 High-End / Tuning (3600 - 4400 MHz)'),
(4202, 42, 'DDR4 Középkategória (3000 - 3200 MHz CL16)'),
(4204, 42, 'DDR4 Laptop (SO-DIMM)'),
(4301, 43, 'DDR5 Alap (4800 - 5200 MHz)'),
(4303, 43, 'DDR5 Extreme OC (6400 - 8400+ MHz)'),
(4304, 43, 'DDR5 Laptop (SO-DIMM) / CAMM2'),
(4302, 43, 'DDR5 Sweet Spot (5600 - 6000 MHz CL30)'),
(5001, 50, '3.5\" 5400 RPM Adattár HDD (WD Blue / Seagate Barracuda)'),
(5002, 50, '3.5\" 7200 RPM Nagy teljesítményű / NAS / Enterprise (WD Red, Black, IronWolf)'),
(5102, 51, '2.5\" Laptop SATA HDD'),
(5101, 51, '2.5\" SATA SSD (SATA III 6Gb/s - 500-550 MB/s)'),
(5201, 52, 'M.2 NVMe PCIe 3.0 x4 (max. 3500 MB/s)'),
(5202, 52, 'M.2 NVMe PCIe 4.0 x4 (max. 7500 MB/s - pl. 980/990 Pro, SN850X)'),
(5203, 52, 'M.2 NVMe PCIe 5.0 x4 (10 000 - 14 000+ MB/s)'),
(5204, 52, 'M.2 SATA SSD (B+M kulcsos, régebbi alaplapokhoz/laptopokhoz)'),
(5302, 53, '2.5\" IDE Laptop HDD'),
(5301, 53, '3.5\" Ultra ATA / IDE HDD (Retro PATA)'),
(1001, 100, 'Athlon 64 X2 / Phenom X3, X4'),
(1012, 101, 'AMD FX széria (Bulldozer / Piledriver: FX-6300, FX-8350)'),
(1011, 101, 'Phenom II X4, X6 / Athlon II'),
(1021, 102, 'AMD A-széria APU (A8, A10)'),
(1031, 103, 'Ryzen 1000 széria (Summit Ridge - Zen 1)'),
(1032, 103, 'Ryzen 2000 széria (Pinnacle Ridge - Zen+)'),
(1033, 103, 'Ryzen 3000 széria (Matisse - Zen 2)'),
(1034, 103, 'Ryzen 4000G / 5000G APU (Cezanne)'),
(1035, 103, 'Ryzen 5000 széria (Vermeer - Zen 3: 5600, 5800X, 5900X)'),
(1036, 103, 'Ryzen 5000X3D széria (5700X3D, 5800X3D)'),
(1041, 104, 'Ryzen 7000 széria (Raphael - Zen 4: 7600, 7700X, 7900X)'),
(1042, 104, 'Ryzen 7000X3D széria (7800X3D, 7900X3D, 7950X3D)'),
(1043, 104, 'Ryzen 8000G széria APU (Phoenix - Zen 4)'),
(1044, 104, 'Ryzen 9000 széria (Granite Ridge - Zen 5)'),
(1045, 104, 'Ryzen 9000X3D széria (9800X3D, 9950X3D)'),
(1101, 110, 'Core 2 Duo (E6000 / E7000 / E8000)'),
(1102, 110, 'Core 2 Quad (Q6600, Q9550)'),
(1111, 111, 'Core i3 / i5 / i7 (1. gen: Nehalem / Westmere: i7-920)'),
(1121, 112, 'Core 2. generáció (Sandy Bridge: i5-2500K, i7-2600K)'),
(1122, 112, 'Core 3. generáció (Ivy Bridge: i5-3570K, i7-3770K)'),
(1131, 113, 'Core 4. generáció (Haswell / Devil\'s Canyon: i5-4690K, i7-4790K)'),
(1141, 114, 'Core 6. / 7. gen (Skylake / Kaby Lake: i7-6700K, i7-7700K)'),
(1142, 114, 'Core 8. / 9. gen (Coffee Lake: i5-8400, i7-8700K, i9-9900K)'),
(1151, 115, 'Core 10. / 11. gen (Comet Lake / Rocket Lake: i5-10400F, i7-11700K)'),
(1161, 116, 'Core 12. generáció (Alder Lake: i5-12400F, i7-12700K)'),
(1162, 116, 'Core 13. / 14. generáció (Raptor Lake: i5-13600K, i7-14700K, i9-14900K)'),
(1171, 117, 'Core Ultra 200 széria (Arrow Lake-S: Ultra 5 245K, Ultra 7 265K, Ultra 9 285K)'),
(2001, 200, 'AMD A320 / A520'),
(2002, 200, 'AMD B350 / B450'),
(2003, 200, 'AMD B550'),
(2004, 200, 'AMD X370 / X470'),
(2005, 200, 'AMD X570 / X570S'),
(2011, 201, 'AMD A620'),
(2012, 201, 'AMD B650 / B650E'),
(2014, 201, 'AMD B840 / B850'),
(2013, 201, 'AMD X670 / X670E'),
(2015, 201, 'AMD X870 / X870E'),
(2021, 202, 'AMD 760G / 970 / 990FX'),
(2101, 210, 'Intel 945 / 965 / G31 / G41'),
(2102, 210, 'Intel P35 / P45 / X38 / X48'),
(2111, 211, 'Intel H61 / B75'),
(2112, 211, 'Intel P67 / Z68 / Z77'),
(2121, 212, 'Intel H81 / B85 / H87 / H97'),
(2122, 212, 'Intel Z87 / Z97'),
(2131, 213, 'Intel H110 / B150 / B250 / Z170 / Z270 (6-7. gen)'),
(2132, 213, 'Intel H310 / B360 / B365 / Z370 / Z390 (8-9. gen)'),
(2141, 214, 'Intel H410 / B460 / H470 / Z490'),
(2142, 214, 'Intel H510 / B560 / H570 / Z590'),
(2152, 215, 'Intel B660 / B760'),
(2151, 215, 'Intel H610'),
(2153, 215, 'Intel Z690 / Z790'),
(2161, 216, 'Intel B860'),
(2162, 216, 'Intel Z890'),
(3001, 300, 'GeForce 6600 GT'),
(3002, 300, 'GeForce 7600 GT / 7900 GS'),
(3011, 301, 'GeForce 8800 GT / 8800 GTX'),
(3012, 301, 'GeForce 9600 GT / 9800 GT'),
(3013, 301, 'GeForce GTS 250 / GTX 260 / GTX 285'),
(3021, 302, 'GeForce GTX 460 / GTX 480'),
(3022, 302, 'GeForce GTX 560 Ti / GTX 580'),
(3031, 303, 'GeForce GTX 660 / GTX 680'),
(3032, 303, 'GeForce GTX 750 Ti / GTX 760 / GTX 770 / GTX 780 Ti'),
(3041, 304, 'GeForce GTX 950 / GTX 960'),
(3042, 304, 'GeForce GTX 970 / GTX 980 / GTX 980 Ti'),
(3051, 305, 'GeForce GT 1030'),
(3052, 305, 'GeForce GTX 1050 / GTX 1050 Ti'),
(3053, 305, 'GeForce GTX 1060 (3GB / 6GB)'),
(3054, 305, 'GeForce GTX 1070 / GTX 1070 Ti'),
(3055, 305, 'GeForce GTX 1080 / GTX 1080 Ti'),
(3061, 306, 'GeForce GTX 1650 / GTX 1650 Super'),
(3062, 306, 'GeForce GTX 1660 / 1660 Super / 1660 Ti'),
(3063, 306, 'GeForce RTX 2060 / 2060 Super'),
(3064, 306, 'GeForce RTX 2070 / 2070 Super'),
(3065, 306, 'GeForce RTX 2080 / 2080 Super / 2080 Ti'),
(3071, 307, 'GeForce RTX 3050'),
(3072, 307, 'GeForce RTX 3060 12GB / RTX 3060 Ti'),
(3073, 307, 'GeForce RTX 3070 / RTX 3070 Ti'),
(3074, 307, 'GeForce RTX 3080 10GB / 12GB / 3080 Ti'),
(3075, 307, 'GeForce RTX 3090 / RTX 3090 Ti'),
(3081, 308, 'GeForce RTX 4060 8GB'),
(3082, 308, 'GeForce RTX 4060 Ti (8GB / 16GB)'),
(3083, 308, 'GeForce RTX 4070 12GB / RTX 4070 Super'),
(3084, 308, 'GeForce RTX 4070 Ti / RTX 4070 Ti Super'),
(3085, 308, 'GeForce RTX 4080 / RTX 4080 Super'),
(3086, 308, 'GeForce RTX 4090 24GB'),
(3091, 309, 'GeForce RTX 5060'),
(3092, 309, 'GeForce RTX 5070 / RTX 5070 Ti'),
(3093, 309, 'GeForce RTX 5080'),
(3094, 309, 'GeForce RTX 5090'),
(3102, 310, 'Radeon HD 3850 / HD 3870 (AGP/PCIe)'),
(3103, 310, 'Radeon HD 4850 / HD 4870 / HD 4890'),
(3101, 310, 'Radeon X800 / X1600 / X1950 (AGP/PCIe)'),
(3111, 311, 'Radeon HD 5770 / HD 5850 / HD 5870'),
(3112, 311, 'Radeon HD 6870 / HD 6950 / HD 6970'),
(3113, 311, 'Radeon HD 7770 / HD 7850 / HD 7870 / HD 7970 (Tahiti)'),
(3121, 312, 'Radeon R9 270X / R9 280X / R9 290X (Hawaii)'),
(3122, 312, 'Radeon R9 380 / R9 390 / R9 390X'),
(3123, 312, 'Radeon R9 Fury / Fury X / Nano (HBM)'),
(3131, 313, 'Radeon RX 470 / RX 480'),
(3132, 313, 'Radeon RX 550 / RX 560'),
(3133, 313, 'Radeon RX 570 / RX 580 / RX 590 (8GB)'),
(3141, 314, 'Radeon RX Vega 56 / Vega 64 / Radeon VII'),
(3151, 315, 'Radeon RX 5500 XT / RX 5600 XT'),
(3152, 315, 'Radeon RX 5700 / RX 5700 XT'),
(3161, 316, 'Radeon RX 6600 / RX 6600 XT / RX 6650 XT'),
(3162, 316, 'Radeon RX 6700 XT / RX 6750 XT 12GB'),
(3163, 316, 'Radeon RX 6800 / RX 6800 XT 16GB'),
(3164, 316, 'Radeon RX 6900 XT / RX 6950 XT 16GB'),
(3171, 317, 'Radeon RX 7600 / RX 7600 XT 16GB'),
(3172, 317, 'Radeon RX 7700 XT 12GB'),
(3173, 317, 'Radeon RX 7800 XT 16GB'),
(3174, 317, 'Radeon RX 7900 GRE 16GB'),
(3175, 317, 'Radeon RX 7900 XT 20GB / RX 7900 XTX 24GB'),
(3181, 318, 'Radeon RX 8600 széria'),
(3182, 318, 'Radeon RX 8700 / RX 8800 széria'),
(3201, 320, 'Intel Arc A380'),
(3202, 320, 'Intel Arc A580'),
(3203, 320, 'Intel Arc A750 8GB'),
(3204, 320, 'Intel Arc A770 16GB'),
(3211, 321, 'Intel Arc B570 / B580');

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `konfiguracio`
--

DROP TABLE IF EXISTS `konfiguracio`;
CREATE TABLE `konfiguracio` (
  `id` int(10) UNSIGNED NOT NULL,
  `felhasznalo_id` int(10) UNSIGNED NOT NULL,
  `nev` varchar(100) NOT NULL,
  `leiras` varchar(500) NOT NULL DEFAULT '',
  `letrehozas_datum` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `konfiguracio`
--

INSERT INTO `konfiguracio` (`id`, `felhasznalo_id`, `nev`, `leiras`, `letrehozas_datum`) VALUES
(1, 1, 'High-End AM5 Gamer PC 2026', 'Kompromisszummentes 1440p / 4K gaming build RTX 4070 Ti Superrel és 7800X3D-vel.', '2026-02-28 14:00:00'),
(2, 2, 'Költséghatékony AM4 Esport PC', 'Megfizethető, megbízható gép CS2, LoL és Valorant játékokhoz stabil FPS-sel.', '2026-03-10 11:15:00'),
(3, 3, 'Retro Windows XP / 7 Időkapszula', 'Nosztalgia gép az idősebb klasszikus játékok és retro tuning feladatok futtatásához.', '2026-01-05 09:20:00');

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `konf_alk_tartalmaz`
--

DROP TABLE IF EXISTS `konf_alk_tartalmaz`;
CREATE TABLE `konf_alk_tartalmaz` (
  `konf_id` int(10) UNSIGNED NOT NULL,
  `alk_id` int(10) UNSIGNED NOT NULL,
  `mennyiseg` int(10) UNSIGNED NOT NULL DEFAULT 1
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `konf_alk_tartalmaz`
--

INSERT INTO `konf_alk_tartalmaz` (`konf_id`, `alk_id`, `mennyiseg`) VALUES
(1, 1, 1),
(1, 9, 1),
(1, 16, 1),
(1, 23, 1),
(1, 28, 1),
(1, 33, 1),
(1, 35, 1),
(1, 38, 1),
(2, 4, 1),
(2, 11, 1),
(2, 19, 1),
(2, 24, 1),
(2, 29, 1),
(2, 34, 1),
(2, 36, 1),
(2, 37, 1),
(3, 7, 1),
(3, 14, 1),
(3, 20, 1),
(3, 27, 2),
(3, 32, 1);

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `kupon`
--

DROP TABLE IF EXISTS `kupon`;
CREATE TABLE `kupon` (
  `id` int(10) UNSIGNED NOT NULL,
  `kod` varchar(32) NOT NULL,
  `tipus` enum('fix','szazalek') NOT NULL,
  `kedv_ertek` int(10) UNSIGNED NOT NULL,
  `min_kosarertek` int(10) UNSIGNED NOT NULL DEFAULT 0
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `kupon`
--

INSERT INTO `kupon` (`id`, `kod`, `tipus`, `kedv_ertek`, `min_kosarertek`) VALUES
(1, 'UJEV2026', 'szazalek', 10, 40000),
(2, 'FREEPOSTA', 'fix', 2490, 15000),
(3, 'GAMERPASS', 'fix', 7500, 100000),
(4, 'TAVASZ5', 'szazalek', 5, 20000);

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `rendeles`
--

DROP TABLE IF EXISTS `rendeles`;
CREATE TABLE `rendeles` (
  `id` int(10) UNSIGNED NOT NULL,
  `felhasznalo_id` int(10) UNSIGNED NOT NULL,
  `kupon_id` int(10) UNSIGNED DEFAULT NULL,
  `szal_cim_id` int(10) UNSIGNED DEFAULT NULL,
  `szam_cim_id` int(10) UNSIGNED DEFAULT NULL,
  `statusz` enum('Kosár','Leadva','Feldolgozás alatt','Fizetve','Szállítás alatt','Kiszállítva','Teljesítve','Törölve') NOT NULL DEFAULT 'Kosár',
  `brutto_osszeg` int(10) UNSIGNED NOT NULL DEFAULT 0,
  `netto_osszeg` int(10) UNSIGNED NOT NULL DEFAULT 0,
  `rendeles_datum` datetime DEFAULT NULL,
  `fizetesi_mod` varchar(50) DEFAULT NULL,
  `szallitasi_mod` varchar(50) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `rendeles`
--

INSERT INTO `rendeles` (`id`, `felhasznalo_id`, `kupon_id`, `szal_cim_id`, `szam_cim_id`, `statusz`, `brutto_osszeg`, `netto_osszeg`, `rendeles_datum`, `fizetesi_mod`, `szallitasi_mod`) VALUES
(1, 1, 3, 1, 2, 'Kiszállítva', 722630, 569000, '2026-03-02 12:40:00', 'Bankkártya', 'Futárszolgálat'),
(2, 2, NULL, 3, 3, 'Teljesítve', 123190, 97000, '2026-03-15 17:10:00', 'Utánvét', 'Csomagpont'),
(3, 4, 4, 4, 4, 'Feldolgozás alatt', 238125, 187500, '2026-04-10 08:30:00', 'Banki átutalás', 'Futárszolgálat'),
(4, 1, NULL, NULL, NULL, 'Kosár', 407670, 321000, NULL, NULL, NULL),
(5, 3, 1, NULL, NULL, 'Kosár', 24638, 19400, NULL, NULL, NULL);

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `rend_alk_megrendel`
--

DROP TABLE IF EXISTS `rend_alk_megrendel`;
CREATE TABLE `rend_alk_megrendel` (
  `rend_id` int(10) UNSIGNED NOT NULL,
  `alk_id` int(10) UNSIGNED NOT NULL,
  `mennyiseg` int(10) UNSIGNED NOT NULL DEFAULT 1,
  `netto_ar` int(10) UNSIGNED NOT NULL,
  `afa` tinyint(3) UNSIGNED NOT NULL DEFAULT 27
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `rend_alk_megrendel`
--

INSERT INTO `rend_alk_megrendel` (`rend_id`, `alk_id`, `mennyiseg`, `netto_ar`, `afa`) VALUES
(1, 1, 1, 142000, 27),
(1, 9, 1, 71000, 27),
(1, 16, 1, 315000, 27),
(1, 23, 1, 41000, 27),
(2, 4, 1, 38000, 27),
(2, 11, 1, 35000, 27),
(2, 30, 1, 24000, 27),
(3, 5, 1, 108000, 27),
(3, 28, 1, 65000, 27),
(3, 37, 1, 14500, 27),
(4, 17, 1, 275000, 27),
(4, 33, 1, 46000, 27),
(5, 7, 1, 4500, 27),
(5, 14, 1, 8500, 27),
(5, 27, 2, 3200, 27);

-- --------------------------------------------------------

--
-- A nézet helyettes szerkezete `v_alkatresz_reszletes`
-- (Lásd alább az aktuális nézetet)
--
DROP VIEW IF EXISTS `v_alkatresz_reszletes`;
CREATE TABLE `v_alkatresz_reszletes` (
`id` int(10) unsigned
,`nev` varchar(150)
,`kategoria_id` int(10) unsigned
,`kategoria_nev` varchar(150)
,`szulo_kategoria_id` int(10) unsigned
,`szulo_kategoria_nev` varchar(150)
,`keszlet` int(10) unsigned
,`netto_ar` int(10) unsigned
,`afa` tinyint(3) unsigned
,`brutto_ar` decimal(15,0)
,`pontszam` decimal(3,2) unsigned
,`velemenyek_szama` bigint(21)
,`atlag_ertekeles` decimal(6,2)
,`kedvencek_szama` decimal(25,0)
,`adatok` longtext
);

-- --------------------------------------------------------

--
-- A nézet helyettes szerkezete `v_konfiguracio_osszesito`
-- (Lásd alább az aktuális nézetet)
--
DROP VIEW IF EXISTS `v_konfiguracio_osszesito`;
CREATE TABLE `v_konfiguracio_osszesito` (
`id` int(10) unsigned
,`felhasznalo_id` int(10) unsigned
,`felhasznalo_nev` varchar(201)
,`nev` varchar(100)
,`leiras` varchar(500)
,`letrehozas_datum` datetime
,`alkatreszek_szama` bigint(21)
,`osszes_darab` decimal(32,0)
,`becsult_netto_osszeg` decimal(42,0)
,`becsult_brutto_osszeg` decimal(47,0)
);

-- --------------------------------------------------------

--
-- A nézet helyettes szerkezete `v_rendeles_osszesito`
-- (Lásd alább az aktuális nézetet)
--
DROP VIEW IF EXISTS `v_rendeles_osszesito`;
CREATE TABLE `v_rendeles_osszesito` (
`id` int(10) unsigned
,`felhasznalo_id` int(10) unsigned
,`felhasznalo_nev` varchar(201)
,`email` varchar(255)
,`statusz` enum('Kosár','Leadva','Feldolgozás alatt','Fizetve','Szállítás alatt','Kiszállítva','Teljesítve','Törölve')
,`rendeles_datum` datetime
,`fizetesi_mod` varchar(50)
,`szallitasi_mod` varchar(50)
,`szal_cim_id` int(10) unsigned
,`szam_cim_id` int(10) unsigned
,`kupon_id` int(10) unsigned
,`kupon_kod` varchar(32)
,`kupon_tipus` enum('fix','szazalek')
,`kupon_kedv_ertek` int(10) unsigned
,`kupon_min_kosarertek` int(10) unsigned
,`tetelek_szama` bigint(21)
,`osszes_darab` decimal(32,0)
,`netto_osszeg` int(10) unsigned
,`brutto_osszeg` int(10) unsigned
,`szamitott_netto` decimal(42,0)
,`szamitott_brutto` decimal(47,0)
,`kupon_ervenyes` int(1)
,`kedvezmenyes_brutto` decimal(59,0)
);

-- --------------------------------------------------------

--
-- Nézet szerkezet `v_alkatresz_reszletes`
--
DROP TABLE IF EXISTS `v_alkatresz_reszletes`;

DROP VIEW IF EXISTS `v_alkatresz_reszletes`;
CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY INVOKER VIEW `v_alkatresz_reszletes`  AS SELECT `a`.`id` AS `id`, `a`.`nev` AS `nev`, `a`.`kategoria_id` AS `kategoria_id`, `k`.`nev` AS `kategoria_nev`, `k`.`szulo_id` AS `szulo_kategoria_id`, `pk`.`nev` AS `szulo_kategoria_nev`, `a`.`keszlet` AS `keszlet`, `a`.`netto_ar` AS `netto_ar`, `a`.`afa` AS `afa`, round(`a`.`netto_ar` * (1 + `a`.`afa` / 100),0) AS `brutto_ar`, `a`.`pontszam` AS `pontszam`, coalesce(`v`.`velemenyek_szama`,0) AS `velemenyek_szama`, `v`.`atlag_ertekeles` AS `atlag_ertekeles`, coalesce(`v`.`kedvencek_szama`,0) AS `kedvencek_szama`, `a`.`adatok` AS `adatok` FROM (((`alkatresz` `a` join `kategoria` `k` on(`k`.`id` = `a`.`kategoria_id`)) left join `kategoria` `pk` on(`pk`.`id` = `k`.`szulo_id`)) left join (select `felh_alk_velemenyez`.`alk_id` AS `alk_id`,count(0) AS `velemenyek_szama`,round(avg(`felh_alk_velemenyez`.`pontszam`),2) AS `atlag_ertekeles`,sum(`felh_alk_velemenyez`.`kedvencnek_jelol`) AS `kedvencek_szama` from `felh_alk_velemenyez` group by `felh_alk_velemenyez`.`alk_id`) `v` on(`v`.`alk_id` = `a`.`id`)) ;

-- --------------------------------------------------------

--
-- Nézet szerkezet `v_konfiguracio_osszesito`
--
DROP TABLE IF EXISTS `v_konfiguracio_osszesito`;

DROP VIEW IF EXISTS `v_konfiguracio_osszesito`;
CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY INVOKER VIEW `v_konfiguracio_osszesito`  AS SELECT `kf`.`id` AS `id`, `kf`.`felhasznalo_id` AS `felhasznalo_id`, concat(`f`.`vezeteknev`,' ',`f`.`keresztnev`) AS `felhasznalo_nev`, `kf`.`nev` AS `nev`, `kf`.`leiras` AS `leiras`, `kf`.`letrehozas_datum` AS `letrehozas_datum`, coalesce(`agg`.`alkatreszek_szama`,0) AS `alkatreszek_szama`, coalesce(`agg`.`osszes_darab`,0) AS `osszes_darab`, coalesce(`agg`.`becsult_netto_osszeg`,0) AS `becsult_netto_osszeg`, coalesce(`agg`.`becsult_brutto_osszeg`,0) AS `becsult_brutto_osszeg` FROM ((`konfiguracio` `kf` join `felhasznalo` `f` on(`f`.`id` = `kf`.`felhasznalo_id`)) left join (select `ka`.`konf_id` AS `konf_id`,count(0) AS `alkatreszek_szama`,sum(`ka`.`mennyiseg`) AS `osszes_darab`,sum(`ka`.`mennyiseg` * `a`.`netto_ar`) AS `becsult_netto_osszeg`,round(sum(`ka`.`mennyiseg` * `a`.`netto_ar` * (1 + `a`.`afa` / 100)),0) AS `becsult_brutto_osszeg` from (`konf_alk_tartalmaz` `ka` join `alkatresz` `a` on(`a`.`id` = `ka`.`alk_id`)) group by `ka`.`konf_id`) `agg` on(`agg`.`konf_id` = `kf`.`id`)) ;

-- --------------------------------------------------------

--
-- Nézet szerkezet `v_rendeles_osszesito`
--
DROP TABLE IF EXISTS `v_rendeles_osszesito`;

DROP VIEW IF EXISTS `v_rendeles_osszesito`;
CREATE ALGORITHM=UNDEFINED DEFINER=`root`@`localhost` SQL SECURITY INVOKER VIEW `v_rendeles_osszesito`  AS SELECT `r`.`id` AS `id`, `r`.`felhasznalo_id` AS `felhasznalo_id`, concat(`f`.`vezeteknev`,' ',`f`.`keresztnev`) AS `felhasznalo_nev`, `f`.`email` AS `email`, `r`.`statusz` AS `statusz`, `r`.`rendeles_datum` AS `rendeles_datum`, `r`.`fizetesi_mod` AS `fizetesi_mod`, `r`.`szallitasi_mod` AS `szallitasi_mod`, `r`.`szal_cim_id` AS `szal_cim_id`, `r`.`szam_cim_id` AS `szam_cim_id`, `r`.`kupon_id` AS `kupon_id`, `k`.`kod` AS `kupon_kod`, `k`.`tipus` AS `kupon_tipus`, `k`.`kedv_ertek` AS `kupon_kedv_ertek`, `k`.`min_kosarertek` AS `kupon_min_kosarertek`, coalesce(`agg`.`tetelek_szama`,0) AS `tetelek_szama`, coalesce(`agg`.`osszes_darab`,0) AS `osszes_darab`, `r`.`netto_osszeg` AS `netto_osszeg`, `r`.`brutto_osszeg` AS `brutto_osszeg`, coalesce(`agg`.`szamitott_netto`,0) AS `szamitott_netto`, coalesce(`agg`.`szamitott_brutto`,0) AS `szamitott_brutto`, CASE WHEN `k`.`id` is null THEN NULL WHEN coalesce(`agg`.`szamitott_brutto`,0) >= `k`.`min_kosarertek` THEN 1 ELSE 0 END AS `kupon_ervenyes`, CASE WHEN `k`.`id` is null OR coalesce(`agg`.`szamitott_brutto`,0) < `k`.`min_kosarertek` THEN coalesce(`agg`.`szamitott_brutto`,0) WHEN `k`.`tipus` = 'szazalek' THEN round(coalesce(`agg`.`szamitott_brutto`,0) * (1 - `k`.`kedv_ertek` / 100),0) ELSE greatest(0,cast(coalesce(`agg`.`szamitott_brutto`,0) as signed) - cast(`k`.`kedv_ertek` as signed)) END AS `kedvezmenyes_brutto` FROM (((`rendeles` `r` join `felhasznalo` `f` on(`f`.`id` = `r`.`felhasznalo_id`)) left join `kupon` `k` on(`k`.`id` = `r`.`kupon_id`)) left join (select `rend_alk_megrendel`.`rend_id` AS `rend_id`,count(0) AS `tetelek_szama`,sum(`rend_alk_megrendel`.`mennyiseg`) AS `osszes_darab`,sum(`rend_alk_megrendel`.`mennyiseg` * `rend_alk_megrendel`.`netto_ar`) AS `szamitott_netto`,round(sum(`rend_alk_megrendel`.`mennyiseg` * `rend_alk_megrendel`.`netto_ar` * (1 + `rend_alk_megrendel`.`afa` / 100)),0) AS `szamitott_brutto` from `rend_alk_megrendel` group by `rend_alk_megrendel`.`rend_id`) `agg` on(`agg`.`rend_id` = `r`.`id`)) ;

--
-- Indexek a kiírt táblákhoz
--

--
-- A tábla indexei `alkatresz`
--
ALTER TABLE `alkatresz`
  ADD PRIMARY KEY (`id`),
  ADD KEY `idx_alkatresz_kategoria_ar` (`kategoria_id`,`netto_ar`),
  ADD KEY `idx_alkatresz_nev` (`nev`),
  ADD KEY `idx_alkatresz_keszlet` (`keszlet`),
  ADD KEY `idx_alkatresz_pontszam` (`pontszam`);

--
-- A tábla indexei `cim`
--
ALTER TABLE `cim`
  ADD PRIMARY KEY (`id`),
  ADD KEY `idx_cim_felh_id` (`felh_id`);

--
-- A tábla indexei `felhasznalo`
--
ALTER TABLE `felhasznalo`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `uq_felhasznalo_email` (`email`),
  ADD KEY `idx_felhasznalo_nev` (`vezeteknev`,`keresztnev`);

--
-- A tábla indexei `felh_alk_velemenyez`
--
ALTER TABLE `felh_alk_velemenyez`
  ADD PRIMARY KEY (`felh_id`,`alk_id`),
  ADD KEY `idx_velemenyez_alk_datum` (`alk_id`,`datum`),
  ADD KEY `idx_velemenyez_felh_kedvenc` (`felh_id`,`kedvencnek_jelol`);

--
-- A tábla indexei `kategoria`
--
ALTER TABLE `kategoria`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `uq_kategoria_szulo_nev` (`szulo_id`,`nev`),
  ADD KEY `idx_kategoria_nev` (`nev`);

--
-- A tábla indexei `konfiguracio`
--
ALTER TABLE `konfiguracio`
  ADD PRIMARY KEY (`id`),
  ADD KEY `idx_konfiguracio_felh_datum` (`felhasznalo_id`,`letrehozas_datum`);

--
-- A tábla indexei `konf_alk_tartalmaz`
--
ALTER TABLE `konf_alk_tartalmaz`
  ADD PRIMARY KEY (`konf_id`,`alk_id`),
  ADD KEY `idx_konf_alk_alk_id` (`alk_id`);

--
-- A tábla indexei `kupon`
--
ALTER TABLE `kupon`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `uq_kupon_kod` (`kod`);

--
-- A tábla indexei `rendeles`
--
ALTER TABLE `rendeles`
  ADD PRIMARY KEY (`id`),
  ADD KEY `idx_rendeles_felh_statusz` (`felhasznalo_id`,`statusz`),
  ADD KEY `idx_rendeles_statusz_datum` (`statusz`,`rendeles_datum`),
  ADD KEY `idx_rendeles_kupon_id` (`kupon_id`),
  ADD KEY `idx_rendeles_szal_cim_id` (`szal_cim_id`),
  ADD KEY `idx_rendeles_szam_cim_id` (`szam_cim_id`);

--
-- A tábla indexei `rend_alk_megrendel`
--
ALTER TABLE `rend_alk_megrendel`
  ADD PRIMARY KEY (`rend_id`,`alk_id`),
  ADD KEY `idx_rend_alk_alk_id` (`alk_id`);

--
-- A kiírt táblák AUTO_INCREMENT értéke
--

--
-- AUTO_INCREMENT a táblához `alkatresz`
--
ALTER TABLE `alkatresz`
  MODIFY `id` int(10) UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=39;

--
-- AUTO_INCREMENT a táblához `cim`
--
ALTER TABLE `cim`
  MODIFY `id` int(10) UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- AUTO_INCREMENT a táblához `felhasznalo`
--
ALTER TABLE `felhasznalo`
  MODIFY `id` int(10) UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=7;

--
-- AUTO_INCREMENT a táblához `kategoria`
--
ALTER TABLE `kategoria`
  MODIFY `id` int(10) UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5303;

--
-- AUTO_INCREMENT a táblához `konfiguracio`
--
ALTER TABLE `konfiguracio`
  MODIFY `id` int(10) UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT a táblához `kupon`
--
ALTER TABLE `kupon`
  MODIFY `id` int(10) UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT a táblához `rendeles`
--
ALTER TABLE `rendeles`
  MODIFY `id` int(10) UNSIGNED NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- Megkötések a kiírt táblákhoz
--

--
-- Megkötések a táblához `alkatresz`
--
ALTER TABLE `alkatresz`
  ADD CONSTRAINT `fk_alkatresz_kategoria` FOREIGN KEY (`kategoria_id`) REFERENCES `kategoria` (`id`) ON UPDATE CASCADE;

--
-- Megkötések a táblához `cim`
--
ALTER TABLE `cim`
  ADD CONSTRAINT `fk_cim_felhasznalo` FOREIGN KEY (`felh_id`) REFERENCES `felhasznalo` (`id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Megkötések a táblához `felh_alk_velemenyez`
--
ALTER TABLE `felh_alk_velemenyez`
  ADD CONSTRAINT `fk_velemenyez_alkatresz` FOREIGN KEY (`alk_id`) REFERENCES `alkatresz` (`id`) ON DELETE CASCADE ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_velemenyez_felhasznalo` FOREIGN KEY (`felh_id`) REFERENCES `felhasznalo` (`id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Megkötések a táblához `kategoria`
--
ALTER TABLE `kategoria`
  ADD CONSTRAINT `fk_kategoria_szulo` FOREIGN KEY (`szulo_id`) REFERENCES `kategoria` (`id`) ON UPDATE CASCADE;

--
-- Megkötések a táblához `konfiguracio`
--
ALTER TABLE `konfiguracio`
  ADD CONSTRAINT `fk_konfiguracio_felhasznalo` FOREIGN KEY (`felhasznalo_id`) REFERENCES `felhasznalo` (`id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Megkötések a táblához `konf_alk_tartalmaz`
--
ALTER TABLE `konf_alk_tartalmaz`
  ADD CONSTRAINT `fk_konf_alk_alkatresz` FOREIGN KEY (`alk_id`) REFERENCES `alkatresz` (`id`) ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_konf_alk_konfiguracio` FOREIGN KEY (`konf_id`) REFERENCES `konfiguracio` (`id`) ON DELETE CASCADE ON UPDATE CASCADE;

--
-- Megkötések a táblához `rendeles`
--
ALTER TABLE `rendeles`
  ADD CONSTRAINT `fk_rendeles_felhasznalo` FOREIGN KEY (`felhasznalo_id`) REFERENCES `felhasznalo` (`id`) ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_rendeles_kupon` FOREIGN KEY (`kupon_id`) REFERENCES `kupon` (`id`) ON DELETE SET NULL ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_rendeles_szal_cim` FOREIGN KEY (`szal_cim_id`) REFERENCES `cim` (`id`) ON DELETE SET NULL ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_rendeles_szam_cim` FOREIGN KEY (`szam_cim_id`) REFERENCES `cim` (`id`) ON DELETE SET NULL ON UPDATE CASCADE;

--
-- Megkötések a táblához `rend_alk_megrendel`
--
ALTER TABLE `rend_alk_megrendel`
  ADD CONSTRAINT `fk_rend_alk_alkatresz` FOREIGN KEY (`alk_id`) REFERENCES `alkatresz` (`id`) ON UPDATE CASCADE,
  ADD CONSTRAINT `fk_rend_alk_rendeles` FOREIGN KEY (`rend_id`) REFERENCES `rendeles` (`id`) ON DELETE CASCADE ON UPDATE CASCADE;
SET FOREIGN_KEY_CHECKS = 1;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;