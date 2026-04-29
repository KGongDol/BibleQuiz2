<?php

    include("../dbconn.php");
    $today = date('Y-m-d H:i:s', time());

    $userNo = $_POST['Input_UserNo'];

    $sql = "SELECT * FROM BG_Mail WHERE mail_receive = '$userNo' ";
    $result= mysqli_query($con, $sql);
    $count = mysqli_num_rows($result);

    $index = 0;
    for($i = 0; $i < $count; $i++)
    {
        $temp = mysqli_fetch_assoc($result);

        // 30일 지난 우편 자동삭제
        $datetime = $temp['mail_datetime'];
        $diff = strtotime($today) - strtotime($datetime);
        $day = floor($diff/86400);
        if($day > 30)
        {
            $mailNo = $temp['mail_no'];
            $sql = "DELETE FROM BG_Mail WHERE mail_no = '$mailNo' ";
            mysqli_query($con, $sql);
            continue;
        }

        $row[$index] = $temp;
        $row[$index]['remain'] = $day;

        // 보낸 사람 닉네임 조사
        $send       = $temp['mail_send'];
        if($send != -1)
        {
            $sql        = "SELECT * FROM BG_User WHERE no = '$send' ";
            $sendResult = mysqli_query($con, $sql);
            $sendRow    = mysqli_fetch_assoc($sendResult);
            $row[$index]['nickname'] = $sendRow['nickname'];
        }

        $index++;
    }

    $JSON['data'] = $row;
    $output = json_encode($JSON, JSON_UNESCAPED_UNICODE);
    echo $output;
    echo "\n";
    echo "Success";

?>