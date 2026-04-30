<?php
    include("../dbconn.php");

    $lang = isset($_POST['lang']) ? $_POST['lang'] : 'ko';
    $allowedLangs = ['ko', 'en', 'zh-TW', 'ja'];
    if (!in_array($lang, $allowedLangs)) { $lang = 'ko'; }

    if ($lang === 'ko') {
        $sql = "SELECT * FROM BG_Achievement ORDER BY achieve_type ASC, achieve_goal ASC";
    } else {
        $safeLang = mysqli_real_escape_string($con, $lang);
        $sql = "SELECT a.achieve_no, a.achieve_type, a.achieve_goal,
                    COALESCE(i.achieve_content, a.achieve_content) AS achieve_content,
                    a.achieve_rewardtype, a.achieve_rewardcount, a.achieve_rewardid, a.achieve_daily
                FROM BG_Achievement a
                LEFT JOIN BG_Achievement_i18n i ON a.achieve_no = i.achieve_no AND i.lang = '$safeLang'
                ORDER BY a.achieve_type ASC, a.achieve_goal ASC";
    }

    $result = mysqli_query($con, $sql);
    $count = mysqli_num_rows($result);

    for($i = 0; $i < $count; $i++)
    {
        $row[$i] = mysqli_fetch_assoc($result);
    }

    $JSON['data'] = $row;
    $output = json_encode($JSON, JSON_UNESCAPED_UNICODE);
    echo $output;
    echo "\n";
    echo "Success";
    mysqli_close($con);
?>