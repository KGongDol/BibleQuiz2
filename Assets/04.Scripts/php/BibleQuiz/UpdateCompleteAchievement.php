<?php

    include("../dbconn.php");

    $userId = $_POST['Input_UserId'];
    $nickname = $_POST['Input_NickName'];
    $achieveNo = $_POST['Input_AchieveNo'];

    $sql = "UPDATE BG_User SET clearAchieveList = JSON_ARRAY_APPEND(clearAchieveList, '$.Achievement', '$achieveNo' ) WHERE id = '$userId' AND nickname = '$nickname' ";
    $result = mysqli_query($con, $sql);

    if($result != null)
    {
        echo "Success";
    }
    
    mysqli_close($con);
?>