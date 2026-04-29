-- ============================================================
-- BG_UserQuiz 테이블 생성
-- BG_User.quizData (JSON longtext) 를 정규화한 테이블
-- 퀴즈별 정오답 이력을 저장하여 복습 시스템에 활용
-- ============================================================

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";
/*!40101 SET NAMES utf8mb4 */;

-- --------------------------------------------------------
-- 1. 테이블 생성
-- --------------------------------------------------------

CREATE TABLE IF NOT EXISTS `BG_UserQuiz` (
  `uq_no`          int(11)      NOT NULL AUTO_INCREMENT          COMMENT '고유번호',
  `uq_userNo`      int(11)      NOT NULL                         COMMENT 'BG_User.no',
  `uq_quizNo`      int(11)      NOT NULL                         COMMENT 'BG_Quiz.no 또는 BG_QuizSA.no',
  `uq_quizType`    tinyint(4)   NOT NULL DEFAULT 0               COMMENT '0: 객관식(BG_Quiz), 1: 단답형(BG_QuizSA)',
  `uq_section`     varchar(32)  NOT NULL DEFAULT ''              COMMENT '성경 섹션 (Genesis, Exodus ...)',
  `uq_solvedCount` int(11)      NOT NULL DEFAULT 1               COMMENT '해당 퀴즈 총 풀이 횟수',
  `uq_wrongCount`  int(11)      NOT NULL DEFAULT 0               COMMENT '오답 횟수',
  `uq_isLastCorrect` tinyint(4) NOT NULL DEFAULT 1               COMMENT '가장 최근 풀이 결과: 0=오답, 1=정답',
  `uq_lastSolved`  datetime     NOT NULL DEFAULT current_timestamp() ON UPDATE current_timestamp() COMMENT '마지막 풀이 시간',
  PRIMARY KEY (`uq_no`),
  UNIQUE KEY `uq_user_quiz_type` (`uq_userNo`, `uq_quizNo`, `uq_quizType`),
  KEY `idx_userNo`       (`uq_userNo`),
  KEY `idx_wrong`        (`uq_userNo`, `uq_wrongCount`),
  KEY `idx_user_wrong`   (`uq_userNo`, `uq_isLastCorrect`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb3 COLLATE=utf8mb3_general_ci;

-- --------------------------------------------------------
-- 2. 기존 BG_User.quizData (JSON) → BG_UserQuiz 마이그레이션
--    MariaDB 10.6 이상 기준 (JSON_TABLE 사용)
--    * quizData에는 "맞았는지/틀렸는지" 정보가 없으므로
--      isLastCorrect=1, wrongCount=0 으로 마이그레이션됩니다.
--    * 실행 전 BG_User 테이블이 존재해야 합니다.
-- --------------------------------------------------------

-- Genesis
INSERT IGNORE INTO `BG_UserQuiz` (`uq_userNo`, `uq_quizNo`, `uq_quizType`, `uq_section`, `uq_solvedCount`, `uq_wrongCount`, `uq_isLastCorrect`)
SELECT u.no, jt.quizNo, 0, 'Genesis', 1, 0, 1
FROM `BG_User` u,
     JSON_TABLE(JSON_EXTRACT(u.quizData, '$.Genesis'), '$[*]' COLUMNS(quizNo INT PATH '$')) AS jt
WHERE JSON_LENGTH(JSON_EXTRACT(u.quizData, '$.Genesis')) > 0;

-- Exodus
INSERT IGNORE INTO `BG_UserQuiz` (`uq_userNo`, `uq_quizNo`, `uq_quizType`, `uq_section`, `uq_solvedCount`, `uq_wrongCount`, `uq_isLastCorrect`)
SELECT u.no, jt.quizNo, 0, 'Exodus', 1, 0, 1
FROM `BG_User` u,
     JSON_TABLE(JSON_EXTRACT(u.quizData, '$.Exodus'), '$[*]' COLUMNS(quizNo INT PATH '$')) AS jt
WHERE JSON_LENGTH(JSON_EXTRACT(u.quizData, '$.Exodus')) > 0;

-- Leviticus
INSERT IGNORE INTO `BG_UserQuiz` (`uq_userNo`, `uq_quizNo`, `uq_quizType`, `uq_section`, `uq_solvedCount`, `uq_wrongCount`, `uq_isLastCorrect`)
SELECT u.no, jt.quizNo, 0, 'Leviticus', 1, 0, 1
FROM `BG_User` u,
     JSON_TABLE(JSON_EXTRACT(u.quizData, '$.Leviticus'), '$[*]' COLUMNS(quizNo INT PATH '$')) AS jt
WHERE JSON_LENGTH(JSON_EXTRACT(u.quizData, '$.Leviticus')) > 0;

-- Numbers
INSERT IGNORE INTO `BG_UserQuiz` (`uq_userNo`, `uq_quizNo`, `uq_quizType`, `uq_section`, `uq_solvedCount`, `uq_wrongCount`, `uq_isLastCorrect`)
SELECT u.no, jt.quizNo, 0, 'Numbers', 1, 0, 1
FROM `BG_User` u,
     JSON_TABLE(JSON_EXTRACT(u.quizData, '$.Numbers'), '$[*]' COLUMNS(quizNo INT PATH '$')) AS jt
WHERE JSON_LENGTH(JSON_EXTRACT(u.quizData, '$.Numbers')) > 0;

-- Deuteronomy
INSERT IGNORE INTO `BG_UserQuiz` (`uq_userNo`, `uq_quizNo`, `uq_quizType`, `uq_section`, `uq_solvedCount`, `uq_wrongCount`, `uq_isLastCorrect`)
SELECT u.no, jt.quizNo, 0, 'Deuteronomy', 1, 0, 1
FROM `BG_User` u,
     JSON_TABLE(JSON_EXTRACT(u.quizData, '$.Deuteronomy'), '$[*]' COLUMNS(quizNo INT PATH '$')) AS jt
WHERE JSON_LENGTH(JSON_EXTRACT(u.quizData, '$.Deuteronomy')) > 0;

-- (나머지 61권은 동일한 패턴 — 길이 제한으로 생략, 아래 자동 생성 프로시저 사용 권장)
-- ※ 아래 프로시저를 실행하면 66권 전체를 한 번에 마이그레이션합니다.

-- --------------------------------------------------------
-- 3. 66권 전체 자동 마이그레이션 프로시저
-- --------------------------------------------------------

DROP PROCEDURE IF EXISTS `MigrateQuizData`;
DELIMITER $$
CREATE PROCEDURE `MigrateQuizData`()
BEGIN
    -- ① 변수 (커서·핸들러보다 먼저 선언해야 함)
    DECLARE sec  VARCHAR(32);
    DECLARE done INT DEFAULT 0;

    -- ② 커서
    DECLARE sections CURSOR FOR
        SELECT section_name FROM (
            SELECT 'Genesis'       AS section_name UNION ALL SELECT 'Exodus'        UNION ALL SELECT 'Leviticus'
            UNION ALL SELECT 'Numbers'      UNION ALL SELECT 'Deuteronomy'  UNION ALL SELECT 'Joshua'
            UNION ALL SELECT 'Judges'       UNION ALL SELECT 'Ruth'         UNION ALL SELECT 'Samuel1'
            UNION ALL SELECT 'Samuel2'      UNION ALL SELECT 'Kings1'       UNION ALL SELECT 'Kings2'
            UNION ALL SELECT 'Chronicles1'  UNION ALL SELECT 'Chronicles2'  UNION ALL SELECT 'Ezra'
            UNION ALL SELECT 'Nehemiah'     UNION ALL SELECT 'Esther'       UNION ALL SELECT 'Job'
            UNION ALL SELECT 'Psalms'       UNION ALL SELECT 'Proverbs'     UNION ALL SELECT 'Ecclesiastes'
            UNION ALL SELECT 'Solomon'      UNION ALL SELECT 'Isaiah'       UNION ALL SELECT 'Jeremiah'
            UNION ALL SELECT 'Lamentations' UNION ALL SELECT 'Ezekiel'      UNION ALL SELECT 'Daniel'
            UNION ALL SELECT 'Hosea'        UNION ALL SELECT 'Joel'         UNION ALL SELECT 'Amos'
            UNION ALL SELECT 'Obadiah'      UNION ALL SELECT 'Jonah'        UNION ALL SELECT 'Micah'
            UNION ALL SELECT 'Nahum'        UNION ALL SELECT 'Habakkuk'     UNION ALL SELECT 'Zephaniah'
            UNION ALL SELECT 'Haggai'       UNION ALL SELECT 'Zechariah'    UNION ALL SELECT 'Malachi'
            UNION ALL SELECT 'Matthew'      UNION ALL SELECT 'Mark'         UNION ALL SELECT 'Luke'
            UNION ALL SELECT 'John'         UNION ALL SELECT 'Acts'         UNION ALL SELECT 'Romans'
            UNION ALL SELECT 'Corinthians1' UNION ALL SELECT 'Corinthians2' UNION ALL SELECT 'Galatians'
            UNION ALL SELECT 'Ephesians'    UNION ALL SELECT 'Philippians'  UNION ALL SELECT 'Colossians'
            UNION ALL SELECT 'Thessalonians1' UNION ALL SELECT 'Thessalonians2'
            UNION ALL SELECT 'Timothy1'     UNION ALL SELECT 'Timothy2'     UNION ALL SELECT 'Titus'
            UNION ALL SELECT 'Philemon'     UNION ALL SELECT 'Hebrews'      UNION ALL SELECT 'James'
            UNION ALL SELECT 'Peter1'       UNION ALL SELECT 'Peter2'       UNION ALL SELECT 'John1'
            UNION ALL SELECT 'John2'        UNION ALL SELECT 'John3'        UNION ALL SELECT 'Jude'
            UNION ALL SELECT 'Revelation'
        ) AS t;

    -- ③ 핸들러 (반드시 커서 뒤에)
    DECLARE CONTINUE HANDLER FOR NOT FOUND SET done = 1;

    OPEN sections;
    read_loop: LOOP
        FETCH sections INTO sec;
        IF done THEN LEAVE read_loop; END IF;

        SET @sql = CONCAT(
            'INSERT IGNORE INTO BG_UserQuiz (uq_userNo, uq_quizNo, uq_quizType, uq_section, uq_solvedCount, uq_wrongCount, uq_isLastCorrect) ',
            'SELECT u.no, jt.quizNo, 0, ''', sec, ''', 1, 0, 1 ',
            'FROM BG_User u, ',
            'JSON_TABLE(JSON_EXTRACT(u.quizData, ''$.', sec, '''), ''$[*]'' COLUMNS(quizNo INT PATH ''$'')) AS jt ',
            'WHERE JSON_LENGTH(JSON_EXTRACT(u.quizData, ''$.', sec, ''')) > 0'
        );
        PREPARE stmt FROM @sql;
        EXECUTE stmt;
        DEALLOCATE PREPARE stmt;
    END LOOP;
    CLOSE sections;
END$$
DELIMITER ;

-- 마이그레이션 실행
CALL MigrateQuizData();

-- 프로시저 정리 (선택)
DROP PROCEDURE IF EXISTS `MigrateQuizData`;

COMMIT;
