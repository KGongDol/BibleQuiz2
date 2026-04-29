<?php
    include("../dbconn.php");

    $lang = isset($_POST['lang']) ? $_POST['lang'] : 'ko';
    // 허용 언어 화이트리스트
    $allowedLangs = ['ko', 'en', 'zh-TW', 'ja'];
    if (!in_array($lang, $allowedLangs)) {
        $lang = 'ko';
    }

    if ($lang === 'ko') {
        $sql = "SELECT * FROM BG_Quiz ORDER BY level ASC";
    } else {
        $safeLang = mysqli_real_escape_string($con, $lang);
        $sql = "SELECT q.no, q.category, q.section, q.level,
                    COALESCE(i.quiz,       q.quiz)       AS quiz,
                    q.answer,
                    COALESCE(i.addDscp,    q.addDscp)    AS addDscp,
                    COALESCE(i.objective1, q.objective1) AS objective1,
                    COALESCE(i.objective2, q.objective2) AS objective2,
                    COALESCE(i.objective3, q.objective3) AS objective3,
                    COALESCE(i.objective4, q.objective4) AS objective4,
                    q.reference
                FROM BG_Quiz q
                LEFT JOIN BG_Quiz_i18n i ON q.no = i.no AND i.lang = '$safeLang'
                ORDER BY q.level ASC";
    }

    $result = mysqli_query($con, $sql);
    $count  = mysqli_num_rows($result);

    if($count < 1 || !$result)
    {
        die("DB is Empty");
    }

    for($i = 0; $i < $count; $i++)
    {
        $row[$i] = mysqli_fetch_assoc($result);
    }

    $JSON['QuizList'] = $row;
    $output = json_encode($JSON, JSON_UNESCAPED_UNICODE);
    echo $output;
    echo "\n";
    echo "Get_Quiz_Success";
    mysqli_close($con);
?>