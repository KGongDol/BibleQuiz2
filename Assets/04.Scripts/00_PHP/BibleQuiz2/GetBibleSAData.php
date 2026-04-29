<?php
    include("../dbconn.php");

    $lang = isset($_POST['lang']) ? $_POST['lang'] : 'ko';
    $allowedLangs = ['ko', 'en', 'zh-TW', 'ja'];
    if (!in_array($lang, $allowedLangs)) {
        $lang = 'ko';
    }

    if ($lang === 'ko') {
        $sql = "SELECT * FROM BG_QuizSA ORDER BY level ASC";
    } else {
        $safeLang = mysqli_real_escape_string($con, $lang);
        $sql = "SELECT q.no, q.category, q.section, q.level,
                    COALESCE(i.quiz,    q.quiz)    AS quiz,
                    COALESCE(i.answer,  q.answer)  AS answer,
                    COALESCE(i.dummy,   q.dummy)   AS dummy,
                    COALESCE(i.addDscp, q.addDscp) AS addDscp,
                    q.reference
                FROM BG_QuizSA q
                LEFT JOIN BG_QuizSA_i18n i ON q.no = i.no AND i.lang = '$safeLang'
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
