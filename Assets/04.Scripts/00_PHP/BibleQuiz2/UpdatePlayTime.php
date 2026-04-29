<?php
    include("../dbconn.php");

    $playTime = $_POST['Input_PlayTime'];
    $userNo = $_POST['Input_UserNo'];

    $sql = "UPDATE BG_User SET PlayTime = '$playTime' WHERE no = '$userNo' ";
    $result =  mysqli_query($con,$sql);

    if($result != null)
    {
        echo "Success";
    }
?>