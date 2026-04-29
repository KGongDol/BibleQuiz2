<?php
    include("../dbconn.php");

    $userNo = $_POST['Input_UserNo'];
    $deskIndex = $_POST['Input_DeskIndex'];
    $userFriendId = $_POST['Input_UserFriendId'];

    $sql= "UPDATE BG_UserFriend SET userfriend_deskindex = '$deskIndex' WHERE userfriend_no = '$userFriendId' AND userfriend_ownerid = '$userNo' ";
    $result = mysqli_query($con, $sql);
    
    if($result != null)
    {
        echo "Success";
    }

    mysqli_close($con);
?>