<?php

    include("../dbconn.php");

    $id = $_POST['Input_id'];
    $nick = $_POST['Input_nick'];
    // $id = 'wjst';
    // $nick = '상현이';
    $sql = "SELECT quizData FROM BG_User WHERE id = '$id'";
    $result = mysqli_query($con, $sql);
    $row = mysqli_fetch_assoc($result);

    $json = json_encode($row['quizData'], JSON_UNESCAPED_UNICODE);
    
    echo $row['quizData']."\nSuccess";
    
    // $array = json_decode($row['quizData'],true);
    // echo $array["Genesis"][0][0];
?>