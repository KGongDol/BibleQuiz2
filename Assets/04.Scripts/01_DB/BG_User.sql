-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: localhost
-- 생성 시간: 26-04-14 11:52
-- 서버 버전: 10.6.17-MariaDB-log
-- PHP 버전: 8.2.29p1

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- 데이터베이스: `wjst4321`
--

-- --------------------------------------------------------

--
-- 테이블 구조 `BG_User`
--

CREATE TABLE `BG_User` (
  `no` int(32) NOT NULL,
  `id` varchar(255) NOT NULL,
  `nickname` varchar(128) CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL DEFAULT '임시닉네임',
  `level` int(32) NOT NULL DEFAULT 1,
  `exp` int(32) NOT NULL DEFAULT 0,
  `talent` int(32) NOT NULL DEFAULT 0,
  `heart` int(32) NOT NULL DEFAULT 0,
  `CBL` int(11) NOT NULL DEFAULT 1 COMMENT '성경퀴즈 도전레벨',
  `dailyScore` int(32) NOT NULL DEFAULT 0,
  `weeklyScore` int(32) NOT NULL DEFAULT 0,
  `totalScore` int(32) NOT NULL DEFAULT 0,
  `dailyQuizNum` int(11) NOT NULL DEFAULT 0,
  `dailyGetTalent` int(11) NOT NULL DEFAULT 0,
  `dailyGetHeart` int(32) NOT NULL DEFAULT 0,
  `totalQuizNum` int(32) DEFAULT 0,
  `weeklyQuizNum` int(32) NOT NULL DEFAULT 0,
  `MCL` int(11) NOT NULL DEFAULT 1 COMMENT '최고 도전 레벨',
  `church` int(11) NOT NULL DEFAULT 1,
  `quizData` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_bin NOT NULL DEFAULT '{"Genesis":[], "Exodus":[], "Leviticus":[], "Numbers":[], "Deuteronomy":[], "Joshua":[], "Judges":[], "Ruth":[], "Samuel1":[], "Samuel2":[], "Kings1":[], "Kings2":[], "Chronicles1":[], "Chronicles2":[],"Ezra":[], "Nehemiah":[], "Esther":[], "Job":[], "Psalms":[], "Proverbs":[], "Ecclesiastes":[], "Solomon":[], "Isaiah":[], "Jeremiah":[], "Lamentations":[], "Ezekiel":[], "Daniel":[], "Hosea":[], "Joel":[], "Amos":[], "Obadiah":[], "Jonah":[], "Micah":[], "Nahum":[], "Habakkuk":[], "Zephaniah":[], "Haggai":[], "Zechariah":[], "Malachi":[],"Matthew":[], "Mark":[], "Luke":[], "John":[], "Acts":[], "Romans":[], "Corinthians1":[], "Corinthians2":[], "Galatians":[], "Ephesians":[], "Philippians":[], "Colossians":[],"Thessalonians1":[], "Thessalonians2":[], "Timothy1":[], "Timothy2":[], "Titus":[], "Philemon":[], "Hebrews":[], "James":[], "Peter1":[], "Peter2":[], "John1":[], "John2":[], "John3":[], "Jude":[], "Revelation":[]}',
  `skinColor` int(11) NOT NULL DEFAULT 1,
  `eyeColor` int(11) NOT NULL DEFAULT 1,
  `lipColor` int(11) NOT NULL DEFAULT 1,
  `deskCount` int(11) NOT NULL DEFAULT 1,
  `clearAchieveList` longtext CHARACTER SET utf8mb4 COLLATE utf8mb4_bin DEFAULT '{"Achievement": []}',
  `accountType` int(11) NOT NULL COMMENT '1: Google, 2: Apple',
  `Gender` tinyint(4) NOT NULL DEFAULT 0 COMMENT '0이면 남자, 1이면 여자',
  `RemoveAd` tinyint(4) NOT NULL DEFAULT 0 COMMENT '[광고제거] 0이면 비구매, 1이면 구매',
  `Devotion` int(11) NOT NULL DEFAULT 0,
  `LastAccess` date NOT NULL DEFAULT current_timestamp() COMMENT '마지막 접속날짜',
  `PlayTime` int(11) NOT NULL DEFAULT 0,
  `Email` varchar(64) DEFAULT NULL,
  `UsedCoupon` text DEFAULT '{"Coupon": []}' COMMENT '사용한 쿠폰',
  `Mission` text NOT NULL DEFAULT '{"Nonsense": "", "SlidingPuzzle":""}',
  `items` text NOT NULL DEFAULT '\'{"keyboard": "1"}\''
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_general_ci;

--
-- 덤프된 테이블의 인덱스
--

--
-- 테이블의 인덱스 `BG_User`
--
ALTER TABLE `BG_User`
  ADD PRIMARY KEY (`no`),
  ADD UNIQUE KEY `id` (`id`),
  ADD UNIQUE KEY `nickname` (`nickname`);

--
-- 덤프된 테이블의 AUTO_INCREMENT
--

--
-- 테이블의 AUTO_INCREMENT `BG_User`
--
ALTER TABLE `BG_User`
  MODIFY `no` int(32) NOT NULL AUTO_INCREMENT;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
