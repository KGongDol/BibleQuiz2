<?php

    include("../dbconn.php");

    $userId = trim($_POST['Input_Id']);
    $userNo   = trim($_POST['Input_UserNo']);
    $nickname = trim($_POST['Input_NickName']);

    $sql = "SELECT * FROM BG_User WHERE nickname = '$nickname' ";
    $result =mysqli_query($con,$sql);
    $count = mysqli_num_rows($result);

    if($count > 0)
    {
        echo "Override";
        $sql = "UPDATE BG_User SET nickname = '' WHERE id = '$userId' AND no = '$userNo' ";
        $resultEmpty = mysqli_query($con,$sql);
        mysqli_close();
        exit();
    }

    $sql = "UPDATE BG_User SET nickname = '$nickname' WHERE id = '$userId' AND no = '$userNo' ";
    $resultModify = mysqli_query($con,$sql);

    if($resultModify != null)
    {
        echo "Success";
    }
?>